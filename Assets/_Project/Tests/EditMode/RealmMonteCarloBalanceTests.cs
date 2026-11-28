using NUnit.Framework;
using PokeIsekai.Data;
using PokeIsekai.Domain.Models;
using PokeIsekai.Domain.Services;

namespace PokeIsekai.Tests.EditMode
{
    public class RealmMonteCarloBalanceTests
    {
        [Test]
        public void MonteCarlo_ValidatesAttritionTargetsAcrossRealms2_3_And_4()
        {
            var db = EmbeddedGameDatabase.LoadFromResources();

            var r1 = RealmBalanceSimulator.SimulateRealmAttrition(db.Catalog, RealmId.HiddenDepths, 1500, 11);
            var r2 = RealmBalanceSimulator.SimulateRealmAttrition(db.Catalog, RealmId.WitheredForest, 2000, 22);
            var r3 = RealmBalanceSimulator.SimulateRealmAttrition(db.Catalog, RealmId.SilentFrost, 2000, 33);
            var r4 = RealmBalanceSimulator.SimulateRealmAttrition(db.Catalog, RealmId.ObsidianCitadel, 2000, 44);

            UnityEngine.Debug.Log(
                $"[MonteCarlo] R1={r1.AverageLivesLost:F3} (win {r1.PlayerWinRate:P1}), " +
                $"R2={r2.AverageLivesLost:F3} (win {r2.PlayerWinRate:P1}), " +
                $"R3={r3.AverageLivesLost:F3} (win {r3.PlayerWinRate:P1}), " +
                $"R4={r4.AverageLivesLost:F3} (win {r4.PlayerWinRate:P1})");

            Assert.Less(r1.AverageLivesLost, 1.35, "Realm 1 should be welcoming.");
            Assert.GreaterOrEqual(r2.AverageLivesLost, 1.50, "Realm 2 must average >= 1.5 lives lost.");
            Assert.That(r3.AverageLivesLost, Is.InRange(1.85, 2.15), "Realm 3 must average ~2.0 lives lost.");
            Assert.That(r4.AverageLivesLost, Is.InRange(2.18, 2.52), "Realm 4 must average ~2.33 lives lost.");
        }
    }
}
