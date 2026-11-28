using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace PokeIsekai.Editor.ProjectBootstrap
{
    public static class ProjectConfigurator
    {
        public static void ConfigureProject()
        {
            // 1. Import TextMeshPro Essential Resources if missing
            if (!AssetDatabase.IsValidFolder("Assets/TextMesh Pro"))
            {
                TMPro.TMP_PackageResourceImporter.ImportResources(true, false, false);
                AssetDatabase.Refresh();
            }

            // 2. Mobile-First Landscape Orientation Lock
            PlayerSettings.companyName = "MaoCastilloDev";
            PlayerSettings.productName = "PokeIsekai: Cronicas del Rey Demonio";
            PlayerSettings.bundleVersion = "1.0.0";
            PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.runInBackground = true;

            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;

            // Android Settings
            PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android, "com.maocastillo.pokeisekai");
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetApiCompatibilityLevel(UnityEditor.Build.NamedBuildTarget.Android, ApiCompatibilityLevel.NET_Standard);

            // WebGL Settings (decompression fallback so GitHub Pages serves cleanly)
            PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.WebGL, "com.maocastillo.pokeisekai");
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.decompressionFallback = true;
            PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly;
            PlayerSettings.WebGL.dataCaching = true;

            // Standalone Settings
            PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Standalone, "com.maocastillo.pokeisekai");

            // 3. Ensure URP HDR is enabled on all URP Pipeline Assets
            string[] urpGuids = AssetDatabase.FindAssets("t:UniversalRenderPipelineAsset");
            foreach (string guid in urpGuids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var urpAsset = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(path);
                if (urpAsset != null)
                {
                    urpAsset.supportsHDR = true;
                    urpAsset.msaaSampleCount = 2;
                    urpAsset.shadowDistance = 65f;
                    EditorUtility.SetDirty(urpAsset);
                }
            }

            // 4. Create serialized URP Lit Template Material & Particle Template Material (prevents shader stripping)
            Directory.CreateDirectory("Assets/Resources/Materials");
            string whiteTexPath = "Assets/Resources/Materials/DefaultWhiteTex.png";
            if (!File.Exists(whiteTexPath))
            {
                var whiteTex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
                var pixels = new Color[16];
                for (int i = 0; i < pixels.Length; i++) pixels[i] = Color.white;
                whiteTex.SetPixels(pixels);
                whiteTex.Apply();
                File.WriteAllBytes(whiteTexPath, whiteTex.EncodeToPNG());
                Object.DestroyImmediate(whiteTex);
                AssetDatabase.ImportAsset(whiteTexPath, ImportAssetOptions.ForceUpdate);
            }

            var savedWhiteTex = AssetDatabase.LoadAssetAtPath<Texture2D>(whiteTexPath);

            string litMatPath = "Assets/Resources/Materials/PokemonUrpLitTemplate.mat";
            var litShader = Shader.Find("Universal Render Pipeline/Lit");
            if (litShader == null)
            {
                throw new System.InvalidOperationException("Shader 'Universal Render Pipeline/Lit' not found!");
            }

            var litMat = AssetDatabase.LoadAssetAtPath<Material>(litMatPath);
            if (litMat == null)
            {
                litMat = new Material(litShader);
                AssetDatabase.CreateAsset(litMat, litMatPath);
            }
            litMat.shader = litShader;
            litMat.SetTexture("_BaseMap", savedWhiteTex);
            litMat.SetColor("_BaseColor", Color.white);
            litMat.SetFloat("_Metallic", 0.04f);
            litMat.SetFloat("_Smoothness", 0.28f);
            litMat.EnableKeyword("_EMISSION");
            litMat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            litMat.SetTexture("_EmissionMap", savedWhiteTex);
            litMat.SetColor("_EmissionColor", new Color(0.24f, 0.24f, 0.24f, 1f));
            EditorUtility.SetDirty(litMat);

            string particleTexPath = "Assets/Resources/Materials/ParticleSoftCircle.png";
            if (!File.Exists(particleTexPath))
            {
                const int sz = 64;
                var circleTex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
                var cPixels = new Color[sz * sz];
                float half = (sz - 1) * 0.5f;
                for (int y = 0; y < sz; y++)
                {
                    for (int x = 0; x < sz; x++)
                    {
                        float dx = (x - half) / half;
                        float dy = (y - half) / half;
                        float d = Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy));
                        float alpha = d * d;
                        cPixels[y * sz + x] = new Color(1f, 1f, 1f, alpha);
                    }
                }
                circleTex.SetPixels(cPixels);
                circleTex.Apply();
                File.WriteAllBytes(particleTexPath, circleTex.EncodeToPNG());
                Object.DestroyImmediate(circleTex);
                AssetDatabase.ImportAsset(particleTexPath, ImportAssetOptions.ForceUpdate);
            }
            var savedCircleTex = AssetDatabase.LoadAssetAtPath<Texture2D>(particleTexPath);

            string particleMatPath = "Assets/Resources/Materials/ParticleTranslucentTemplate.mat";
            var particleShader = Shader.Find("Universal Render Pipeline/Particles/Unlit") ?? Shader.Find("Sprites/Default");
            var particleMat = AssetDatabase.LoadAssetAtPath<Material>(particleMatPath);
            if (particleMat == null)
            {
                particleMat = new Material(particleShader);
                AssetDatabase.CreateAsset(particleMat, particleMatPath);
            }
            particleMat.shader = particleShader;
            if (particleMat.HasProperty("_Surface"))
            {
                particleMat.SetFloat("_Surface", 1f); // Transparent
                particleMat.SetFloat("_Blend", 0f);
                particleMat.SetFloat("_ZWrite", 0f);
                particleMat.SetOverrideTag("RenderType", "Transparent");
                particleMat.renderQueue = (int)RenderQueue.Transparent;
                particleMat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            }
            particleMat.SetTexture("_BaseMap", savedCircleTex);
            particleMat.SetColor("_BaseColor", Color.white);
            EditorUtility.SetDirty(particleMat);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[ProjectConfigurator] PokeIsekai project configured cleanly (Landscape, URP HDR, TMP, Materials).");
        }
    }
}
