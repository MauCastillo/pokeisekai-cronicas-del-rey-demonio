using System;
using System.Collections.Generic;
using PokeIsekai.Domain.Models;

namespace PokeIsekai.Domain.Services
{
    public sealed class ProgressionOutcome
    {
        public int XpGranted;
        public int EvolutionsTriggered;
        public int StatBoostsApplied;
        public string LastBoostedStat;
    }

    public static class ProgressionService
    {
        public const int VictoryXp = 35;
        public const int DefeatXp = 15;
        public const int EvolutionThresholdXp = 100;
        public const float PostMaxStatBoostMultiplier = 1.02f;

        public static ProgressionOutcome ApplyBattleXp(
            PokemonInstance pokemon,
            bool victory,
            IReadOnlyDictionary<int, PokemonSpecies> speciesById,
            IRandomSource rng)
        {
            var outcome = new ProgressionOutcome();
            if (pokemon == null) return outcome;

            int xpGain = victory ? VictoryXp : DefeatXp;
            pokemon.Xp += xpGain;
            outcome.XpGranted = xpGain;

            while (pokemon.Xp >= EvolutionThresholdXp)
            {
                pokemon.Xp -= EvolutionThresholdXp;
                if (speciesById != null &&
                    speciesById.TryGetValue(pokemon.SpeciesId, out var currentSpecies) &&
                    currentSpecies.NextEvolutionId > 0 &&
                    speciesById.TryGetValue(currentSpecies.NextEvolutionId, out var nextSpecies))
                {
                    pokemon.SpeciesId = nextSpecies.Id;
                    pokemon.Name = nextSpecies.Name;
                    pokemon.PrimaryType = nextSpecies.PrimaryType;
                    pokemon.SecondaryType = nextSpecies.SecondaryType;
                    pokemon.EvolutionStage = nextSpecies.EvolutionStage;
                    pokemon.MaxHp = Math.Max(pokemon.MaxHp + 20, nextSpecies.BaseHp + 55);
                    pokemon.CurrentHp = pokemon.MaxHp;
                    pokemon.EffectiveAttack = Math.Max(pokemon.EffectiveAttack + 8,
                        (int)Math.Round((nextSpecies.BaseAttack + 12) * pokemon.AttackBonusMultiplier));
                    pokemon.EffectiveDefense = Math.Max(pokemon.EffectiveDefense + 8,
                        (int)Math.Round((nextSpecies.BaseDefense + 8) * pokemon.DefenseBonusMultiplier));
                    pokemon.EffectiveSpeed = nextSpecies.BaseSpeed;
                    pokemon.Moves = new List<MoveDefinition>(nextSpecies.Moves);
                    outcome.EvolutionsTriggered++;
                }
                else
                {
                    bool boostAttack = rng.NextDouble() < 0.5;
                    if (boostAttack)
                    {
                        pokemon.AttackBonusMultiplier *= PostMaxStatBoostMultiplier;
                        pokemon.EffectiveAttack = Math.Max(pokemon.EffectiveAttack + 1,
                            (int)Math.Round(pokemon.EffectiveAttack * PostMaxStatBoostMultiplier));
                        outcome.LastBoostedStat = "Ataque";
                    }
                    else
                    {
                        pokemon.DefenseBonusMultiplier *= PostMaxStatBoostMultiplier;
                        pokemon.EffectiveDefense = Math.Max(pokemon.EffectiveDefense + 1,
                            (int)Math.Round(pokemon.EffectiveDefense * PostMaxStatBoostMultiplier));
                        outcome.LastBoostedStat = "Defensa";
                    }
                    outcome.StatBoostsApplied++;
                }
            }

            return outcome;
        }
    }
}
