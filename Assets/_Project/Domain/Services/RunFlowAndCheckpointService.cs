using System;
using System.Collections.Generic;
using System.Linq;
using PokeIsekai.Domain.Models;

namespace PokeIsekai.Domain.Services
{
    public static class RunFlowAndCheckpointService
    {
        public const int MaxDemonKingAttempts = 3;
        public const int NodesPerRealm = 4; // 3 wild/signpost nodes + 1 boss/castle node per realm

        public static RunState CreateNewRun(
            PhobiaType phobia,
            PokemonSpecies chosenStarter,
            IReadOnlyList<PokemonSpecies> catalog,
            IReadOnlyList<DemonKingData> demonKings,
            IRandomSource rng)
        {
            var dkData = demonKings[rng.NextInt(0, demonKings.Count)];
            var dkSpecies = catalog.First(s => s.Id == dkData.PokemonId);
            var starter = EncounterGenerator.InstantiateStarter(chosenStarter, rng);

            var run = new RunState
            {
                HasActiveRun = true,
                PlayerPhobia = phobia,
                DemonKingPokemonId = dkData.PokemonId,
                CurrentRealm = RealmId.HiddenDepths,
                CurrentNodeIndex = 0,
                DemonKingAttemptsUsed = 0,
                Roster = new List<PokemonInstance> { starter },
                ActiveTeamUids = new List<string> { starter.Uid },
                Bonuses = new BonusInventory(),
                Nodes = new List<OverworldNodeState>()
            };

            foreach (RealmId realm in Enum.GetValues(typeof(RealmId)))
            {
                for (int i = 0; i < NodesPerRealm; i++)
                {
                    bool isLastInRealm = (i == NodesPerRealm - 1);
                    bool isDemonKingThrone = (realm == RealmId.ObsidianCitadel && isLastInRealm);

                    PokemonInstance enc;
                    if (isDemonKingThrone)
                    {
                        enc = EncounterGenerator.InstantiateDemonKing(dkSpecies, dkData, rng);
                    }
                    else
                    {
                        var sp = EncounterGenerator.PickWildSpeciesForRealm(catalog, realm, isLastInRealm, rng);
                        enc = EncounterGenerator.InstantiateWild(sp, realm, isLastInRealm, rng);
                    }

                    run.Nodes.Add(new OverworldNodeState
                    {
                        NodeId = $"R{(int)realm}_N{i}",
                        Realm = realm,
                        IndexInRealm = i,
                        IsBossCastle = isLastInRealm,
                        IsDemonKingThrone = isDemonKingThrone,
                        IsCleared = false,
                        AssignedEncounter = enc
                    });
                }
            }

            CaptureRealmCheckpoint(run);
            return run;
        }

        public static void CaptureRealmCheckpoint(RunState run)
        {
            run.Checkpoint = new RealmCheckpoint
            {
                Realm = run.CurrentRealm,
                HighestClearedNodeIndex = -1,
                RosterSnapshot = run.Roster.Select(p => p.Clone()).ToList(),
                ActiveTeamUidsSnapshot = new List<string>(run.ActiveTeamUids),
                BonusesSnapshot = run.Bonuses.Clone(),
                DemonKingAttemptsUsedSnapshot = run.DemonKingAttemptsUsed
            };
        }

        public static PostDefeatResolution ResolveWildDefeatAndEscape(
            RunState run,
            bool escapeSucceeded)
        {
            if (escapeSucceeded)
                return PostDefeatResolution.Escaped;

            if (run.CurrentRealm == RealmId.HiddenDepths || run.CurrentRealm == RealmId.WitheredForest)
            {
                ResetRunCompletely(run);
                return PostDefeatResolution.TotalGameOver;
            }

            // Realms 3 & 4: Restore Realm Checkpoint
            if (run.Checkpoint != null)
            {
                run.CurrentRealm = run.Checkpoint.Realm;
                run.CurrentNodeIndex = 0;
                run.Roster = run.Checkpoint.RosterSnapshot.Select(p => p.Clone()).ToList();
                run.ActiveTeamUids = new List<string>(run.Checkpoint.ActiveTeamUidsSnapshot);
                run.Bonuses = run.Checkpoint.BonusesSnapshot.Clone();
                foreach (var n in run.Nodes.Where(n => n.Realm == run.CurrentRealm))
                {
                    n.IsCleared = false;
                }
            }
            return PostDefeatResolution.RealmCheckpointReset;
        }

        public static bool ResolveDemonKingDefeat(RunState run)
        {
            run.DemonKingAttemptsUsed++;
            if (run.DemonKingAttemptsUsed >= MaxDemonKingAttempts)
            {
                ResetRunCompletely(run);
                return true; // Game Over - full reset
            }

            // Heal team back to full for next retry attempt while preserving skull counter!
            foreach (var p in run.Roster)
            {
                p.CurrentHp = p.MaxHp;
            }
            return false;
        }

        public static void ResolveDemonKingVictory(RunState run, MetaProgressionData meta)
        {
            if (meta != null)
            {
                meta.ForbiddenChroniclesUnlocked = true;
                if (!meta.DefeatedDemonKingIds.Contains(run.DemonKingPokemonId))
                    meta.DefeatedDemonKingIds.Add(run.DemonKingPokemonId);
                meta.TotalRunsCompleted++;
            }
            run.HasActiveRun = false;
        }

        public static bool ShouldShowDemonKingSkullHud(RunState run) =>
            run != null && run.HasActiveRun && run.DemonKingAttemptsUsed >= 1;

        public static void ResetRunCompletely(RunState run)
        {
            run.HasActiveRun = false;
            run.Roster.Clear();
            run.ActiveTeamUids.Clear();
            run.Nodes.Clear();
            run.Bonuses = new BonusInventory();
            run.DemonKingAttemptsUsed = 0;
            run.Checkpoint = null;
        }
    }
}
