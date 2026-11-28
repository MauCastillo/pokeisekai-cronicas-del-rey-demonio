using System.IO;
using NUnit.Framework;
using PokeIsekai.Data;
using PokeIsekai.Domain.Models;
using PokeIsekai.Domain.Services;

namespace PokeIsekai.Tests.EditMode
{
    public class DefeatEscapeAndDemonKingTests
    {
        [Test]
        public void WildDefeatEscape_ResetsFullRunInRealms1And2_AndCheckpointInRealms3And4()
        {
            var db = EmbeddedGameDatabase.LoadFromResources();
            var rng = new SeededRandomSource(303);
            var starter = db.GetSpecies(4);

            Assert.AreEqual(5, DiceEngine.GetEscapeDifficultyClass(RealmId.HiddenDepths));

            // Realm 1 & 2 failed escape -> Total Game Over
            var run1 = RunFlowAndCheckpointService.CreateNewRun(PhobiaType.Darkness, starter, db.Catalog, db.DemonKings, rng);
            run1.CurrentRealm = RealmId.WitheredForest;
            Assert.AreEqual(PostDefeatResolution.Escaped, RunFlowAndCheckpointService.ResolveWildDefeatAndEscape(run1, true));
            Assert.IsTrue(run1.HasActiveRun);
            Assert.AreEqual(PostDefeatResolution.TotalGameOver, RunFlowAndCheckpointService.ResolveWildDefeatAndEscape(run1, false));
            Assert.IsFalse(run1.HasActiveRun);

            // Realm 3 & 4 failed escape -> Checkpoint Reset preserving prior roster
            var run3 = RunFlowAndCheckpointService.CreateNewRun(PhobiaType.Insects, starter, db.Catalog, db.DemonKings, rng);
            run3.Roster.Add(EncounterGenerator.InstantiateStarter(db.GetSpecies(7), rng));
            run3.CurrentRealm = RealmId.SilentFrost;
            RunFlowAndCheckpointService.CaptureRealmCheckpoint(run3);
            // Add a temporary recruit in Realm 3 that should roll back to checkpoint
            run3.Roster.Add(EncounterGenerator.InstantiateStarter(db.GetSpecies(25), rng));

            var res3 = RunFlowAndCheckpointService.ResolveWildDefeatAndEscape(run3, false);
            Assert.AreEqual(PostDefeatResolution.RealmCheckpointReset, res3);
            Assert.IsTrue(run3.HasActiveRun);
            Assert.AreEqual(RealmId.SilentFrost, run3.CurrentRealm);
            Assert.AreEqual(2, run3.Roster.Count);
        }

        [Test]
        public void DemonKing_AllowsMax3Attempts_ShowsSkullAfter1st_AndPersistsChroniclesOnWin()
        {
            var db = EmbeddedGameDatabase.LoadFromResources();
            var rng = new SeededRandomSource(404);
            var run = RunFlowAndCheckpointService.CreateNewRun(PhobiaType.Death, db.GetSpecies(656), db.Catalog, db.DemonKings, rng);

            Assert.IsFalse(RunFlowAndCheckpointService.ShouldShowDemonKingSkullHud(run));
            Assert.IsFalse(RunFlowAndCheckpointService.ResolveDemonKingDefeat(run)); // 1/3
            Assert.IsTrue(RunFlowAndCheckpointService.ShouldShowDemonKingSkullHud(run));
            Assert.IsFalse(RunFlowAndCheckpointService.ResolveDemonKingDefeat(run)); // 2/3
            Assert.IsTrue(RunFlowAndCheckpointService.ResolveDemonKingDefeat(run));  // 3/3 -> Full Reset!
            Assert.IsFalse(run.HasActiveRun);

            // Victory unlocks Forbidden Chronicles persistently
            string tempDir = Path.Combine(Path.GetTempPath(), "PokeIsekaiTestSaves_" + System.Guid.NewGuid().ToString("N"));
            try
            {
                var repo = new SaveRepository(tempDir);
                var runWin = RunFlowAndCheckpointService.CreateNewRun(PhobiaType.Darkness, db.GetSpecies(722), db.Catalog, db.DemonKings, rng);
                var meta = repo.LoadMetaProgression();
                Assert.IsFalse(meta.ForbiddenChroniclesUnlocked);

                RunFlowAndCheckpointService.ResolveDemonKingVictory(runWin, meta);
                repo.SaveMetaProgression(meta);

                var reloaded = repo.LoadMetaProgression();
                Assert.IsTrue(reloaded.ForbiddenChroniclesUnlocked);
                Assert.Contains(runWin.DemonKingPokemonId, reloaded.DefeatedDemonKingIds);
            }
            finally
            {
                if (Directory.Exists(tempDir)) Directory.Delete(tempDir, true);
            }
        }
    }
}
