using System;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using PokeIsekai.Domain.Models;
using UnityEngine;

namespace PokeIsekai.Data
{
    public sealed class SaveRepository
    {
        private static readonly JsonSerializerSettings JsonSettings = new JsonSerializerSettings
        {
            Converters = { new StringEnumConverter() },
            Formatting = Formatting.Indented,
            MissingMemberHandling = MissingMemberHandling.Ignore
        };

        private readonly string _basePath;

        public SaveRepository(string customBasePath = null)
        {
            _basePath = string.IsNullOrEmpty(customBasePath)
                ? Path.Combine(Application.persistentDataPath, "PokeIsekaiSaves")
                : customBasePath;
        }

        private string RunFilePath => Path.Combine(_basePath, "active_run.json");
        private string MetaFilePath => Path.Combine(_basePath, "meta_progression.json");

        public RunState LoadRunState()
        {
            if (!File.Exists(RunFilePath)) return new RunState();
            try
            {
                string json = File.ReadAllText(RunFilePath);
                return JsonConvert.DeserializeObject<RunState>(json, JsonSettings) ?? new RunState();
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[SaveRepository] Failed to read RunState: {ex.Message}");
                return new RunState();
            }
        }

        public void SaveRunState(RunState state)
        {
            if (state == null) return;
            Directory.CreateDirectory(_basePath);
            string json = JsonConvert.SerializeObject(state, JsonSettings);
            File.WriteAllText(RunFilePath, json);
        }

        public void DeleteRunState()
        {
            if (File.Exists(RunFilePath)) File.Delete(RunFilePath);
        }

        public MetaProgressionData LoadMetaProgression()
        {
            if (!File.Exists(MetaFilePath)) return new MetaProgressionData();
            try
            {
                string json = File.ReadAllText(MetaFilePath);
                return JsonConvert.DeserializeObject<MetaProgressionData>(json, JsonSettings) ?? new MetaProgressionData();
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[SaveRepository] Failed to read MetaProgression: {ex.Message}");
                return new MetaProgressionData();
            }
        }

        public void SaveMetaProgression(MetaProgressionData meta)
        {
            if (meta == null) return;
            Directory.CreateDirectory(_basePath);
            string json = JsonConvert.SerializeObject(meta, JsonSettings);
            File.WriteAllText(MetaFilePath, json);
        }
    }
}
