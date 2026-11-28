using NUnit.Framework;
using PokeIsekai.Data;
using PokeIsekai.Domain.Models;
using PokeIsekai.Domain.Services;

namespace PokeIsekai.Tests.EditMode
{
    public class ProgressionAndEvolutionTests
    {
        [Test]
        public void XpGrants_AndEvolutionAt100Xp_AndPostMax2PercentBoost()
        {
            var db = EmbeddedGameDatabase.LoadFromResources();
            var rng = new SeededRandomSource(101);
            var charmander = db.GetSpecies(4);
            var instance = EncounterGenerator.InstantiateStarter(charmander, rng);

            Assert.AreEqual(0, instance.Xp);
            Assert.AreEqual(4, instance.SpeciesId);

            // 1 defeat = +15 XP
            ProgressionService.ApplyBattleXp(instance, false, db.SpeciesById, rng);
            Assert.AreEqual(15, instance.Xp);

            // 2 wins = +70 XP -> 85 XP
            ProgressionService.ApplyBattleXp(instance, true, db.SpeciesById, rng);
            ProgressionService.ApplyBattleXp(instance, true, db.SpeciesById, rng);
            Assert.AreEqual(85, instance.Xp);
            Assert.AreEqual(4, instance.SpeciesId);

            // 3rd win = +35 XP -> 120 XP -> Evolves to Charmeleon (5) with 20 XP remainder
            var evoOutcome = ProgressionService.ApplyBattleXp(instance, true, db.SpeciesById, rng);
            Assert.AreEqual(1, evoOutcome.EvolutionsTriggered);
            Assert.AreEqual(5, instance.SpeciesId);
            Assert.AreEqual(20, instance.Xp);

            // Reach Charizard (6, no further evolution)
            for (int i = 0; i < 3; i++)
                ProgressionService.ApplyBattleXp(instance, true, db.SpeciesById, rng);
            Assert.AreEqual(6, instance.SpeciesId);

            // Accumulate 100+ XP at final stage -> permanent +2% Attack or Defense
            float prevAtkMul = instance.AttackBonusMultiplier;
            float prevDefMul = instance.DefenseBonusMultiplier;
            int totalBoosts = 0;
            for (int i = 0; i < 4; i++)
            {
                var res = ProgressionService.ApplyBattleXp(instance, true, db.SpeciesById, rng);
                totalBoosts += res.StatBoostsApplied;
            }
            Assert.GreaterOrEqual(totalBoosts, 1);
            Assert.IsTrue(instance.AttackBonusMultiplier > prevAtkMul || instance.DefenseBonusMultiplier > prevDefMul);
        }
    }
}
