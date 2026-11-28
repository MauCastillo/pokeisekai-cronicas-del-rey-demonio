using System;
using System.Collections.Generic;

namespace PokeIsekai.Domain.Models
{
    [Serializable]
    public sealed class MoveDefinition
    {
        public string Id;
        public string Name;
        public ElementType Type;
        public int Power;
        public int Accuracy;
    }

    [Serializable]
    public sealed class PokemonSpecies
    {
        public int Id;
        public string Name;
        public ElementType PrimaryType;
        public ElementType SecondaryType;
        public int EvolutionStage;
        public int NextEvolutionId;
        public GenderRule GenderRule;
        public bool IsStarter;
        public bool IsDemonKingCandidate;
        public int BaseHp;
        public int BaseAttack;
        public int BaseDefense;
        public int BaseSpeed;
        public string ModelRegularPath;
        public string ModelShinyPath;
        public string SpriteRegularPath;
        public string SpriteShinyPath;
        public List<MoveDefinition> Moves = new List<MoveDefinition>();
    }

    [Serializable]
    public sealed class PokemonInstance
    {
        public string Uid;
        public int SpeciesId;
        public string Name;
        public ElementType PrimaryType;
        public ElementType SecondaryType;
        public int EvolutionStage;
        public bool IsShiny;
        public PokemonGender Gender;
        public bool IsInfatuated;
        public RecruitmentMethod RecruitmentMethod;
        public int Xp;
        public int CurrentHp;
        public int MaxHp;
        public int EffectiveAttack;
        public int EffectiveDefense;
        public int EffectiveSpeed;
        public float AttackBonusMultiplier = 1f;
        public float DefenseBonusMultiplier = 1f;
        public bool IsDemonKing;
        public List<MoveDefinition> Moves = new List<MoveDefinition>();

        public PokemonInstance Clone()
        {
            return new PokemonInstance
            {
                Uid = Uid,
                SpeciesId = SpeciesId,
                Name = Name,
                PrimaryType = PrimaryType,
                SecondaryType = SecondaryType,
                EvolutionStage = EvolutionStage,
                IsShiny = IsShiny,
                Gender = Gender,
                IsInfatuated = IsInfatuated,
                RecruitmentMethod = RecruitmentMethod,
                Xp = Xp,
                CurrentHp = CurrentHp,
                MaxHp = MaxHp,
                EffectiveAttack = EffectiveAttack,
                EffectiveDefense = EffectiveDefense,
                EffectiveSpeed = EffectiveSpeed,
                AttackBonusMultiplier = AttackBonusMultiplier,
                DefenseBonusMultiplier = DefenseBonusMultiplier,
                IsDemonKing = IsDemonKing,
                Moves = new List<MoveDefinition>(Moves)
            };
        }
    }

    [Serializable]
    public sealed class SignpostEntry
    {
        public int RealmId;
        public int IndexInRealm;
        public string Text;
    }

    [Serializable]
    public sealed class DemonKingData
    {
        public int PokemonId;
        public string Name;
        public string Title;
        public ElementType PrimaryType;
        public DemonKingArchetype Archetype;
        public PokemonGender Gender;
        public string CatastropheNoun;
        public string CatastropheSummary;
        public List<string> ThroneOpening = new List<string>();
        public List<string> AttemptTaunts = new List<string>();
        public string DefeatMonologue;
        public string ChronicleTitle;
        public string ChronicleBody;
        public List<SignpostEntry> Signposts = new List<SignpostEntry>();
    }

    [Serializable]
    public sealed class WorldChapterData
    {
        public string Id;
        public string Title;
        public string Body;
    }

    [Serializable]
    public sealed class VnTurnData
    {
        public string Speaker;
        public ComicBubbleStyle BubbleStyle;
        public string Onomatopoeia;
        public string Text;
    }

    [Serializable]
    public sealed class VnSequenceData
    {
        public string SequenceId;
        public string Title;
        public List<VnTurnData> Turns = new List<VnTurnData>();
    }

