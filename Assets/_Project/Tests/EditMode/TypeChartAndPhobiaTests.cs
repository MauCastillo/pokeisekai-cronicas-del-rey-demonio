using NUnit.Framework;
using PokeIsekai.Domain.Models;
using PokeIsekai.Domain.Services;

namespace PokeIsekai.Tests.EditMode
{
    public class TypeChartAndPhobiaTests
    {
        [Test]
        public void TypeChart_CoversAllOfficialMultipliers()
        {
            Assert.AreEqual(0f, TypeChart.GetEffectiveness(ElementType.Normal, ElementType.Ghost), 0.001f);
            Assert.AreEqual(0f, TypeChart.GetEffectiveness(ElementType.Electric, ElementType.Ground), 0.001f);
            Assert.AreEqual(0.25f, TypeChart.GetEffectiveness(ElementType.Fire, ElementType.Water, ElementType.Rock), 0.001f);
            Assert.AreEqual(0.5f, TypeChart.GetEffectiveness(ElementType.Water, ElementType.Grass), 0.001f);
            Assert.AreEqual(1f, TypeChart.GetEffectiveness(ElementType.Normal, ElementType.Water), 0.001f);
            Assert.AreEqual(2f, TypeChart.GetEffectiveness(ElementType.Fire, ElementType.Grass), 0.001f);
            Assert.AreEqual(4f, TypeChart.GetEffectiveness(ElementType.Ice, ElementType.Dragon, ElementType.Flying), 0.001f);
        }

        [Test]
        public void PhobiaRules_ApplyExact10PercentExtraDamageForMatchingTypes()
        {
            Assert.IsTrue(PhobiaRules.IsTypeMatchingPhobia(PhobiaType.Darkness, ElementType.Dark));
            Assert.IsTrue(PhobiaRules.IsTypeMatchingPhobia(PhobiaType.Darkness, ElementType.Ghost));
            Assert.IsFalse(PhobiaRules.IsTypeMatchingPhobia(PhobiaType.Darkness, ElementType.Bug));

            Assert.IsTrue(PhobiaRules.IsTypeMatchingPhobia(PhobiaType.Insects, ElementType.Bug));
            Assert.IsFalse(PhobiaRules.IsTypeMatchingPhobia(PhobiaType.Insects, ElementType.Dark));

            Assert.IsTrue(PhobiaRules.IsTypeMatchingPhobia(PhobiaType.Death, ElementType.Ghost));
            Assert.IsTrue(PhobiaRules.IsTypeMatchingPhobia(PhobiaType.Death, ElementType.Poison));
            Assert.IsTrue(PhobiaRules.IsTypeMatchingPhobia(PhobiaType.Death, ElementType.Dark));

            var darkAttacker = new PokemonInstance { Name = "Darkrai", PrimaryType = ElementType.Dark, EffectiveAttack = 100 };
            var waterDefender1 = new PokemonInstance { Name = "Squirtle", PrimaryType = ElementType.Water, MaxHp = 500, CurrentHp = 500, EffectiveDefense = 60 };
            var waterDefender2 = waterDefender1.Clone();
            var move = new MoveDefinition { Name = "Pulse", Type = ElementType.Dark, Power = 60, Accuracy = 100 };

            // Deterministic RNG yielding NormalHit (0.5 falls in [0.30, 0.90))
            var fixedRng = new FixedDoubleRng(0.50);
            var noPhobiaHit = CombatEngine.ExecuteStrike(darkAttacker, waterDefender1, move, PhobiaType.Insects, fixedRng);
            var phobiaHit = CombatEngine.ExecuteStrike(darkAttacker, waterDefender2, move, PhobiaType.Darkness, fixedRng);

            Assert.IsFalse(noPhobiaHit.PhobiaTriggered);
            Assert.IsTrue(phobiaHit.PhobiaTriggered);
            Assert.AreEqual(1.10f, (float)phobiaHit.DamageDealt / noPhobiaHit.DamageDealt, 0.03f);
        }

        private sealed class FixedDoubleRng : IRandomSource
        {
            private readonly double _v;
            public FixedDoubleRng(double v) => _v = v;
            public double NextDouble() => _v;
            public int NextInt(int minInclusive, int maxExclusive) => minInclusive;
        }
    }
}
