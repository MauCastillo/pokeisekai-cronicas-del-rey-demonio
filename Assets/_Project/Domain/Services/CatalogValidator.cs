using System.Collections.Generic;
using System.Linq;
using PokeIsekai.Domain.Models;

namespace PokeIsekai.Domain.Services
{
    public static class CatalogValidator
    {
        public static List<string> ValidateAll(
            IReadOnlyList<PokemonSpecies> catalog,
            IReadOnlyList<DemonKingData> demonKings,
            IReadOnlyList<PokemonDialogueEntry> dialogues,
            PlayerDialogueBank playerBank)
        {
            var errors = new List<string>();
            if (catalog == null || catalog.Count != 280)
                errors.Add($"Catalog must have exactly 280 Pokemon, found {catalog?.Count ?? 0}.");

            if (catalog != null)
            {
                var byId = catalog.ToDictionary(s => s.Id);
                if (byId.Count != catalog.Count)
                    errors.Add("Duplicate Pokemon IDs found in catalog.");

                var starters = catalog.Where(s => s.IsStarter).ToList();
                if (starters.Count != 3)
                    errors.Add($"Expected 3 starters, found {starters.Count}.");

                foreach (var st in starters)
                {
                    if (st.EvolutionStage != 1)
                        errors.Add($"Starter {st.Name} is not Stage 1.");
                    if (!byId.TryGetValue(st.NextEvolutionId, out var stage2) ||
                        !byId.TryGetValue(stage2.NextEvolutionId, out _))
                    {
                        errors.Add($"Starter {st.Name} does not have at least 2 higher evolutions in catalog.");
                    }
                }

                foreach (var sp in catalog)
                {
                    if (string.IsNullOrWhiteSpace(sp.ModelRegularPath) || string.IsNullOrWhiteSpace(sp.ModelShinyPath))
                        errors.Add($"Pokemon {sp.Id} missing 3D model paths.");
                }
            }

            if (demonKings == null || demonKings.Count == 0 || demonKings.Count > 10)
            {
                errors.Add($"Demon King pool must be 1..10, found {demonKings?.Count ?? 0}.");
            }
            else
            {
                int females = demonKings.Count(d => d.Gender == PokemonGender.Female);
                int males = demonKings.Count(d => d.Gender == PokemonGender.Male);
                int genderless = demonKings.Count(d => d.Gender == PokemonGender.Genderless);
                if (females < 5) errors.Add($"Demon Kings need >= 5 Female, found {females}.");
                if (males < 1) errors.Add($"Demon Kings need >= 1 Male, found {males}.");
                if (genderless < 1) errors.Add($"Demon Kings need >= 1 Genderless, found {genderless}.");

                foreach (var dk in demonKings)
                {
                    if (dk.ThroneOpening == null || dk.ThroneOpening.Count < 3 ||
                        string.IsNullOrWhiteSpace(dk.ChronicleBody) ||
                        dk.AttemptTaunts == null || dk.AttemptTaunts.Count < 3)
                    {
                        errors.Add($"Demon King {dk.Name} has incomplete narrative arcs.");
                    }
                    if (dk.Signposts == null || dk.Signposts.Count < 4)
                    {
                        errors.Add($"Demon King {dk.Name} has missing signposts.");
                    }
                    else
                    {
                        foreach (var sign in dk.Signposts)
                        {
                            if (string.IsNullOrWhiteSpace(sign.Text) || sign.Text.Length > 256)
                                errors.Add($"Signpost for Demon King {dk.Name} violated <= 256 char limit ({sign.Text?.Length ?? 0}).");
                        }
                    }
                }
            }

            if (dialogues == null || dialogues.Count != 280)
            {
                errors.Add($"Expected 280 dialogue entries, found {dialogues?.Count ?? 0}.");
            }
            else
            {
                int totalSeq = 0;
                foreach (var d in dialogues)
                {
                    if (d.Sequences == null || d.Sequences.Count < 3)
                        errors.Add($"Pokemon {d.PokemonId} has < 3 dialogue sequences.");
                    else
                    {
                        totalSeq += d.Sequences.Count;
                        if (d.Sequences.Select(s => s.Turns?.FirstOrDefault()?.Text).Distinct().Count() < 3)
                            errors.Add($"Pokemon {d.PokemonId} sequences are not distinct.");
                    }

                    if (d.SeductionSequence == null || d.SeductionSequence.Turns == null ||
                        d.SeductionSequence.Turns.Count == 0 || d.SeductionSequence.Turns.Count > 8)
                    {
                        errors.Add($"Pokemon {d.PokemonId} seduction sequence must have 1..8 turns.");
                    }
                }
                if (totalSeq < 840)
                    errors.Add($"Total standard sequences {totalSeq} < 840.");
            }

            if (playerBank == null)
            {
                errors.Add("PlayerDialogueBank is null.");
            }
            else
            {
                CheckVariants(playerBank.Empathetic, "Empathetic", errors);
                CheckVariants(playerBank.Cynical, "Cynical", errors);
                CheckVariants(playerBank.LoreProbe, "LoreProbe", errors);
                CheckVariants(playerBank.Persuasion, "Persuasion", errors);
                CheckVariants(playerBank.Deception, "Deception", errors);
                CheckVariants(playerBank.Intimidation, "Intimidation", errors);
                CheckVariants(playerBank.PhobiaReaction, "PhobiaReaction", errors);
                CheckVariants(playerBank.SeductionReply, "SeductionReply", errors);
            }

            return errors;
        }

        private static void CheckVariants(List<string> list, string name, List<string> errors)
        {
            if (list == null || list.Distinct().Count() < 10)
                errors.Add($"Player dialogue category {name} has < 10 distinct variants.");
        }
    }
}
