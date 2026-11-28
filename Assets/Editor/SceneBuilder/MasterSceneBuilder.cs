using System.IO;
using PokeIsekai.Presentation.Audio;
using PokeIsekai.Presentation.Core;
using PokeIsekai.Presentation.Theme;
using PokeIsekai.Presentation.UI.Widgets;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace PokeIsekai.Editor.SceneBuilder
{
    public static class MasterSceneBuilder
    {
        public const string MainScenePath = "Assets/_Project/Scenes/PokeIsekaiMain.unity";

        public static void BuildMainScene()
        {
            Directory.CreateDirectory("Assets/_Project/Scenes");
            Directory.CreateDirectory("Assets/_Project/Settings");

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // 1. Gradient Ambient Lighting & Sky
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = Palette.AmbientSky;
            RenderSettings.ambientEquatorColor = Palette.AmbientEquator;
            RenderSettings.ambientGroundColor = Palette.AmbientGround;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = Palette.GetRealmColors(Domain.Models.RealmId.HiddenDepths).fog;
            RenderSettings.fogDensity = 0.016f;

            // 2. Main Camera with URP PostProcessing + CinemachineBrain + ImpulseListener
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.position = new Vector3(18f, 16f, -14f);
            camGo.transform.rotation = Quaternion.Euler(42f, 0f, 0f);
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Palette.ObsidianBg;
            cam.fieldOfView = 52f;
            var urpCam = camGo.AddComponent<UniversalAdditionalCameraData>();
            urpCam.renderPostProcessing = true;
            urpCam.volumeLayerMask = -1;
            camGo.AddComponent<CinemachineBrain>();
            camGo.AddComponent<CinemachineImpulseListener>();
            camGo.AddComponent<AudioListener>();

            // 3. Overworld & Battle Cinemachine Cameras
            var owCamGo = new GameObject("OverworldCinemachineCam");
            owCamGo.transform.position = new Vector3(18f, 15f, -13f);
            owCamGo.transform.rotation = Quaternion.Euler(42f, 0f, 0f);
            var owCam = owCamGo.AddComponent<CinemachineCamera>();
            owCam.Priority = 10;
            var owFollow = owCamGo.AddComponent<CinemachineFollow>();
            owFollow.FollowOffset = new Vector3(0f, 12.5f, -11.5f);
            owCamGo.AddComponent<CinemachineHardLookAt>();

            var battleCamGo = new GameObject("BattleCinemachineCam");
            battleCamGo.transform.position = new Vector3(-0.6f, 3.3f, -187.8f);
            var battleCam = battleCamGo.AddComponent<CinemachineCamera>();
            battleCam.Priority = 20;
            battleCamGo.AddComponent<CinemachineHardLookAt>();
            battleCamGo.SetActive(false);

            // 4. Directional Key & Rim Lights (Warm/Cool separation)
            var keyLightGo = new GameObject("KeyDirectionalLight");
            keyLightGo.transform.rotation = Quaternion.Euler(44f, -32f, 0f);
            var keyLight = keyLightGo.AddComponent<Light>();
            keyLight.type = LightType.Directional;
            keyLight.color = Palette.Hex("#FFE8C8");
            keyLight.intensity = 1.25f;
            keyLight.shadows = LightShadows.Soft;

            var rimLightGo = new GameObject("CoolRimDirectionalLight");
            rimLightGo.transform.rotation = Quaternion.Euler(28f, 145f, 0f);
            var rimLight = rimLightGo.AddComponent<Light>();
            rimLight.type = LightType.Directional;
            rimLight.color = Palette.Hex("#7CA8E8");
            rimLight.intensity = 0.45f;
            rimLight.shadows = LightShadows.None;

            // 5. Global Volume Profile (ACES, Bloom, Vignette, ColorAdjustments)
            string profilePath = "Assets/_Project/Settings/PokeIsekaiVolumeProfile.asset";
            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(profilePath);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, profilePath);
            }
            profile.components.Clear();

            var tone = profile.Add<Tonemapping>(true);
            tone.mode.value = TonemappingMode.ACES;
            tone.mode.overrideState = true;

            var bloom = profile.Add<Bloom>(true);
            bloom.threshold.value = 0.95f;
            bloom.threshold.overrideState = true;
            bloom.intensity.value = 0.35f;
            bloom.intensity.overrideState = true;
            bloom.scatter.value = 0.65f;
            bloom.scatter.overrideState = true;

            var vig = profile.Add<Vignette>(true);
            vig.intensity.value = 0.28f;
            vig.intensity.overrideState = true;
            vig.smoothness.value = 0.38f;
            vig.smoothness.overrideState = true;

            var ca = profile.Add<ColorAdjustments>(true);
            ca.contrast.value = 12f;
            ca.contrast.overrideState = true;
            ca.saturation.value = 8f;
            ca.saturation.overrideState = true;

            EditorUtility.SetDirty(profile);

            var volGo = new GameObject("GlobalPostProcessVolume");
            var vol = volGo.AddComponent<Volume>();
            vol.isGlobal = true;
            vol.sharedProfile = profile;

            // 6. EventSystem with InputSystemUIInputModule
            var esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
            esGo.AddComponent<InputSystemUIInputModule>();

            // 7. Screen-Space Camera UI Canvas (renders cleanly in both screen & camera captures!)
            var canvasGo = new GameObject("MainCanvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;

            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            canvasGo.AddComponent<GraphicRaycaster>();

            var safeGo = new GameObject("SafeAreaRoot", typeof(RectTransform), typeof(SafeAreaFitter));
            safeGo.transform.SetParent(canvasGo.transform, false);
            var safeRt = safeGo.GetComponent<RectTransform>();
            safeRt.anchorMin = Vector2.zero;
            safeRt.anchorMax = Vector2.one;
            safeRt.offsetMin = Vector2.zero;
            safeRt.offsetMax = Vector2.zero;

            // 8. GameAppController + AudioManager
            var appGo = new GameObject("GameAppController");
            appGo.AddComponent<AudioManager>();
            var appCtrl = appGo.AddComponent<GameAppController>();

            var so = new SerializedObject(appCtrl);
            so.FindProperty("_overworldCam").objectReferenceValue = owCam;
            so.FindProperty("_battleCam").objectReferenceValue = battleCam;
            so.FindProperty("_mainKeyLight").objectReferenceValue = keyLight;
            so.FindProperty("_safeAreaRoot").objectReferenceValue = safeRt;
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene, MainScenePath);
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(MainScenePath, true)
            };

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"[MasterSceneBuilder] Saved {MainScenePath} and added to EditorBuildSettings.");
        }
    }
}