    [Serializable]
    public sealed class PokemonDialogueEntry
    {
        public int PokemonId;
        public List<VnSequenceData> Sequences = new List<VnSequenceData>();
        public VnSequenceData SeductionSequence;
        public Dictionary<string, string> DemonKingHooks = new Dictionary<string, string>();
        public Dictionary<string, string> BattleBarks = new Dictionary<string, string>();
        public string DefeatTaunt;
    }

    [Serializable]
    public sealed class PlayerDialogueBank
    {
        public List<string> Empathetic = new List<string>();
        public List<string> Cynical = new List<string>();
        public List<string> LoreProbe = new List<string>();
        public List<string> Persuasion = new List<string>();
        public List<string> Deception = new List<string>();
        public List<string> Intimidation = new List<string>();
        public List<string> PhobiaReaction = new List<string>();
        public List<string> SeductionReply = new List<string>();
    }

    [Serializable]
    public sealed class BonusInventory
    {
        public int Plus1Count;
        public int Plus2Count;
        public int Plus5Count;

        public int TotalAvailableBonuses => Plus1Count + Plus2Count + Plus5Count;

        public void Add(BonusTier tier)
        {
            switch (tier)
            {
                case BonusTier.Plus1: Plus1Count++; break;
                case BonusTier.Plus2: Plus2Count++; break;
                case BonusTier.Plus5: Plus5Count++; break;
            }
        }

        public bool TryConsume(BonusTier tier)
        {
            switch (tier)
            {
                case BonusTier.Plus1 when Plus1Count > 0: Plus1Count--; return true;
                case BonusTier.Plus2 when Plus2Count > 0: Plus2Count--; return true;
                case BonusTier.Plus5 when Plus5Count > 0: Plus5Count--; return true;
                default: return false;
            }
        }

        public BonusInventory Clone() => new BonusInventory
        {
            Plus1Count = Plus1Count,
            Plus2Count = Plus2Count,
            Plus5Count = Plus5Count
        };
    }

    [Serializable]
    public sealed class OverworldNodeState
    {
        public string NodeId;
        public RealmId Realm;
        public int IndexInRealm;
        public bool IsBossCastle;
        public bool IsDemonKingThrone;
        public bool IsCleared;
        public PokemonInstance AssignedEncounter;
    }

    [Serializable]
    public sealed class RealmCheckpoint
    {
        public RealmId Realm;
        public int HighestClearedNodeIndex;
        public List<PokemonInstance> RosterSnapshot = new List<PokemonInstance>();
        public List<string> ActiveTeamUidsSnapshot = new List<string>();
        public BonusInventory BonusesSnapshot = new BonusInventory();
        public int DemonKingAttemptsUsedSnapshot;
    }

    [Serializable]
    public sealed class RunState
    {
        public bool HasActiveRun;
        public PhobiaType PlayerPhobia;
        public int DemonKingPokemonId;
        public RealmId CurrentRealm;
        public int CurrentNodeIndex;
        public int DemonKingAttemptsUsed;
        public List<PokemonInstance> Roster = new List<PokemonInstance>();
        public List<string> ActiveTeamUids = new List<string>();
        public BonusInventory Bonuses = new BonusInventory();
        public List<OverworldNodeState> Nodes = new List<OverworldNodeState>();
        public RealmCheckpoint Checkpoint;
    }

    [Serializable]
    public sealed class MetaProgressionData
    {
        public bool ForbiddenChroniclesUnlocked;
        public List<int> DefeatedDemonKingIds = new List<int>();
        public List<string> UnlockedAchievementIds = new List<string>();
        public int TotalRunsCompleted;
        public int TotalBattlesWon;
        public float MusicVolume = 0.75f;
        public float SfxVolume = 0.85f;
    }

    [Serializable]
    public sealed class CombatStrikeResult
    {
        public string AttackerName;
        public string DefenderName;
        public MoveDefinition Move;
        public AttackOutcome Outcome;
        public float TypeEffectiveness;
        public bool PhobiaTriggered;
        public int DamageDealt;
        public int DefenderRemainingHp;
    }

    [Serializable]
    public sealed class DiceRollResult
    {
        public int NaturalRoll;
        public int BonusApplied;
        public int Total;
        public int DifficultyClass;
        public bool Success;
    }
}
