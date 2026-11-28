using System;
using System.Collections.Generic;
using System.Linq;
using PokeIsekai.Domain.Models;

namespace PokeIsekai.Domain.Services
{
    public static class EncounterGenerator
    {
        public const double ShinyProbability = 0.15;
        public const double Realm1EvolvedProbability = 0.10;
        public const double InfatuatedBaseProbability = 0.08;
        public const double InfatuatedShinyFemaleBonus = 0.25;

        public static string GetRealmDisplayName(RealmId realm)
        {
            return realm switch
            {
                RealmId.HiddenDepths => "Reino Escondido en las Profundidades",
                RealmId.WitheredForest => "Bosque de los Susurros Marchitos",
                RealmId.SilentFrost => "Páramo de Escarcha Silenciosa",
                RealmId.ObsidianCitadel => "Ciudadela de Ceniza y Obsidiana",
                _ => "Reino Desconocido"
            };
        }

        public static ElementType[] GetRealmAllowedTypes(RealmId realm)
        {
            return realm switch
            {
                RealmId.HiddenDepths => new[] { ElementType.Water },
                RealmId.WitheredForest => new[] { ElementType.Grass, ElementType.Bug, ElementType.Poison, ElementType.Ground },
                RealmId.SilentFrost => new[] { ElementType.Ice, ElementType.Rock, ElementType.Psychic, ElementType.Electric },
                RealmId.ObsidianCitadel => new[] { ElementType.Fire, ElementType.Dark, ElementType.Dragon, ElementType.Ghost, ElementType.Steel },
                _ => new[] { ElementType.Normal }
            };
        }

        public static bool MatchesRealmBiome(PokemonSpecies species, RealmId realm)
        {
            if (species == null) return false;
            var allowed = GetRealmAllowedTypes(realm);
            foreach (var t in allowed)
            {
                if (species.PrimaryType == t || species.SecondaryType == t)
                    return true;
            }
            return false;
        }

        public static (float hpMult, float atkMult, float defMult) GetRealmEnemyMultipliers(RealmId realm, bool isBoss, bool isDemonKing)
        {
            if (isDemonKing) return (4.15f, 2.25f, 1.50f);

            var baseCurve = realm switch
            {
                RealmId.HiddenDepths => (0.75f, 0.58f, 0.78f),
                RealmId.WitheredForest => (2.18f, 1.32f, 1.12f),
                RealmId.SilentFrost => (2.95f, 1.68f, 1.28f),
                RealmId.ObsidianCitadel => (3.88f, 2.15f, 1.46f),
                _ => (1.0f, 1.0f, 1.0f)
            };

            if (isBoss)
            {
                return (baseCurve.Item1 * 1.15f, baseCurve.Item2 * 1.08f, baseCurve.Item3 * 1.06f);
            }
            return baseCurve;
        }

        public static PokemonGender RollGender(GenderRule rule, IRandomSource rng)
        {
            return rule switch
            {
                GenderRule.FixedMale => PokemonGender.Male,
                GenderRule.FixedFemale => PokemonGender.Female,
                GenderRule.Genderless => PokemonGender.Genderless,
                _ => rng.NextDouble() < 0.5 ? PokemonGender.Male : PokemonGender.Female
            };
        }

        public static bool RollShiny(IRandomSource rng) => rng.NextDouble() < ShinyProbability;

        public static bool RollInfatuated(bool isShiny, PokemonGender gender, IRandomSource rng)
        {
            double chance = InfatuatedBaseProbability + (isShiny && gender == PokemonGender.Female ? InfatuatedShinyFemaleBonus : 0.0);
            return rng.NextDouble() < chance;
        }

        public static PokemonSpecies PickWildSpeciesForRealm(
            IReadOnlyList<PokemonSpecies> catalog,
            RealmId realm,
            bool isBossCastle,
            IRandomSource rng)
        {
            var biomePool = catalog
                .Where(s => !s.IsDemonKingCandidate && MatchesRealmBiome(s, realm))
                .ToList();

            if (biomePool.Count == 0)
                throw new InvalidOperationException($"No species match biome {realm}");

            if (realm == RealmId.HiddenDepths && !isBossCastle)
            {
                bool spawnEvolved = rng.NextDouble() < Realm1EvolvedProbability;
                var stageFiltered = biomePool
                    .Where(s => spawnEvolved ? s.EvolutionStage >= 2 : s.EvolutionStage == 1)
                    .ToList();
                if (stageFiltered.Count > 0)
                    return stageFiltered[rng.NextInt(0, stageFiltered.Count)];
            }

            if (isBossCastle)
            {
                var bosses = biomePool.Where(s => s.EvolutionStage >= 2).ToList();
                if (bosses.Count > 0)
                    return bosses[rng.NextInt(0, bosses.Count)];
            }

            return biomePool[rng.NextInt(0, biomePool.Count)];
        }

