using System.Collections;
using PokeIsekai.Domain.Models;
using PokeIsekai.Presentation.Theme;
using UnityEngine;
using UnityEngine.Pool;

namespace PokeIsekai.Presentation.Combat3D
{
    public sealed class ElementalVfxController : MonoBehaviour
    {
        private ObjectPool<ParticleSystem> _burstPool;
        private Material _particleMat;
        private ParticleSystem _lastActiveSystem;

        public ParticleSystem LastActiveSystem => _lastActiveSystem;

        private void Awake()
        {
            _particleMat = Resources.Load<Material>("Materials/ParticleTranslucentTemplate");
            _burstPool = new ObjectPool<ParticleSystem>(
                createFunc: CreatePooledParticleSystem,
                actionOnGet: ps => ps.gameObject.SetActive(true),
                actionOnRelease: ps =>
                {
                    ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                    ps.gameObject.SetActive(false);
                },
                actionOnDestroy: ps => { if (ps != null) Destroy(ps.gameObject); },
                collectionCheck: false,
                defaultCapacity: 8,
                maxSize: 16);
        }

        private ParticleSystem CreatePooledParticleSystem()
        {
            var go = new GameObject("PooledElementalBurst");
            go.transform.SetParent(transform, false);
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.playOnAwake = false;
            main.loop = false;
            main.duration = 0.7f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.35f, 0.65f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(2.2f, 5.5f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.22f, 0.52f);
            main.maxParticles = 80;

            var emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 36) });

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.45f;

            var sol = ps.sizeOverLifetime;
            sol.enabled = true;
            sol.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));

            var psr = go.GetComponent<ParticleSystemRenderer>();
            psr.material = _particleMat != null ? _particleMat : new Material(Shader.Find("Sprites/Default"));

            go.SetActive(false);
            return ps;
        }

        public ParticleSystem TriggerImmediateBurst(Vector3 worldPos, ElementType type)
        {
            var ps = _burstPool.Get();
            ps.transform.position = worldPos;
            ConfigureElementProfile(ps, type);
            ps.Play();
            _lastActiveSystem = ps;
            StartCoroutine(ReleaseAfterRoutine(ps, 0.85f));
            return ps;
        }

        public IEnumerator PlayAttackProjectileAndImpactRoutine(Vector3 fromWorld, Vector3 toWorld, ElementType type)
        {
            var proj = _burstPool.Get();
            proj.transform.position = fromWorld;
            ConfigureElementProfile(proj, type);
            proj.Play();
            _lastActiveSystem = proj;

            yield return Ease.Tween(0.28f, u =>
            {
                if (proj != null)
                {
                    proj.transform.position = Vector3.Lerp(fromWorld, toWorld, u) + Vector3.up * Mathf.Sin(u * Mathf.PI) * 0.45f;
                }
            }, Ease.OutCubic, false);

            var impact = TriggerImmediateBurst(toWorld, type);
            _lastActiveSystem = impact;

            yield return new WaitForSeconds(0.25f);
            if (proj != null && proj.gameObject.activeSelf)
            {
                _burstPool.Release(proj);
            }
        }

        private static void ConfigureElementProfile(ParticleSystem ps, ElementType type)
        {
            var main = ps.main;
            Color elemCol = Palette.GetElementColor(type);
            main.startColor = new ParticleSystem.MinMaxGradient(elemCol, Color.Lerp(elemCol, Palette.BoneText, 0.35f));

            switch (type)
            {
                case ElementType.Fire:
                case ElementType.Dragon:
                    main.gravityModifier = -0.45f;
                    main.startSpeed = new ParticleSystem.MinMaxCurve(2.8f, 5.8f);
                    main.startSize = new ParticleSystem.MinMaxCurve(0.28f, 0.58f);
                    break;
                case ElementType.Water:
                case ElementType.Ice:
                    main.gravityModifier = 0.40f;
                    main.startSpeed = new ParticleSystem.MinMaxCurve(3.2f, 6.2f);
                    main.startSize = new ParticleSystem.MinMaxCurve(0.18f, 0.42f);
                    break;
                case ElementType.Electric:
                    main.gravityModifier = 0.0f;
                    main.startSpeed = new ParticleSystem.MinMaxCurve(5.5f, 8.5f);
                    main.startSize = new ParticleSystem.MinMaxCurve(0.14f, 0.30f);
                    break;
                case ElementType.Ghost:
                case ElementType.Dark:
                case ElementType.Poison:
                    main.gravityModifier = -0.15f;
                    main.startSpeed = new ParticleSystem.MinMaxCurve(1.4f, 3.6f);
                    main.startSize = new ParticleSystem.MinMaxCurve(0.42f, 0.78f);
                    break;
                default:
                    main.gravityModifier = 0.10f;
                    main.startSpeed = new ParticleSystem.MinMaxCurve(2.2f, 5.2f);
                    main.startSize = new ParticleSystem.MinMaxCurve(0.22f, 0.50f);
                    break;
            }
        }

        private IEnumerator ReleaseAfterRoutine(ParticleSystem ps, float delay)
        {
            yield return new WaitForSeconds(delay);
            if (ps != null && ps.gameObject.activeSelf)
            {
                _burstPool.Release(ps);
            }
        }
    }
}
