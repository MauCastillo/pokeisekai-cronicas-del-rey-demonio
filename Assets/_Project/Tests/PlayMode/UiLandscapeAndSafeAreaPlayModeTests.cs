using System.Collections;
using NUnit.Framework;
using PokeIsekai.Presentation.Core;
using PokeIsekai.Presentation.UI.Widgets;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace PokeIsekai.Tests.PlayMode
{
    public class UiLandscapeAndSafeAreaPlayModeTests
    {
        [UnityTest]
        public IEnumerator Scene_EnforcesCanvasScaler_SafeArea_TouchTargets_AndNoTextOverflow()
        {
            yield return SceneManager.LoadSceneAsync("PokeIsekaiMain", LoadSceneMode.Single);
            yield return null;
            yield return null;

            var canvas = Object.FindAnyObjectByType<Canvas>();
            Assert.IsNotNull(canvas, "MainCanvas must exist in PokeIsekaiMain.");

            var scaler = canvas.GetComponent<CanvasScaler>();
            Assert.IsNotNull(scaler);
            Assert.AreEqual(CanvasScaler.ScaleMode.ScaleWithScreenSize, scaler.uiScaleMode);

            var safeFitter = canvas.GetComponentInChildren<SafeAreaFitter>(true);
            Assert.IsNotNull(safeFitter, "SafeAreaFitter must exist.");
            safeFitter.ApplySafeArea();

            Canvas.ForceUpdateCanvases();
            yield return null;

            // Verify Title screen buttons meet touch minimum and TMP labels don't overflow
            var app = Object.FindAnyObjectByType<GameAppController>();
            Assert.IsNotNull(app);
            Assert.AreEqual(GameAppState.Title, app.CurrentState);

            foreach (var btn in canvas.GetComponentsInChildren<Button>(false))
            {
                var rt = btn.GetComponent<RectTransform>();
                Assert.GreaterOrEqual(rt.rect.height, 48f, $"Button {btn.name} height {rt.rect.height} < 48px touch target.");
            }

            foreach (var tmp in canvas.GetComponentsInChildren<TextMeshProUGUI>(false))
            {
                tmp.ForceMeshUpdate();
                Assert.IsFalse(tmp.isTextOverflowing, $"TMP text '{tmp.name}' is overflowing: '{tmp.text}'");
            }
        }
    }
}
