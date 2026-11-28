using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GLTFast;
using PokeIsekai.Data;
using PokeIsekai.Presentation.Theme;
using UnityEngine;

namespace PokeIsekai.Presentation.Combat3D
{
    public sealed class LoadedPokemonModelResult
    {
        public GameObject Root;
        public float FinalHeight;
        public float GroundDeltaY;
        public List<Material> ConvertedMaterials = new List<Material>();
    }

    public sealed class PokemonModelLoader : MonoBehaviour
    {
        private Material _urpLitTemplate;

        private void Awake()
        {
            _urpLitTemplate = Resources.Load<Material>("Materials/PokemonUrpLitTemplate");
        }

        public async Task<LoadedPokemonModelResult> LoadAndPlaceAsync(
            int pokemonId,
            bool isShiny,
            int evolutionStage,
            bool isDemonKing,
            Transform anchor,
            PokemonAssetCacheService cacheService,
            bool faceOpponent,
            CancellationToken ct = default)
        {
            if (_urpLitTemplate == null)
            {
                _urpLitTemplate = Resources.Load<Material>("Materials/PokemonUrpLitTemplate");
            }

            var (bytes, sourceUri) = await cacheService.LoadModelGlbBytesAsync(pokemonId, isShiny, ct);

            var gltf = new GltfImport();
            bool loaded = await gltf.Load(bytes, sourceUri, cancellationToken: ct);
            if (!loaded)
            {
                throw new InvalidOperationException($"glTFast failed to load GLB for Pokemon {pokemonId}.");
            }

            var container = new GameObject($"Pokemon3D_{pokemonId}_{(isShiny ? "Shiny" : "Reg")}");
            container.transform.SetParent(anchor, false);
            container.transform.localPosition = Vector3.zero;
            container.transform.localRotation = Quaternion.Euler(0f, faceOpponent ? 180f : 0f, 0f);

            bool instOk = await gltf.InstantiateMainSceneAsync(container.transform, ct);
            if (!instOk)
            {
                Destroy(container);
                throw new InvalidOperationException($"glTFast failed to instantiate scene for Pokemon {pokemonId}.");
            }

            // 1. Convert glTFast materials to URP/Lit + enable updateWhenOffscreen
            var convertedMats = ConvertMaterialsToUrpLit(container, isShiny);

            // Wait one frame so SkinnedMeshRenderer bone transforms settle before BakeMesh
            await Task.Yield();
            Physics.SyncTransforms();

            if (TryComputeAccurateWorldBounds(container, out Bounds preBounds))
            {
                float targetHeight = isDemonKing ? 2.95f : evolutionStage switch
                {
                    <= 1 => 1.55f,
                    2 => 1.95f,
                    _ => 2.35f
                };
                float maxSpanLimit = isDemonKing ? 3.8f : 3.0f;

                float heightRatio = targetHeight / Mathf.Max(0.05f, preBounds.size.y);
                float maxDim = Mathf.Max(preBounds.size.x, preBounds.size.z, 0.05f);
                float spanRatio = maxSpanLimit / maxDim;
                float scaleFactor = Mathf.Clamp(Mathf.Min(heightRatio, spanRatio), 0.001f, 200f);

                container.transform.localScale *= scaleFactor;
                await Task.Yield();
                Physics.SyncTransforms();

                // 3. Recompute bounds after scaling and seat exact bounds.min.y on anchor.position.y + center XZ
                if (TryComputeAccurateWorldBounds(container, out Bounds postBounds))
                {
                    Vector3 offset = new Vector3(
                        anchor.position.x - postBounds.center.x,
                        anchor.position.y - postBounds.min.y,
                        anchor.position.z - postBounds.center.z);
                    container.transform.position += offset;
                    await Task.Yield();
                    Physics.SyncTransforms();

                    TryComputeAccurateWorldBounds(container, out Bounds finalBounds);
                    if (isShiny) AttachShinySparkleAura(container.transform, finalBounds);
                    return new LoadedPokemonModelResult
                    {
                        Root = container,
                        FinalHeight = finalBounds.size.y,
                        GroundDeltaY = Mathf.Abs(finalBounds.min.y - anchor.position.y),
                        ConvertedMaterials = convertedMats
                    };
                }
            }

            if (isShiny) AttachShinySparkleAura(container.transform, new Bounds(anchor.position + Vector3.up * 0.8f, Vector3.one));
            return new LoadedPokemonModelResult
            {
                Root = container,
                FinalHeight = 1.5f,
                GroundDeltaY = 0f,
                ConvertedMaterials = convertedMats
            };
        }

