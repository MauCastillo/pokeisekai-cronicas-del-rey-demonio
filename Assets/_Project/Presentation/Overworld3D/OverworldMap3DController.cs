using System;
using System.Collections;
using System.Collections.Generic;
using PokeIsekai.Domain.Models;
using PokeIsekai.Presentation.Theme;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PokeIsekai.Presentation.Overworld3D
{
    public sealed class OverworldMap3DController : MonoBehaviour
    {
        private readonly Dictionary<string, OverworldNode3DView> _nodeViews = new Dictionary<string, OverworldNode3DView>();
        private readonly List<EpitaphSignpost3DView> _signViews = new List<EpitaphSignpost3DView>();

        private Transform _worldRoot;
        private Transform _heroRig;
        private Transform _heroBody;
        private Transform _cameraFollowTarget;
        private CinemachineCamera _overworldCam;
        private Light _mainKeyLight;

        private Action<OverworldNodeState> _onNodeTapped;
        private Action<RealmId, int> _onSignTapped;
        private bool _orbitMode = true;
        private Vector3 _heroTargetPos;
        private bool _isBuilt;

        public bool IsBuilt => _isBuilt;
        public int NodeCount => _nodeViews.Count;
        public int SignpostCount => _signViews.Count;

        public void SetupReferences(CinemachineCamera overworldCam, Light mainKeyLight)
        {
            _overworldCam = overworldCam;
            _mainKeyLight = mainKeyLight;
        }

        public void BuildWorld(
            RunState run,
            Action<OverworldNodeState> onNodeTapped,
            Action<RealmId, int> onSignTapped)
        {
            _onNodeTapped = onNodeTapped;
            _onSignTapped = onSignTapped;

            if (_worldRoot != null) Destroy(_worldRoot.gameObject);
            _nodeViews.Clear();
            _signViews.Clear();

            _worldRoot = new GameObject("OverworldDiorama").transform;
            _worldRoot.SetParent(transform, false);

            // Build 4 Mario-World-style 3D Biome Islands arranged in a scenic arc
            Vector3[] islandOffsets =
            {
                new Vector3(0f, 0f, 0f),
                new Vector3(18f, 0.5f, 4f),
                new Vector3(36f, 1.2f, -2f),
                new Vector3(54f, 2.0f, 5f)
            };

            for (int r = 0; r < 4; r++)
            {
                RealmId realm = (RealmId)r;
                BuildBiomeIsland(realm, islandOffsets[r]);
                if (r < 3)
                {
                    BuildBridge(islandOffsets[r], islandOffsets[r + 1]);
                }
            }

            // Spawn Nodes from RunState (or preview nodes on Title Screen)
            if (run != null && run.Nodes != null && run.Nodes.Count > 0)
            {
                foreach (var n in run.Nodes)
                {
                    int r = (int)n.Realm;
                    Vector3 baseIsland = islandOffsets[Mathf.Clamp(r, 0, 3)];
                    Vector3 pos = baseIsland + GetNodeLocalOffset(n.IndexInRealm);

                    var nodeGo = new GameObject($"Node_{n.NodeId}");
                    nodeGo.transform.SetParent(_worldRoot, false);
                    nodeGo.transform.position = pos;

                    var view = nodeGo.AddComponent<OverworldNode3DView>();
                    view.Initialize(n, node => _onNodeTapped?.Invoke(node));
                    _nodeViews[n.NodeId] = view;
                }
            }
            else
            {
                // Preview nodes for live Title Screen backdrop
                for (int r = 0; r < 4; r++)
                {
                    for (int i = 0; i < 4; i++)
                    {
                        var dummy = new OverworldNodeState
                        {
                            NodeId = $"PRE_{r}_{i}",
                            Realm = (RealmId)r,
                            IndexInRealm = i,
                            IsBossCastle = i == 3,
                            IsDemonKingThrone = (r == 3 && i == 3),
                            AssignedEncounter = new PokemonInstance
                            {
                                PrimaryType = r == 0 ? ElementType.Water : r == 1 ? ElementType.Grass : r == 2 ? ElementType.Ice : ElementType.Fire
                            }
                        };
                        var nodeGo = new GameObject($"Node_{dummy.NodeId}");
                        nodeGo.transform.SetParent(_worldRoot, false);
                        nodeGo.transform.position = islandOffsets[r] + GetNodeLocalOffset(i);
                        var view = nodeGo.AddComponent<OverworldNode3DView>();
                        view.Initialize(dummy, null);
                        _nodeViews[dummy.NodeId] = view;
                    }
                }
            }

            // 3 Epitaph Signposts per Realm (12 total)
            for (int r = 0; r < 4; r++)
            {
                for (int s = 0; s < 3; s++)
                {
                    var signGo = new GameObject($"Epitaph_R{r}_S{s}");
                    signGo.transform.SetParent(_worldRoot, false);
                    signGo.transform.position = islandOffsets[r] + new Vector3(-4.2f + s * 4.2f, 0.35f, -3.5f);
                    var sv = signGo.AddComponent<EpitaphSignpost3DView>();
                    sv.Initialize((RealmId)r, s, (rm, idx) => _onSignTapped?.Invoke(rm, idx));
                    _signViews.Add(sv);
                }
            }

            BuildTravelerHero(islandOffsets[0] + GetNodeLocalOffset(0));
            _isBuilt = true;
        }

        private Vector3 GetNodeLocalOffset(int indexInRealm)
        {
            return indexInRealm switch
            {
                0 => new Vector3(-4.5f, 0.35f, 0.5f),
                1 => new Vector3(-1.4f, 0.35f, 2.2f),
                2 => new Vector3(1.8f, 0.35f, -1.2f),
                _ => new Vector3(4.8f, 0.45f, 0.8f)
            };
        }

        private void BuildBiomeIsland(RealmId realm, Vector3 center)
        {
            var cols = Palette.GetRealmColors(realm);
            var island = new GameObject($"Island_{realm}").transform;
            island.SetParent(_worldRoot, false);
            island.position = center;

            // Main sculpted plateau
            var baseSlab = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            baseSlab.name = "IslandTerrain";
            baseSlab.transform.SetParent(island, false);
            baseSlab.transform.localScale = new Vector3(13.5f, 0.5f, 9.5f);
            baseSlab.GetComponent<Renderer>().material = Palette.CreateUrpLitMaterial(cols.ground, 0.18f);

            var underRock = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            underRock.name = "IslandUnder";
            underRock.transform.SetParent(island, false);
            underRock.transform.localPosition = new Vector3(0f, -1.1f, 0f);
            underRock.transform.localScale = new Vector3(11.0f, 1.0f, 7.5f);
            underRock.GetComponent<Renderer>().material = Palette.CreateUrpLitMaterial(cols.prop, 0.12f);

            // Surrounding water/lava sea bed plane segment
            var sea = GameObject.CreatePrimitive(PrimitiveType.Cube);
            sea.name = "BiomeLiquid";
            sea.transform.SetParent(island, false);
            sea.transform.localPosition = new Vector3(0f, -1.2f, 0f);
            sea.transform.localScale = new Vector3(22f, 0.2f, 18f);
            sea.GetComponent<Renderer>().material = Palette.CreateUrpLitMaterial(
                cols.waterOrAccent, 0.6f, 0.15f,
                realm == RealmId.ObsidianCitadel ? cols.waterOrAccent * 0.7f : cols.waterOrAccent * 0.15f);

            // Biome Decorative Props (Low-Poly Stylized)
            for (int p = 0; p < 7; p++)
            {
                float angle = p * 51.4f * Mathf.Deg2Rad;
                Vector3 propPos = new Vector3(Mathf.Cos(angle) * 5.2f, 0.5f, Mathf.Sin(angle) * 3.8f);
                if (realm == RealmId.HiddenDepths)
                {
                    // Coral arches & waterfalls
                    var coral = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                    coral.transform.SetParent(island, false);
                    coral.transform.localPosition = propPos + new Vector3(0f, 0.5f, 0f);
                    coral.transform.localScale = new Vector3(0.45f, 0.9f, 0.45f);
                    coral.transform.localRotation = Quaternion.Euler(p * 12f, p * 40f, 15f);
                    coral.GetComponent<Renderer>().material = Palette.CreateUrpLitMaterial(cols.waterOrAccent, 0.4f, 0.1f, cols.waterOrAccent * 0.25f);
                }
                else if (realm == RealmId.WitheredForest)
                {
                    // Twisted dead trees
                    var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    trunk.transform.SetParent(island, false);
                    trunk.transform.localPosition = propPos + new Vector3(0f, 0.8f, 0f);
                    trunk.transform.localScale = new Vector3(0.28f, 1.0f, 0.28f);
                    trunk.GetComponent<Renderer>().material = Palette.CreateUrpLitMaterial(cols.prop, 0.12f);

                    var canopy = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    canopy.transform.SetParent(trunk.transform, false);
                    canopy.transform.localPosition = new Vector3(0f, 1.0f, 0f);
                    canopy.transform.localScale = new Vector3(4.2f, 1.1f, 4.2f);
                    canopy.GetComponent<Renderer>().material = Palette.CreateUrpLitMaterial(cols.waterOrAccent, 0.15f);
                }
                else if (realm == RealmId.SilentFrost)
                {
                    // Crystalline ice spires
                    var spire = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    spire.transform.SetParent(island, false);
                    spire.transform.localPosition = propPos + new Vector3(0f, 0.9f, 0f);
                    spire.transform.localRotation = Quaternion.Euler(10f, p * 35f, 8f);
                    spire.transform.localScale = new Vector3(0.55f, 1.8f, 0.55f);
                    spire.GetComponent<Renderer>().material = Palette.CreateUrpLitMaterial(cols.waterOrAccent, 0.75f, 0.1f, cols.waterOrAccent * 0.22f);
                }
                else
                {
                    // Obsidian basalt pillars & magma fissures
                    var obelisk = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    obelisk.transform.SetParent(island, false);
                    obelisk.transform.localPosition = propPos + new Vector3(0f, 1.1f, 0f);
                    obelisk.transform.localScale = new Vector3(0.5f, 2.2f, 0.5f);
                    obelisk.GetComponent<Renderer>().material = Palette.CreateUrpLitMaterial(Palette.InkBlack, 0.35f, 0.4f, Palette.CrimsonAccent * 0.35f);
                }
            }
        }

        private void BuildBridge(Vector3 from, Vector3 to)
        {
            Vector3 mid = (from + to) * 0.5f + new Vector3(0f, 0.25f, 0f);
            var bridge = GameObject.CreatePrimitive(PrimitiveType.Cube);
            bridge.name = "RealmBridge";
            bridge.transform.SetParent(_worldRoot, false);
            bridge.transform.position = mid;
            bridge.transform.LookAt(to + new Vector3(0f, 0.25f, 0f));
            bridge.transform.localScale = new Vector3(1.6f, 0.25f, Vector3.Distance(from, to) * 0.55f);
            bridge.GetComponent<Renderer>().material = Palette.CreateUrpLitMaterial(Palette.TarnishedGold * 0.55f, 0.2f);
        }

        private void BuildTravelerHero(Vector3 startPos)
        {
            _heroRig = new GameObject("TravelerHero").transform;
            _heroRig.SetParent(_worldRoot, false);
            _heroRig.position = startPos + new Vector3(0f, 0.35f, 0f);
            _heroTargetPos = _heroRig.position;

            _heroBody = new GameObject("HeroModel").transform;
            _heroBody.SetParent(_heroRig, false);

            var cloak = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            cloak.transform.SetParent(_heroBody, false);
            cloak.transform.localPosition = new Vector3(0f, 0.5f, 0f);
            cloak.transform.localScale = new Vector3(0.55f, 0.55f, 0.55f);
            cloak.GetComponent<Renderer>().material = Palette.CreateUrpLitMaterial(Palette.CrimsonAccent, 0.25f);

            var hood = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            hood.transform.SetParent(_heroBody, false);
            hood.transform.localPosition = new Vector3(0f, 1.05f, 0f);
            hood.transform.localScale = new Vector3(0.45f, 0.45f, 0.45f);
            hood.GetComponent<Renderer>().material = Palette.CreateUrpLitMaterial(Palette.ObsidianBg, 0.2f);

            var visor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            visor.transform.SetParent(hood.transform, false);
            visor.transform.localPosition = new Vector3(0f, 0.05f, 0.42f);
            visor.transform.localScale = new Vector3(0.55f, 0.22f, 0.2f);
            visor.GetComponent<Renderer>().material = Palette.CreateUrpLitMaterial(Palette.TarnishedGold, 0.6f, 0.3f, Palette.TarnishedGold * 0.7f);

            _cameraFollowTarget = new GameObject("CamFollowTarget").transform;
            _cameraFollowTarget.SetParent(_worldRoot, false);
            _cameraFollowTarget.position = _heroRig.position;

            if (_overworldCam != null)
            {
                _overworldCam.Target.TrackingTarget = _cameraFollowTarget;
            }
        }

        public void SetTitleOrbitMode(bool orbit)
        {
            _orbitMode = orbit;
        }

        public void MoveHeroToNode(OverworldNodeState node)
        {
            if (node == null || !_nodeViews.TryGetValue(node.NodeId, out var view)) return;
            _heroTargetPos = view.transform.position + new Vector3(0f, 0.35f, 0f);
            ApplyRealmAtmosphere(node.Realm);
        }

        public void RefreshAllNodes(RunState run)
        {
            if (run == null || run.Nodes == null) return;
            foreach (var n in run.Nodes)
            {
                if (_nodeViews.TryGetValue(n.NodeId, out var view))
                {
                    view.RefreshVisual();
                }
            }
        }

        public void ApplyRealmAtmosphere(RealmId realm)
        {
            var cols = Palette.GetRealmColors(realm);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = cols.fog;
            RenderSettings.fogDensity = 0.016f;
            if (_mainKeyLight != null)
            {
                _mainKeyLight.color = cols.keyLight;
            }
        }

        private void Update()
        {
            if (!_isBuilt) return;

            if (_heroBody != null)
            {
                float bob = Mathf.Sin(Time.time * 3.1f) * 0.06f;
                _heroBody.localPosition = new Vector3(0f, bob, 0f);
            }

            if (_heroRig != null)
            {
                _heroRig.position = Vector3.Lerp(_heroRig.position, _heroTargetPos, Time.deltaTime * 6f);
            }

            if (_cameraFollowTarget != null && _heroRig != null)
            {
                if (_orbitMode)
                {
                    _cameraFollowTarget.position = new Vector3(20f, 1.5f, 2f);
                    _cameraFollowTarget.Rotate(Vector3.up, 5f * Time.deltaTime, Space.World);
                }
                else
                {
                    _cameraFollowTarget.position = Vector3.Lerp(_cameraFollowTarget.position, _heroRig.position, Time.deltaTime * 4f);
                }
            }

            if (!_orbitMode && gameObject.activeInHierarchy)
            {
                HandlePointerTap();
            }
        }

        private void HandlePointerTap()
        {
            if (UnityEngine.EventSystems.EventSystem.current != null &&
                UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            Vector2? tapPos = null;
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                tapPos = Mouse.current.position.ReadValue();
            }
            else if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
            {
                tapPos = Touchscreen.current.primaryTouch.position.ReadValue();
            }

            if (!tapPos.HasValue || Camera.main == null) return;

            Ray ray = Camera.main.ScreenPointToRay(tapPos.Value);
            if (Physics.Raycast(ray, out RaycastHit hit, 180f))
            {
                var nodeView = hit.collider.GetComponentInParent<OverworldNode3DView>();
                if (nodeView != null)
                {
                    nodeView.TriggerSelect();
                    return;
                }
                var signView = hit.collider.GetComponentInParent<EpitaphSignpost3DView>();
                if (signView != null)
                {
                    signView.TriggerInspect();
                }
            }
        }
    }
}
