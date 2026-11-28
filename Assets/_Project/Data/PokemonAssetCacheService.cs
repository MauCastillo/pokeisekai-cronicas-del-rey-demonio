using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using PokeIsekai.Domain.Models;
using UnityEngine;
using UnityEngine.Networking;

namespace PokeIsekai.Data
{
    public sealed class PokemonAssetCacheService
    {
        private readonly Dictionary<string, Sprite> _spriteCache = new Dictionary<string, Sprite>();
        private readonly string _diskCacheRoot;

        public PokemonAssetCacheService()
        {
            _diskCacheRoot = Path.Combine(Application.persistentDataPath, "AssetCache");
        }

        public Sprite LoadPokemon2DSprite(int pokemonId, bool isShiny)
        {
            string resPath = isShiny
                ? $"Sprites/Pokemon2D/shiny/{pokemonId}"
                : $"Sprites/Pokemon2D/regular/{pokemonId}";

            if (_spriteCache.TryGetValue(resPath, out var cached) && cached != null)
                return cached;

            var sprite = Resources.Load<Sprite>(resPath);
            if (sprite == null)
            {
                var tex = Resources.Load<Texture2D>(resPath);
                if (tex != null)
                {
                    sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
                }
            }

            if (sprite != null)
            {
                _spriteCache[resPath] = sprite;
            }
            return sprite;
        }

        public Sprite LoadIconSprite(string iconKey)
        {
            string resPath = $"Sprites/Icons/{iconKey}";
            if (_spriteCache.TryGetValue(resPath, out var cached) && cached != null)
                return cached;

            var sprite = Resources.Load<Sprite>(resPath);
            if (sprite == null)
            {
                var tex = Resources.Load<Texture2D>(resPath);
                if (tex != null)
                {
                    sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
                }
            }
            if (sprite != null) _spriteCache[resPath] = sprite;
            return sprite;
        }

        public Sprite LoadComicSprite(string key)
        {
            string resPath = $"Sprites/Comic/{key}";
            if (_spriteCache.TryGetValue(resPath, out var cached) && cached != null)
                return cached;

            var sprite = Resources.Load<Sprite>(resPath);
            if (sprite == null)
            {
                var tex = Resources.Load<Texture2D>(resPath);
                if (tex != null)
                {
                    sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
                }
            }
            if (sprite != null) _spriteCache[resPath] = sprite;
            return sprite;
        }

        public static string GetBonusIconKey(BonusTier tier)
        {
            return tier switch
            {
                BonusTier.Plus1 => "bonus_1_bronze_rune",
                BonusTier.Plus2 => "bonus_2_silver_seal",
                BonusTier.Plus5 => "bonus_5_crimson_gold_relic",
                _ => "bonus_1_bronze_rune"
            };
        }

        public static string GetTypeIconKey(ElementType type)
        {
            if (type == ElementType.None) return "type_normal";
            return $"type_{type.ToString().ToLowerInvariant()}";
        }

        public async Task<(byte[] bytes, Uri sourceUri)> LoadModelGlbBytesAsync(int pokemonId, bool isShiny, CancellationToken ct = default)
        {
            string variant = isShiny ? "shiny" : "regular";
            string relPath = $"Models3D/{variant}/{pokemonId}.glb";
            string streamingPath = Path.Combine(Application.streamingAssetsPath, relPath);

            // 1. Direct filesystem read on Desktop / Editor
            if (!streamingPath.Contains("://") && File.Exists(streamingPath))
            {
                byte[] fileBytes = await File.ReadAllBytesAsync(streamingPath, ct);
                return (fileBytes, new Uri(streamingPath));
            }

            // 2. Persistent cache check
            string localCached = Path.Combine(_diskCacheRoot, relPath);
            if (File.Exists(localCached))
            {
                byte[] cachedBytes = await File.ReadAllBytesAsync(localCached, ct);
                return (cachedBytes, new Uri(localCached));
            }

            // 3. UnityWebRequest for Android APK (jar:file://) or WebGL (http://)
            string requestUri = streamingPath.Contains("://")
                ? streamingPath.Replace("\\", "/")
                : "file://" + streamingPath.Replace("\\", "/");

            byte[] bytes = await DownloadBytesAsync(requestUri, ct);
            if (bytes != null && bytes.Length > 0)
            {
                TryPersistCache(localCached, bytes);
                return (bytes, new Uri(requestUri));
            }

            // 4. Optional fallback to regular if shiny streaming asset failed
            if (isShiny)
            {
                return await LoadModelGlbBytesAsync(pokemonId, false, ct);
            }

            throw new FileNotFoundException($"Unable to load 3D model bytes for Pokemon {pokemonId} ({variant}).");
        }

        private static async Task<byte[]> DownloadBytesAsync(string url, CancellationToken ct)
        {
            using var req = UnityWebRequest.Get(url);
            var op = req.SendWebRequest();
            while (!op.isDone)
            {
                if (ct.IsCancellationRequested)
                {
                    req.Abort();
                    ct.ThrowIfCancellationRequested();
                }
                await Task.Yield();
            }

            if (req.result == UnityWebRequest.Result.Success)
            {
                return req.downloadHandler.data;
            }
            return null;
        }

        private static void TryPersistCache(string path, byte[] data)
        {
            try
            {
                string dir = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
                File.WriteAllBytes(path, data);
            }
            catch (Exception)
            {
                // Ignore non-fatal cache write errors on restricted filesystems (e.g., WebGL)
            }
        }
    }
}
