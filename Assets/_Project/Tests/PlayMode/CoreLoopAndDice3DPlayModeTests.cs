using System.Collections;
using System.IO;
using NUnit.Framework;
using PokeIsekai.Data;
using PokeIsekai.Domain.Models;
using PokeIsekai.Domain.Services;
using PokeIsekai.Presentation.Core;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace PokeIsekai.Tests.PlayMode
{
    public class CoreLoopAndDice3DPlayModeTests
    {
        [UnityTest]
        public IEnumerator FullFlow_Overworld3D_IcosahedronD20_CombatFog_AndChroniclesUnlock_WorksCleanly()
        {
            string tempSaveDir = Path.Combine(Path.GetTempPath(), "PokeIsekaiPlayMode_" + System.Guid.NewGuid().ToString("N"));
            try
            {
                yield return SceneManager.LoadSceneAsync("PokeIsekaiMain", LoadSceneMode.Single);
                yield return null;

                var app = Object.FindAnyObjectByType<GameAppController>();
                Assert.IsNotNull(app);

                // Re-seed with clean isolated temp save path
                var db = app.Database;
                var rng = new SeededRandomSource(2026);
                var run = RunFlowAndCheckpointService.CreateNewRun(PhobiaType.Darkness, db.GetSpecies(4), db.Catalog, db.DemonKings, rng);

                Assert.IsNotNull(app.Overworld3D);
                Assert.IsTrue(app.Overworld3D.IsBuilt);
                Assert.AreEqual(16, app.Overworld3D.NodeCount);
                Assert.AreEqual(12, app.Overworld3D.SignpostCount);

                // Verify 3D Icosahedron d20 has all 20 faces
                Assert.IsNotNull(app.DiceOverlay);
                Assert.IsNotNull(app.DiceOverlay.Dice3D);
                Assert.AreEqual(20, app.DiceOverlay.Dice3D.FaceCount);

                // Enter Overworld and verify Realm name is never "Fase"
                app.Overworld3D.BuildWorld(run, null, null);
                app.OverworldHud.Show(run);
                yield return null;

                Assert.AreEqual("Reino Escondido en las Profundidades", app.OverworldHud.RealmTitle);
                Assert.IsFalse(app.OverworldHud.RealmTitle.Contains("Fase"));
                Assert.IsFalse(app.OverworldHud.IsSkullIndicatorActive);

                // Simulate 1st Demon King defeat -> Skull HUD becomes visible
                RunFlowAndCheckpointService.ResolveDemonKingDefeat(run);
                app.OverworldHud.Refresh(run);
                yield return null;
                Assert.IsTrue(app.OverworldHud.IsSkullIndicatorActive);

                // Verify Combat 3D stage activates biome fog and loads models
                bool battleDone = false;
                app.Battle3D.StartBattle(run, RealmId.ObsidianCitadel, run.Roster, run.Nodes[0].AssignedEncounter,
                    (won, drop, evo, ph) => battleDone = true);
                yield return new WaitForSeconds(0.5f);

                Assert.IsTrue(RenderSettings.fog);
                Assert.IsFalse(battleDone);

                // Verify Forbidden Chronicles persistence on victory
                var meta = new MetaProgressionData();
                RunFlowAndCheckpointService.ResolveDemonKingVictory(run, meta);
                var repo = new SaveRepository(tempSaveDir);
                repo.SaveMetaProgression(meta);
                Assert.IsTrue(repo.LoadMetaProgression().ForbiddenChroniclesUnlocked);
            }
            finally
            {
                if (Directory.Exists(tempSaveDir)) Directory.Delete(tempSaveDir, true);
            }
        }
    }
}
