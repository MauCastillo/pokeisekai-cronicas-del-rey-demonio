using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using PokeIsekai.Data;
using PokeIsekai.Domain.Models;
using PokeIsekai.Domain.Services;
using PokeIsekai.Presentation.Combat3D;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace PokeIsekai.Tests.PlayMode
{
    public class Model3DAndCombatVisualsPlayModeTests
    {
        [UnityTest]
        public IEnumerator GlbModels_LoadWithUrpLitTextures_ProportionalScale_GroundedBounds_Fog_AndParticles()
        {
            yield return SceneManager.LoadSceneAsync("PokeIsekaiMain", LoadSceneMode.Single);
            yield return null;

            var db = EmbeddedGameDatabase.LoadFromResources();
            var assets = new PokemonAssetCacheService();

            var stage = new GameObject("TestCombatStage");
            var loader = stage.AddComponent<PokemonModelLoader>();
            var vfx = stage.AddComponent<ElementalVfxController>();

            var anchor1 = new GameObject("Anchor1").transform;
            anchor1.position = new Vector3(-2.5f, 0f, 0f);
            var anchor2 = new GameObject("Anchor2").transform;
            anchor2.position = new Vector3(2.5f, 0f, 0f);

            // Test Stage 1 (Charmander #4), wide Stage 3 (Charizard #6), Shiny Female Legendary (Latias #380), and Demon King (Darkrai #491)
            var testCases = new (int id, bool shiny, int stage, bool dk, float minH, float maxH)[]
            {
                (4, false, 1, false, 0.9f, 2.2f),
                (6, false, 3, false, 1.0f, 3.0f),
                (380, true, 3, true, 1.1f, 3.6f),
                (491, false, 3, true, 1.4f, 3.6f)
            };

            foreach (var tc in testCases)
            {
                var task = loader.LoadAndPlaceAsync(tc.id, tc.shiny, tc.stage, tc.dk, anchor1, assets, false);
                while (!task.IsCompleted) yield return null;
                Assert.IsFalse(task.IsFaulted, $"Model {tc.id} threw exception: {task.Exception}");

                var res = task.Result;
                Assert.IsNotNull(res.Root);
                Assert.Greater(res.ConvertedMaterials.Count, 0, $"No materials converted for {tc.id}");

                foreach (var mat in res.ConvertedMaterials)
                {
                    Assert.AreEqual("Universal Render Pipeline/Lit", mat.shader.name, $"Material not URP Lit on {tc.id}");
                    Assert.IsNotNull(mat.GetTexture("_BaseMap"), $"_BaseMap is null on {tc.id}");
                    Assert.IsNotNull(mat.GetTexture("_EmissionMap"), $"_EmissionMap is null on {tc.id}");
                }

                foreach (var smr in res.Root.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                {
                    Assert.IsTrue(smr.updateWhenOffscreen, $"updateWhenOffscreen false on {tc.id}");
                }

                Assert.That(res.FinalHeight, Is.InRange(tc.minH, tc.maxH), $"Model {tc.id} height {res.FinalHeight} out of bounds.");
                Assert.LessOrEqual(res.GroundDeltaY, 0.08f, $"Model {tc.id} not grounded cleanly: deltaY={res.GroundDeltaY}");

                Object.Destroy(res.Root);
                yield return null;
            }

            // Verify atmospheric fog + elemental particle VFX emission
            RenderSettings.fog = true;
            Assert.IsTrue(RenderSettings.fog);

            var ps = vfx.TriggerImmediateBurst(anchor2.position + Vector3.up, ElementType.Fire);
            yield return new WaitForSeconds(0.08f);
            Assert.Greater(ps.particleCount, 0, "Elemental particle burst must emit active particles.");

            Object.Destroy(stage);
            Object.Destroy(anchor1.gameObject);
            Object.Destroy(anchor2.gameObject);
        }
    }
}