        public static PokemonInstance InstantiateWild(
            PokemonSpecies species,
            RealmId realm,
            bool isBossCastle,
            IRandomSource rng)
        {
            bool isShiny = RollShiny(rng);
            PokemonGender gender = RollGender(species.GenderRule, rng);
            bool isInfatuated = RollInfatuated(isShiny, gender, rng);
            var (hpM, atkM, defM) = GetRealmEnemyMultipliers(realm, isBossCastle, false);

            int maxHp = Math.Max(30, (int)Math.Round((species.BaseHp + 40) * hpM));
            int atk = Math.Max(20, (int)Math.Round(species.BaseAttack * atkM));
            int def = Math.Max(20, (int)Math.Round(species.BaseDefense * defM));

            return new PokemonInstance
            {
                Uid = Guid.NewGuid().ToString("N"),
                SpeciesId = species.Id,
                Name = species.Name,
                PrimaryType = species.PrimaryType,
                SecondaryType = species.SecondaryType,
                EvolutionStage = species.EvolutionStage,
                IsShiny = isShiny,
                Gender = gender,
                IsInfatuated = isInfatuated,
                RecruitmentMethod = RecruitmentMethod.CombatVictory,
                Xp = 0,
                MaxHp = maxHp,
                CurrentHp = maxHp,
                EffectiveAttack = atk,
                EffectiveDefense = def,
                EffectiveSpeed = species.BaseSpeed,
                IsDemonKing = false,
                Moves = new List<MoveDefinition>(species.Moves)
            };
        }

        public static PokemonInstance InstantiateDemonKing(PokemonSpecies species, DemonKingData dkData, IRandomSource rng)
        {
            bool isShiny = RollShiny(rng);
            var (hpM, atkM, defM) = GetRealmEnemyMultipliers(RealmId.ObsidianCitadel, true, true);
            int maxHp = Math.Max(120, (int)Math.Round((species.BaseHp + 45) * hpM));
            int atk = Math.Max(40, (int)Math.Round(species.BaseAttack * atkM));
            int def = Math.Max(40, (int)Math.Round(species.BaseDefense * defM));

            return new PokemonInstance
            {
                Uid = $"DEMON_KING_{species.Id}",
                SpeciesId = species.Id,
                Name = dkData.Name,
                PrimaryType = species.PrimaryType,
                SecondaryType = species.SecondaryType,
                EvolutionStage = 3,
                IsShiny = isShiny,
                Gender = dkData.Gender,
                IsInfatuated = false,
                RecruitmentMethod = RecruitmentMethod.CombatVictory,
                Xp = 0,
                MaxHp = maxHp,
                CurrentHp = maxHp,
                EffectiveAttack = atk,
                EffectiveDefense = def,
                EffectiveSpeed = species.BaseSpeed + 10,
                IsDemonKing = true,
                Moves = new List<MoveDefinition>(species.Moves)
            };
        }

        public static PokemonInstance InstantiateStarter(PokemonSpecies species, IRandomSource rng)
        {
            PokemonGender gender = RollGender(species.GenderRule, rng);
            int maxHp = species.BaseHp + 55;
            return new PokemonInstance
            {
                Uid = Guid.NewGuid().ToString("N"),
                SpeciesId = species.Id,
                Name = species.Name,
                PrimaryType = species.PrimaryType,
                SecondaryType = species.SecondaryType,
                EvolutionStage = species.EvolutionStage,
                IsShiny = false,
                Gender = gender,
                IsInfatuated = false,
                RecruitmentMethod = RecruitmentMethod.Starter,
                Xp = 0,
                MaxHp = maxHp,
                CurrentHp = maxHp,
                EffectiveAttack = species.BaseAttack + 12,
                EffectiveDefense = species.BaseDefense + 8,
                EffectiveSpeed = species.BaseSpeed,
                IsDemonKing = false,
                Moves = new List<MoveDefinition>(species.Moves)
            };
        }
    }
}
