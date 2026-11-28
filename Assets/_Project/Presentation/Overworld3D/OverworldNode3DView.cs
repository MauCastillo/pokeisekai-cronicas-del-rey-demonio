using System;
using PokeIsekai.Domain.Models;
using PokeIsekai.Presentation.Theme;
using UnityEngine;

namespace PokeIsekai.Presentation.Overworld3D
{
    public sealed class OverworldNode3DView : MonoBehaviour
    {
        public OverworldNodeState NodeState { get; private set; }

        private Renderer _flagRenderer;
        private Transform _flagCloth;
        private Renderer _ringRenderer;
        private Action<OverworldNodeState> _onSelected;

        public void Initialize(OverworldNodeState state, Action<OverworldNodeState> onSelected)
        {
            NodeState = state;
            _onSelected = onSelected;
            BuildGeometry();
        }

        private void BuildGeometry()
        {
            var realmCols = Palette.GetRealmColors(NodeState.Realm);
            Color elemColor = NodeState.AssignedEncounter != null
                ? Palette.GetElementColor(NodeState.AssignedEncounter.PrimaryType)
                : Palette.CrimsonAccent;

            // Pedestal
            var ped = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            ped.name = "Pedestal";
            ped.transform.SetParent(transform, false);
            ped.transform.localScale = new Vector3(1.5f, 0.25f, 1.5f);
            ped.GetComponent<Renderer>().material = Palette.CreateUrpLitMaterial(realmCols.prop, 0.2f);

            // Glow ring
            var ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            ring.name = "StatusRing";
            ring.transform.SetParent(transform, false);
            ring.transform.localPosition = new Vector3(0f, 0.14f, 0f);
            ring.transform.localScale = new Vector3(1.65f, 0.05f, 1.65f);
            _ringRenderer = ring.GetComponent<Renderer>();
            _ringRenderer.material = Palette.CreateUrpLitMaterial(elemColor, 0.4f, 0.1f, elemColor * 0.45f);

            // 3D Flagpole + Elemental Flag
            var pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pole.name = "FlagPole";
            pole.transform.SetParent(transform, false);
            pole.transform.localPosition = new Vector3(0.55f, 1.15f, 0.2f);
            pole.transform.localScale = new Vector3(0.08f, 1.0f, 0.08f);
            pole.GetComponent<Renderer>().material = Palette.CreateUrpLitMaterial(Palette.TarnishedGold, 0.5f, 0.6f);

            var flag = GameObject.CreatePrimitive(PrimitiveType.Cube);
            flag.name = "ElementFlag";
            flag.transform.SetParent(pole.transform, false);
            flag.transform.localPosition = new Vector3(5.2f, 0.72f, 0f);
            flag.transform.localScale = new Vector3(10.0f, 0.55f, 0.8f);
            _flagCloth = flag.transform;
            _flagRenderer = flag.GetComponent<Renderer>();
            _flagRenderer.material = Palette.CreateUrpLitMaterial(elemColor, 0.2f, 0.05f, elemColor * 0.20f);

            if (NodeState.IsBossCastle)
            {
                var keep = GameObject.CreatePrimitive(PrimitiveType.Cube);
                keep.name = "BossCastleKeep";
                keep.transform.SetParent(transform, false);
                keep.transform.localPosition = new Vector3(-0.6f, 0.85f, -0.5f);
                keep.transform.localScale = NodeState.IsDemonKingThrone
                    ? new Vector3(1.5f, 2.2f, 1.5f)
                    : new Vector3(1.1f, 1.4f, 1.1f);
                Color kCol = NodeState.IsDemonKingThrone ? Palette.CrimsonAccent : realmCols.prop;
                keep.GetComponent<Renderer>().material = Palette.CreateUrpLitMaterial(kCol, 0.25f, 0.2f,
                    NodeState.IsDemonKingThrone ? Palette.CrimsonAccent * 0.5f : (Color?)null);

                var spire = GameObject.CreatePrimitive(PrimitiveType.Cube);
                spire.name = "BossSpire";
                spire.transform.SetParent(keep.transform, false);
                spire.transform.localPosition = new Vector3(0f, 0.75f, 0f);
                spire.transform.localRotation = Quaternion.Euler(0f, 45f, 0f);
                spire.transform.localScale = new Vector3(0.6f, 0.65f, 0.6f);
                spire.GetComponent<Renderer>().material = Palette.CreateUrpLitMaterial(Palette.TarnishedGold, 0.4f, 0.5f);
            }

            // Collider for tap/click
            var col = gameObject.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, 1f, 0f);
            col.size = new Vector3(2.2f, 2.2f, 2.2f);
            RefreshVisual();
        }

        public void RefreshVisual()
        {
            if (_ringRenderer == null) return;
            Color elemColor = NodeState.AssignedEncounter != null
                ? Palette.GetElementColor(NodeState.AssignedEncounter.PrimaryType)
                : Palette.CrimsonAccent;

            if (NodeState.IsCleared)
            {
                _ringRenderer.material.SetColor("_BaseColor", Palette.HealEmerald);
                _ringRenderer.material.SetColor("_EmissionColor", Palette.HealEmerald * 0.4f);
            }
            else
            {
                _ringRenderer.material.SetColor("_BaseColor", elemColor);
                _ringRenderer.material.SetColor("_EmissionColor", elemColor * 0.5f);
            }
        }

        private void Update()
        {
            if (_flagCloth != null)
            {
                float wave = Mathf.Sin(Time.time * 3.2f + NodeState.IndexInRealm) * 10f;
                _flagCloth.localRotation = Quaternion.Euler(0f, wave, 0f);
            }
        }

        public void TriggerSelect()
        {
            _onSelected?.Invoke(NodeState);
        }
    }
}
