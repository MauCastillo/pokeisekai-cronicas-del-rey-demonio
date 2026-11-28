using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using PokeIsekai.Domain.Models;
using UnityEngine;

namespace PokeIsekai.Data
{
    public sealed class EmbeddedGameDatabase
    {
        [Serializable]
        private sealed class CatalogWrapper
        {
            public List<PokemonSpecies> Items = new List<PokemonSpecies>();
        }

        [Serializable]
        private sealed class DemonKingsWrapper
        {
            public List<DemonKingData> DemonKings = new List<DemonKingData>();
            public List<WorldChapterData> WorldChapters = new List<WorldChapterData>();
        }

        [Serializable]
        private sealed class DialoguesWrapper
        {
            public List<PokemonDialogueEntry> Entries = new List<PokemonDialogueEntry>();
        }

        private static readonly JsonSerializerSettings JsonSettings = new JsonSerializerSettings
        {
            Converters = { new StringEnumConverter() },
            MissingMemberHandling = MissingMemberHandling.Ignore
        };

        public IReadOnlyList<PokemonSpecies> Catalog { get; private set; }
        public IReadOnlyDictionary<int, PokemonSpecies> SpeciesById { get; private set; }
        public IReadOnlyList<PokemonSpecies> Starters { get; private set; }
        public IReadOnlyList<DemonKingData> DemonKings { get; private set; }
        public IReadOnlyDictionary<int, DemonKingData> DemonKingsById { get; private set; }
        public IReadOnlyList<WorldChapterData> WorldChapters { get; private set; }
        public IReadOnlyList<PokemonDialogueEntry> Dialogues { get; private set; }
        public IReadOnlyDictionary<int, PokemonDialogueEntry> DialoguesByPokemonId { get; private set; }
        public PlayerDialogueBank PlayerDialogues { get; private set; }

        public static EmbeddedGameDatabase LoadFromResources()
        {
            var catAsset = Resources.Load<TextAsset>("Data/pokemon_catalog_280");
            var dkAsset = Resources.Load<TextAsset>("Data/demon_kings_10");
            var dlgAsset = Resources.Load<TextAsset>("Data/pokemon_dialogues_280");
            var playerAsset = Resources.Load<TextAsset>("Data/player_dialogues");

            if (catAsset == null || dkAsset == null || dlgAsset == null || playerAsset == null)
            {
                throw new InvalidOperationException("Missing embedded JSON database assets under Resources/Data/.");
            }

            var catWrap = JsonConvert.DeserializeObject<CatalogWrapper>(catAsset.text, JsonSettings);
            var dkWrap = JsonConvert.DeserializeObject<DemonKingsWrapper>(dkAsset.text, JsonSettings);
            var dlgWrap = JsonConvert.DeserializeObject<DialoguesWrapper>(dlgAsset.text, JsonSettings);
            var pBank = JsonConvert.DeserializeObject<PlayerDialogueBank>(playerAsset.text, JsonSettings);

            var db = new EmbeddedGameDatabase
            {
                Catalog = catWrap.Items,
                SpeciesById = catWrap.Items.ToDictionary(s => s.Id),
                Starters = catWrap.Items.Where(s => s.IsStarter).OrderBy(s => s.Id).ToList(),
                DemonKings = dkWrap.DemonKings,
                DemonKingsById = dkWrap.DemonKings.ToDictionary(d => d.PokemonId),
                WorldChapters = dkWrap.WorldChapters,
                Dialogues = dlgWrap.Entries,
                DialoguesByPokemonId = dlgWrap.Entries.ToDictionary(d => d.PokemonId),
                PlayerDialogues = pBank
            };

            return db;
        }

        public PokemonSpecies GetSpecies(int id) =>
            SpeciesById.TryGetValue(id, out var sp) ? sp : null;

        public DemonKingData GetDemonKing(int id) =>
            DemonKingsById.TryGetValue(id, out var dk) ? dk : null;

        public PokemonDialogueEntry GetDialogue(int pokemonId) =>
            DialoguesByPokemonId.TryGetValue(pokemonId, out var d) ? d : null;

        public string GetSignpostText(int demonKingId, RealmId realm, int indexInRealm)
        {
            var dk = GetDemonKing(demonKingId);
            if (dk == null || dk.Signposts == null) return string.Empty;
            var match = dk.Signposts.FirstOrDefault(s => s.RealmId == (int)realm && s.IndexInRealm == indexInRealm)
                        ?? dk.Signposts.FirstOrDefault(s => s.RealmId == (int)realm);
            return match?.Text ?? string.Empty;
        }
    }
}
