using System;
using System.Collections.Generic;
using System.Linq;
using PokeIsekai.Domain.Models;

namespace PokeIsekai.Domain.Services
{
    public sealed class RealmSimulationSummary
    {
        public RealmId Realm;
        public int BattlesSimulated;
        public double AverageLivesLost;
        public double PlayerWinRate;
    }

    public static class RealmBalanceSimulator
    {
        public static RealmSimulationSummary SimulateRealmAttrition(
            IReadOnlyList<PokemonSpecies> catalog,
            RealmId realm,
            int iterations,
            int seed = 42)
        {
            var rng = new SeededRandomSource(seed);
            var starters = catalog.Where(s => s.IsStarter).ToList();
            var stage2Pool = catalog.Where(s => !s.IsDemonKingCandidate && s.EvolutionStage == 2).ToList();
            var stage3Pool = catalog.Where(s => !s.IsDemonKingCandidate && s.EvolutionStage == 3).ToList();

            double totalLivesLost = 0.0;
            int wins = 0;

            for (int i = 0; i < iterations; i++)
            {
                var team = BuildTypicalTeamForRealm(realm, starters, stage2Pool, stage3Pool, rng);
                var enemySpecies = EncounterGenerator.PickWildSpeciesForRealm(catalog, realm, false, rng);
                var enemy = EncounterGenerator.InstantiateWild(enemySpecies, realm, false, rng);
                PhobiaType phobia = (PhobiaType)(i % 3);

                int activeIdx = 0;
                int round = 0;
                while (activeIdx < team.Count && enemy.CurrentHp > 0 && round < 40)
                {
                    round++;
                    var ally = team[activeIdx];
                    bool allyFirst = ally.EffectiveSpeed >= enemy.EffectiveSpeed;

                    if (allyFirst)
                    {
                        var move = CombatEngine.ChooseBestAiMove(ally, enemy, rng);
                        CombatEngine.ExecuteStrike(ally, enemy, move, null, rng);
                        if (enemy.CurrentHp <= 0) break;

                        var eMove = CombatEngine.ChooseBestAiMove(enemy, ally, rng);
                        CombatEngine.ExecuteStrike(enemy, ally, eMove, phobia, rng);
                        if (ally.CurrentHp <= 0) activeIdx++;
                    }
                    else
                    {
                        var eMove = CombatEngine.ChooseBestAiMove(enemy, ally, rng);
                        CombatEngine.ExecuteStrike(enemy, ally, eMove, phobia, rng);
                        if (ally.CurrentHp <= 0)
                        {
                            activeIdx++;
                            continue;
                        }
                        var move = CombatEngine.ChooseBestAiMove(ally, enemy, rng);
                        CombatEngine.ExecuteStrike(ally, enemy, move, null, rng);
                    }
                }

                if (enemy.CurrentHp <= 0) wins++;

                double livesLost = 0.0;
                foreach (var p in team)
                {
                    if (p.CurrentHp <= 0) livesLost += 1.0;
                    else livesLost += (1.0 - (double)p.CurrentHp / p.MaxHp);
                }
                totalLivesLost += Math.Min(3.0, livesLost);
            }

            return new RealmSimulationSummary
            {
                Realm = realm,
                BattlesSimulated = iterations,
                AverageLivesLost = totalLivesLost / iterations,
                PlayerWinRate = (double)wins / iterations
            };
        }

        private static List<PokemonInstance> BuildTypicalTeamForRealm(
            RealmId realm,
            List<PokemonSpecies> starters,
            List<PokemonSpecies> stage2Pool,
            List<PokemonSpecies> stage3Pool,
            IRandomSource rng)
        {
            var team = new List<PokemonInstance>(3);
            for (int slot = 0; slot < 3; slot++)
            {
                PokemonSpecies sp;
                if (realm == RealmId.HiddenDepths)
                {
                    sp = starters[slot % starters.Count];
                }
                else if (realm == RealmId.WitheredForest)
                {
                    sp = (slot == 0 && stage2Pool.Count > 0)
                        ? stage2Pool[rng.NextInt(0, stage2Pool.Count)]
                        : starters[rng.NextInt(0, starters.Count)];
                }
                else if (realm == RealmId.SilentFrost)
                {
                    sp = stage2Pool[rng.NextInt(0, stage2Pool.Count)];
                }
                else
                {
                    sp = (slot == 0 && stage3Pool.Count > 0)
                        ? stage3Pool[rng.NextInt(0, stage3Pool.Count)]
                        : stage2Pool[rng.NextInt(0, stage2Pool.Count)];
                }

                var inst = EncounterGenerator.InstantiateStarter(sp, rng);
                // Slight XP / stat growth across later realms
                float boost = realm switch
                {
                    RealmId.WitheredForest => 1.04f,
                    RealmId.SilentFrost => 1.10f,
                    RealmId.ObsidianCitadel => 1.18f,
                    _ => 1.0f
                };
                inst.MaxHp = (int)Math.Round(inst.MaxHp * boost);
                inst.CurrentHp = inst.MaxHp;
                inst.EffectiveAttack = (int)Math.Round(inst.EffectiveAttack * boost);
                inst.EffectiveDefense = (int)Math.Round(inst.EffectiveDefense * boost);
                team.Add(inst);
            }
            return team;
        }
    }
}
