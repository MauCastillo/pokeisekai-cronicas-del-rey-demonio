using System;
using PokeIsekai.Domain.Models;
using PokeIsekai.Presentation.Theme;
using UnityEngine;

namespace PokeIsekai.Presentation.Overworld3D
{
    public sealed class EpitaphSignpost3DView : MonoBehaviour
    {
        public RealmId Realm { get; private set; }
        public int IndexInRealm { get; private set; }
        private Action<RealmId, int> _onInspect;

        public void Initialize(RealmId realm, int indexInRealm, Action<RealmId, int> onInspect)
        {
            Realm = realm;
            IndexInRealm = indexInRealm;
            _onInspect = onInspect;
            BuildGeometry();
        }

        private void BuildGeometry()
        {
            var post = GameObject.CreatePrimitive(PrimitiveType.Cube);
            post.name = "SignPost";
            post.transform.SetParent(transform, false);
            post.transform.localPosition = new Vector3(0f, 0.5f, 0f);
            post.transform.localScale = new Vector3(0.18f, 1.0f, 0.18f);
            post.GetComponent<Renderer>().material = Palette.CreateUrpLitMaterial(Palette.Hex("#4A3828"), 0.15f);

            var board = GameObject.CreatePrimitive(PrimitiveType.Cube);
            board.name = "EpitaphBoard";
            board.transform.SetParent(transform, false);
            board.transform.localPosition = new Vector3(0f, 1.05f, 0f);
            board.transform.localRotation = Quaternion.Euler(0f, -15f, 3f);
            board.transform.localScale = new Vector3(0.95f, 0.58f, 0.12f);
            board.GetComponent<Renderer>().material = Palette.CreateUrpLitMaterial(
                Palette.Hex("#362B24"), 0.2f, 0.05f, Palette.TarnishedGold * 0.28f);

            var trim = GameObject.CreatePrimitive(PrimitiveType.Cube);
            trim.name = "EpitaphPlaque";
            trim.transform.SetParent(board.transform, false);
            trim.transform.localPosition = new Vector3(0f, 0f, -0.52f);
            trim.transform.localScale = new Vector3(0.8f, 0.7f, 0.1f);
            trim.GetComponent<Renderer>().material = Palette.CreateUrpLitMaterial(Palette.TarnishedGold, 0.45f, 0.5f, Palette.TarnishedGold * 0.35f);

            var col = gameObject.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, 0.8f, 0f);
            col.size = new Vector3(1.5f, 1.7f, 1.5f);
        }

        public void TriggerInspect()
        {
            _onInspect?.Invoke(Realm, IndexInRealm);
        }
    }
}
