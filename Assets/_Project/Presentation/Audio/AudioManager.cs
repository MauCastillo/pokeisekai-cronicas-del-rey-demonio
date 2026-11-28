using System;
using System.Collections;
using System.Collections.Generic;
using PokeIsekai.Domain.Models;
using UnityEngine;
using UnityEngine.Audio;

namespace PokeIsekai.Presentation.Audio
{
    public sealed class AudioManager : MonoBehaviour
    {
        private AudioSource _bgmSource;
        private AudioSource _sfxSource;
        private AudioSource _ambientSource;
        private AudioMixer _mixer;

        private readonly Dictionary<string, AudioClip> _clipCache = new Dictionary<string, AudioClip>();
        private float _musicVolume = 0.75f;
        private float _sfxVolume = 0.85f;
        private string _currentBgmKey;

        public float MusicVolume => _musicVolume;
        public float SfxVolume => _sfxVolume;

        public void Initialize(AudioMixer mixer, float initialMusicVol, float initialSfxVol)
        {
            _mixer = mixer;
            EnsureSources();
            SetMusicVolume(initialMusicVol);
            SetSfxVolume(initialSfxVol);
        }

        private void Awake()
        {
            EnsureSources();
        }

        private void EnsureSources()
        {
            if (_bgmSource == null)
            {
                _bgmSource = CreateSource("BGM_Source", true, 0f);
            }
            if (_sfxSource == null)
            {
                _sfxSource = CreateSource("SFX_Source", false, 0f);
            }
            if (_ambientSource == null)
            {
                _ambientSource = CreateSource("Ambient_Source", true, 0f);
            }

            if (_mixer != null)
            {
                var musicGroups = _mixer.FindMatchingGroups("Music");
                var sfxGroups = _mixer.FindMatchingGroups("SFX");
                var ambientGroups = _mixer.FindMatchingGroups("Ambient");
                if (musicGroups.Length > 0) _bgmSource.outputAudioMixerGroup = musicGroups[0];
                if (sfxGroups.Length > 0) _sfxSource.outputAudioMixerGroup = sfxGroups[0];
                if (ambientGroups.Length > 0) _ambientSource.outputAudioMixerGroup = ambientGroups[0];
            }
        }

        private AudioSource CreateSource(string childName, bool loop, float spatialBlend)
        {
            var go = new GameObject(childName);
            go.transform.SetParent(transform, false);
            var src = go.AddComponent<AudioSource>();
            src.loop = loop;
            src.playOnAwake = false;
            src.spatialBlend = spatialBlend;
            return src;
        }

        public void SetMusicVolume(float linear01)
        {
            _musicVolume = Mathf.Clamp01(linear01);
            if (_bgmSource != null) _bgmSource.volume = _musicVolume * 0.55f;
            if (_ambientSource != null) _ambientSource.volume = _musicVolume * 0.25f;
            if (_mixer != null)
            {
                float db = _musicVolume <= 0.001f ? -80f : Mathf.Log10(_musicVolume) * 20f;
                _mixer.SetFloat("MusicVol", db);
            }
        }

        public void SetSfxVolume(float linear01)
        {
            _sfxVolume = Mathf.Clamp01(linear01);
            if (_sfxSource != null) _sfxSource.volume = _sfxVolume;
            if (_mixer != null)
            {
                float db = _sfxVolume <= 0.001f ? -80f : Mathf.Log10(_sfxVolume) * 20f;
                _mixer.SetFloat("SFXVol", db);
            }
        }

        public void PlayBgm(string bgmKey)
        {
            if (string.IsNullOrEmpty(bgmKey) || _currentBgmKey == bgmKey) return;
            EnsureSources();
            var clip = LoadClip($"Audio/BGM/{bgmKey}");
            if (clip == null) return;
            _currentBgmKey = bgmKey;
            _bgmSource.clip = clip;
            _bgmSource.volume = _musicVolume * 0.55f;
            _bgmSource.Play();
        }

        public void PlayRealmBgm(RealmId realm)
        {
            string key = realm switch
            {
                RealmId.HiddenDepths => "bgm_realm1_depths",
                RealmId.WitheredForest => "bgm_realm2_forest",
                RealmId.SilentFrost => "bgm_realm3_frost",
                RealmId.ObsidianCitadel => "bgm_realm4_obsidian",
                _ => "bgm_realm1_depths"
            };
            PlayBgm(key);
        }

        public void PlaySfx(string sfxKey, float pitchJitter = 0.04f)
        {
            if (string.IsNullOrEmpty(sfxKey)) return;
            EnsureSources();
            var clip = LoadClip($"Audio/SFX/{sfxKey}");
            if (clip == null) return;
            _sfxSource.pitch = 1f + UnityEngine.Random.Range(-pitchJitter, pitchJitter);
            _sfxSource.PlayOneShot(clip, _sfxVolume);
        }

        public void PlayElementalAttackSfx(ElementType type)
        {
            string key = $"sfx_elem_{(type == ElementType.None ? "normal" : type.ToString().ToLowerInvariant())}";
            PlaySfx(key, 0.08f);
        }

        private AudioClip LoadClip(string resourcePath)
        {
            if (_clipCache.TryGetValue(resourcePath, out var clip) && clip != null) return clip;
            clip = Resources.Load<AudioClip>(resourcePath);
            if (clip != null) _clipCache[resourcePath] = clip;
            return clip;
        }
    }
}
