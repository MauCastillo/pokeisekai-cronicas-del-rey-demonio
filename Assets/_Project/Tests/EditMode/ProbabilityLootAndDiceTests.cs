using System.Linq;
using NUnit.Framework;
using PokeIsekai.Data;
using PokeIsekai.Domain.Models;
using PokeIsekai.Domain.Services;

namespace PokeIsekai.Tests.EditMode
{
    public class ProbabilityLootAndDiceTests
    {
        private const int Samples = 20000;

        [Test]
        public void Shiny_And_DualGender_And_Realm1Evolved_RatesMatchSpec()
        {
            var db = EmbeddedGameDatabase.LoadFromResources();
            var rng = new SeededRandomSource(2026);

            int shinies = 0;
            int males = 0;
            int females = 0;
            int realm1Evolved = 0;

            for (int i = 0; i < Samples; i++)
            {
                if (EncounterGenerator.RollShiny(rng)) shinies++;

                var g = EncounterGenerator.RollGender(GenderRule.MaleOrFemale5050, rng);
                if (g == PokemonGender.Male) males++;
                else if (g == PokemonGender.Female) females++;

                var sp = EncounterGenerator.PickWildSpeciesForRealm(db.Catalog, RealmId.HiddenDepths, false, rng);
                if (sp.EvolutionStage >= 2) realm1Evolved++;
            }

            Assert.AreEqual(0.15, (double)shinies / Samples, 0.012);
            Assert.AreEqual(0.50, (double)males / Samples, 0.015);
            Assert.AreEqual(0.50, (double)females / Samples, 0.015);
            Assert.AreEqual(0.10, (double)realm1Evolved / Samples, 0.012);
        }

        [Test]
        public void InfatuationTrait_Is8PercentBase_And33PercentForShinyFemale()
        {
            var rng = new SeededRandomSource(999);
            int baseCount = 0;
            int shinyFemaleCount = 0;

            for (int i = 0; i < Samples; i++)
            {
                if (EncounterGenerator.RollInfatuated(false, PokemonGender.Female, rng)) baseCount++;
                if (EncounterGenerator.RollInfatuated(true, PokemonGender.Female, rng)) shinyFemaleCount++;
            }

            Assert.AreEqual(0.08, (double)baseCount / Samples, 0.01);
            Assert.AreEqual(0.33, (double)shinyFemaleCount / Samples, 0.015);
        }

        [Test]
        public void BaldursGateAttackOutcome_DistributionIs10_20_60_10()
        {
            var rng = new SeededRandomSource(777);
            int miss = 0, graze = 0, normal = 0, crit = 0;

            for (int i = 0; i < Samples; i++)
            {
                switch (CombatEngine.RollAttackOutcome(rng))
                {
                    case AttackOutcome.Miss: miss++; break;
                    case AttackOutcome.Graze: graze++; break;
                    case AttackOutcome.NormalHit: normal++; break;
                    case AttackOutcome.CriticalMax: crit++; break;
                }
            }

            Assert.AreEqual(Samples, miss + graze + normal + crit);
            Assert.AreEqual(0.10, (double)miss / Samples, 0.01);
            Assert.AreEqual(0.20, (double)graze / Samples, 0.012);
            Assert.AreEqual(0.60, (double)normal / Samples, 0.015);
            Assert.AreEqual(0.10, (double)crit / Samples, 0.01);
        }

        [Test]
        public void BonusLoot_IsMutuallyExclusive_15_5_1_WithExpectedValue030()
        {
            var rng = new SeededRandomSource(555);
            int p1 = 0, p2 = 0, p5 = 0, none = 0;
            double totalBonus = 0;

            for (int i = 0; i < Samples; i++)
            {
                var tier = BonusLootService.RollVictoryBonus(rng);
                totalBonus += (int)tier;
                switch (tier)
                {
                    case BonusTier.Plus1: p1++; break;
                    case BonusTier.Plus2: p2++; break;
                    case BonusTier.Plus5: p5++; break;
                    default: none++; break;
                }
            }

            Assert.AreEqual(Samples, p1 + p2 + p5 + none);
            Assert.AreEqual(0.15, (double)p1 / Samples, 0.01);
            Assert.AreEqual(0.05, (double)p2 / Samples, 0.008);
            Assert.AreEqual(0.01, (double)p5 / Samples, 0.004);
            Assert.AreEqual(0.79, (double)none / Samples, 0.012);
            Assert.AreEqual(0.30, totalBonus / Samples, 0.025);
        }

        [Test]
        public void DiceEngine_AddsBonusToRoll_AndScalesDcByEvolutionStage()
        {
            int dc1 = DiceEngine.GetRecruitmentDifficultyClass(1);
            int dc2 = DiceEngine.GetRecruitmentDifficultyClass(2);
            int dc3 = DiceEngine.GetRecruitmentDifficultyClass(3);

            Assert.Less(dc1, dc2);
            Assert.Less(dc2, dc3);

            var fixedRng = new FixedRollRng(3); // natural roll = 3
            var escapeFail = DiceEngine.RollD20(5, 0, fixedRng);
            var escapePassWithBonus = DiceEngine.RollD20(5, 2, fixedRng);

            Assert.IsFalse(escapeFail.Success);
            Assert.AreEqual(5, escapePassWithBonus.Total);
            Assert.IsTrue(escapePassWithBonus.Success);
        }

        private sealed class FixedRollRng : IRandomSource
        {
            private readonly int _roll;
            public FixedRollRng(int roll) => _roll = roll;
            public double NextDouble() => 0.5;
            public int NextInt(int minInclusive, int maxExclusive) => _roll;
        }
    }
}
