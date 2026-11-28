using System.IO;
using System.Linq;
using NUnit.Framework;
using PokeIsekai.Data;
using PokeIsekai.Domain.Models;
using PokeIsekai.Domain.Services;
using UnityEngine;

namespace PokeIsekai.Tests.EditMode
{
    public class CatalogAndNarrativeIntegrityTests
    {
        [Test]
        public void Catalog_Has280Pokemon_3Starters_10DemonKings_840Dialogues_AndValidAssets()
        {
            var db = EmbeddedGameDatabase.LoadFromResources();
            var errors = CatalogValidator.ValidateAll(db.Catalog, db.DemonKings, db.Dialogues, db.PlayerDialogues);
            Assert.IsEmpty(errors, string.Join("\n", errors));

            Assert.AreEqual(280, db.Catalog.Count);
            Assert.AreEqual(3, db.Starters.Count);
            Assert.AreEqual(10, db.DemonKings.Count);

            // Verify physical offline files exist for all 280 Pokemon (both regular and shiny 3D GLBs + 2D sprites)
            foreach (var sp in db.Catalog)
            {
                string regGlb = Path.Combine(Application.streamingAssetsPath, sp.ModelRegularPath);
                string shyGlb = Path.Combine(Application.streamingAssetsPath, sp.ModelShinyPath);
                Assert.IsTrue(File.Exists(regGlb), $"Missing regular 3D GLB: {regGlb}");
                Assert.IsTrue(File.Exists(shyGlb), $"Missing shiny 3D GLB: {shyGlb}");

                var regSprite = Resources.Load<Sprite>(sp.SpriteRegularPath);
                var shySprite = Resources.Load<Sprite>(sp.SpriteShinyPath);
                Assert.IsNotNull(regSprite, $"Missing regular 2D Sprite: {sp.SpriteRegularPath}");
                Assert.IsNotNull(shySprite, $"Missing shiny 2D Sprite: {sp.SpriteShinyPath}");
            }
        }

        [Test]
        public void RealmEncounters_StrictlyMatchBiomeTypes()
        {
            var db = EmbeddedGameDatabase.LoadFromResources();
            var rng = new SeededRandomSource(12345);

            foreach (RealmId realm in System.Enum.GetValues(typeof(RealmId)))
            {
                for (int i = 0; i < 60; i++)
                {
                    var sp = EncounterGenerator.PickWildSpeciesForRealm(db.Catalog, realm, i % 4 == 3, rng);
                    Assert.IsTrue(EncounterGenerator.MatchesRealmBiome(sp, realm),
                        $"Species {sp.Name} ({sp.PrimaryType}/{sp.SecondaryType}) does not match biome {realm}");
                }
            }
        }

        [Test]
        public void DemonKings_HaveAtLeast5Females_1Male_1Genderless_AndDistinctTypes()
        {
            var db = EmbeddedGameDatabase.LoadFromResources();
            Assert.GreaterOrEqual(db.DemonKings.Count(d => d.Gender == PokemonGender.Female), 5);
            Assert.GreaterOrEqual(db.DemonKings.Count(d => d.Gender == PokemonGender.Male), 1);
            Assert.GreaterOrEqual(db.DemonKings.Count(d => d.Gender == PokemonGender.Genderless), 1);
            Assert.AreEqual(db.DemonKings.Count, db.DemonKings.Select(d => d.PrimaryType).Distinct().Count());
        }
    }
}