        private static void AttachShinySparkleAura(Transform parent, Bounds worldBounds)
        {
            var go = new GameObject("ShinySparkleAura");
            go.transform.position = worldBounds.center;
            go.transform.SetParent(parent, true);
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.playOnAwake = true;
            main.loop = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.6f, 1.2f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.25f, 0.75f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.16f);
            main.gravityModifier = -0.18f;
            main.startColor = new ParticleSystem.MinMaxGradient(Palette.ShinyGold, Palette.BoneText);
            var emission = ps.emission;
            emission.rateOverTime = 8f;
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = Mathf.Clamp(worldBounds.extents.magnitude * 0.55f, 0.4f, 1.4f);
            var mat = Resources.Load<Material>("Materials/ParticleTranslucentTemplate");
            if (mat != null) go.GetComponent<ParticleSystemRenderer>().material = mat;
        }

        private List<Material> ConvertMaterialsToUrpLit(GameObject root, bool isShiny)
        {
            var result = new List<Material>();
            var renderers = root.GetComponentsInChildren<Renderer>(true);
            foreach (var r in renderers)
            {
                if (r is SkinnedMeshRenderer smr)
                {
                    smr.updateWhenOffscreen = true;
                }

                var shared = r.sharedMaterials;
                var next = new Material[shared.Length];
                for (int i = 0; i < shared.Length; i++)
                {
                    Material src = shared[i];
                    Texture diffuse = ExtractDiffuseTexture(src);
                    Color baseFactor = ExtractBaseColorFactor(src);

                    Material lit = _urpLitTemplate != null
                        ? new Material(_urpLitTemplate)
                        : new Material(Shader.Find("Universal Render Pipeline/Lit"));

                    lit.name = (src != null ? src.name : "PokemonMat") + "_URPLit";
                    if (diffuse != null)
                    {
                        lit.SetTexture("_BaseMap", diffuse);
                        lit.SetTexture("_EmissionMap", diffuse);
                    }
                    lit.SetColor("_BaseColor", baseFactor);
                    lit.SetFloat("_Metallic", 0.04f);
                    lit.SetFloat("_Smoothness", 0.28f);
                    lit.EnableKeyword("_EMISSION");
                    lit.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
                    Color emitTint = isShiny ? new Color(0.32f, 0.28f, 0.16f, 1f) : new Color(0.25f, 0.25f, 0.25f, 1f);
                    lit.SetColor("_EmissionColor", emitTint);

                    next[i] = lit;
                    result.Add(lit);
                }
                r.sharedMaterials = next;
            }
            return result;
        }

        private static Texture ExtractDiffuseTexture(Material src)
        {
            if (src == null) return null;
            if (src.HasProperty("baseColorTexture"))
            {
                var tex = src.GetTexture("baseColorTexture");
                if (tex != null) return tex;
            }
            if (src.HasProperty("_BaseMap"))
            {
                var tex = src.GetTexture("_BaseMap");
                if (tex != null) return tex;
            }
            if (src.HasProperty("_MainTex"))
            {
                var tex = src.GetTexture("_MainTex");
                if (tex != null) return tex;
            }
            return null;
        }

        private static Color ExtractBaseColorFactor(Material src)
        {
            if (src == null) return Color.white;
            if (src.HasProperty("baseColorFactor")) return src.GetColor("baseColorFactor");
            if (src.HasProperty("_BaseColor")) return src.GetColor("_BaseColor");
            if (src.HasProperty("_Color")) return src.GetColor("_Color");
            return Color.white;
        }

        public static bool TryComputeAccurateWorldBounds(GameObject root, out Bounds bounds)
        {
            bounds = default;
            bool hasBounds = false;
            var baked = new Mesh();

            foreach (var smr in root.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                if (smr.sharedMesh == null || smr.sharedMesh.vertexCount == 0) continue;
                smr.BakeMesh(baked, false);
                var verts = baked.vertices;
                if (verts == null || verts.Length == 0) continue;

                // BakeMesh(false) produces skinned vertices already scaled by the transform/bone hierarchy;
                // transform only position & rotation into world space.
                Matrix4x4 trs = Matrix4x4.TRS(smr.transform.position, smr.transform.rotation, Vector3.one);
                for (int i = 0; i < verts.Length; i++)
                {
                    Vector3 wp = trs.MultiplyPoint3x4(verts[i]);
                    if (!hasBounds) { bounds = new Bounds(wp, Vector3.zero); hasBounds = true; }
                    else bounds.Encapsulate(wp);
                }
            }

            foreach (var mf in root.GetComponentsInChildren<MeshFilter>(true))
            {
                if (mf.sharedMesh == null || mf.sharedMesh.vertexCount == 0) continue;
                var verts = mf.sharedMesh.vertices;
                Matrix4x4 l2w = mf.transform.localToWorldMatrix;
                for (int i = 0; i < verts.Length; i++)
                {
                    Vector3 wp = l2w.MultiplyPoint3x4(verts[i]);
                    if (!hasBounds) { bounds = new Bounds(wp, Vector3.zero); hasBounds = true; }
                    else bounds.Encapsulate(wp);
                }
            }

            if (Application.isPlaying) Destroy(baked); else DestroyImmediate(baked);
            return hasBounds;
        }
    }
}
