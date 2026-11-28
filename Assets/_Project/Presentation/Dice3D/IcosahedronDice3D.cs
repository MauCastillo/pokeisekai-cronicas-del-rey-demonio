using System.Collections;
using System.Collections.Generic;
using PokeIsekai.Presentation.Theme;
using TMPro;
using UnityEngine;

namespace PokeIsekai.Presentation.Dice3D
{
    public sealed class IcosahedronDice3D : MonoBehaviour
    {
        private readonly List<Vector3> _faceNormals = new List<Vector3>(20);
        private readonly List<TextMeshPro> _faceLabels = new List<TextMeshPro>(20);
        private Transform _meshRoot;
        private bool _isBuilt;

        public int FaceCount => _faceLabels.Count;

        private void Awake()
        {
            EnsureBuilt();
        }

        public void EnsureBuilt()
        {
            if (_isBuilt) return;
            _isBuilt = true;

            _meshRoot = new GameObject("IcosahedronMesh").transform;
            _meshRoot.SetParent(transform, false);

            var mf = _meshRoot.gameObject.AddComponent<MeshFilter>();
            var mr = _meshRoot.gameObject.AddComponent<MeshRenderer>();
            mr.material = Palette.CreateUrpLitMaterial(Palette.Hex("#1A0B14"), 0.55f, 0.35f, Palette.CrimsonAccent * 0.25f);

            Mesh mesh = BuildIcosahedronMesh(1.05f, out List<Vector3> centers, out List<Vector3> normals);
            mf.sharedMesh = mesh;

            _faceNormals.Clear();
            _faceLabels.Clear();

            for (int i = 0; i < 20; i++)
            {
                _faceNormals.Add(normals[i]);
                var lblGo = new GameObject($"Face_{i + 1}");
                lblGo.transform.SetParent(_meshRoot, false);
                lblGo.transform.localPosition = centers[i] + normals[i] * 0.025f;
                lblGo.transform.localRotation = Quaternion.LookRotation(-normals[i], Vector3.up);

                var tmp = lblGo.AddComponent<TextMeshPro>();
                tmp.text = (i + 1).ToString();
                tmp.fontSize = 2.9f;
                tmp.alignment = TextAlignmentOptions.Center;
                tmp.fontStyle = FontStyles.Bold;
                tmp.color = (i == 19) ? Palette.ShinyGold : (i == 0 ? Palette.CrimsonGlow : Palette.BoneText);
                var rt = tmp.GetComponent<RectTransform>();
                rt.sizeDelta = new Vector2(0.8f, 0.8f);
                _faceLabels.Add(tmp);
            }
        }

        public IEnumerator RollToFaceRoutine(int targetFace1To20, Vector3 cameraForward)
        {
            EnsureBuilt();
            int idx = Mathf.Clamp(targetFace1To20 - 1, 0, 19);
            Vector3 desiredWorldNormal = (-cameraForward).normalized;
            Quaternion targetLocalRot = Quaternion.FromToRotation(_faceNormals[idx], desiredWorldNormal);

            Vector3 startPos = new Vector3(0f, 1.4f, 0f);
            float duration = 1.05f;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float u = Mathf.Clamp01(elapsed / duration);

                // Multi-bounce vertical curve
                float bounce = Mathf.Abs(Mathf.Sin(u * Mathf.PI * 3.0f)) * (1f - u) * 0.9f;
                transform.localPosition = new Vector3(0f, bounce, 0f);

                if (u < 0.72f)
                {
                    _meshRoot.Rotate(new Vector3(540f, 760f, 420f) * Time.unscaledDeltaTime, Space.Self);
                }
                else
                {
                    float settleU = (u - 0.72f) / 0.28f;
                    _meshRoot.localRotation = Quaternion.Slerp(_meshRoot.localRotation, targetLocalRot, Ease.OutCubic(settleU));
                }
                yield return null;
            }

            transform.localPosition = Vector3.zero;
            _meshRoot.localRotation = targetLocalRot;
        }

        private static Mesh BuildIcosahedronMesh(float radius, out List<Vector3> faceCenters, out List<Vector3> faceNormals)
        {
            float t = (1f + Mathf.Sqrt(5f)) * 0.5f;
            Vector3[] v =
            {
                new Vector3(-1, t, 0).normalized * radius,
                new Vector3( 1, t, 0).normalized * radius,
                new Vector3(-1,-t, 0).normalized * radius,
                new Vector3( 1,-t, 0).normalized * radius,
                new Vector3( 0,-1, t).normalized * radius,
                new Vector3( 0, 1, t).normalized * radius,
                new Vector3( 0,-1,-t).normalized * radius,
                new Vector3( 0, 1,-t).normalized * radius,
                new Vector3( t, 0,-1).normalized * radius,
                new Vector3( t, 0, 1).normalized * radius,
                new Vector3(-t, 0,-1).normalized * radius,
                new Vector3(-t, 0, 1).normalized * radius
            };

            int[] tris =
            {
                0,11,5,  0,5,1,   0,1,7,   0,7,10,  0,10,11,
                1,5,9,   5,11,4,  11,10,2, 10,7,6,  7,1,8,
                3,9,4,   3,4,2,   3,2,6,   3,6,8,   3,8,9,
                4,9,5,   2,4,11,  6,2,10,  8,6,7,   9,8,1
            };

            var vertices = new Vector3[60];
            var normals = new Vector3[60];
            var indices = new int[60];
            faceCenters = new List<Vector3>(20);
            faceNormals = new List<Vector3>(20);

            for (int f = 0; f < 20; f++)
            {
                Vector3 a = v[tris[f * 3]];
                Vector3 b = v[tris[f * 3 + 1]];
                Vector3 c = v[tris[f * 3 + 2]];
                Vector3 center = (a + b + c) / 3f;
                Vector3 normal = Vector3.Cross(b - a, c - a).normalized;
                if (Vector3.Dot(normal, center) < 0f)
                {
                    (b, c) = (c, b);
                    normal = -normal;
                }

                vertices[f * 3] = a;
                vertices[f * 3 + 1] = b;
                vertices[f * 3 + 2] = c;
                normals[f * 3] = normals[f * 3 + 1] = normals[f * 3 + 2] = normal;
                indices[f * 3] = f * 3;
                indices[f * 3 + 1] = f * 3 + 1;
                indices[f * 3 + 2] = f * 3 + 2;

                faceCenters.Add(center);
                faceNormals.Add(normal);
            }

            var mesh = new Mesh { name = "ProceduralD20Icosahedron" };
            mesh.vertices = vertices;
            mesh.normals = normals;
            mesh.triangles = indices;
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
