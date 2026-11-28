namespace PokeIsekai.Domain.Models
{
    public enum ElementType
    {
        None = 0,
        Normal,
        Fire,
        Water,
        Grass,
        Electric,
        Ice,
        Fighting,
        Poison,
        Ground,
        Flying,
        Psychic,
        Bug,
        Rock,
        Ghost,
        Dragon,
        Dark,
        Steel,
        Fairy
    }

    public enum PhobiaType
    {
        Darkness = 0,
        Insects = 1,
        Death = 2
    }

    public enum PokemonGender
    {
        Male = 0,
        Female = 1,
        Genderless = 2
    }

    public enum GenderRule
    {
        MaleOrFemale5050 = 0,
        FixedMale = 1,
        FixedFemale = 2,
        Genderless = 3
    }

    public enum RecruitmentMethod
    {
        Starter = 0,
        Persuasion = 1,
        Deception = 2,
        Intimidation = 3,
        CombatVictory = 4
    }

    public enum SocialActionType
    {
        Persuasion = 0,
        Deception = 1,
        Intimidation = 2
    }

    public enum AttackOutcome
    {
        Miss = 0,
        Graze = 1,
        NormalHit = 2,
        CriticalMax = 3
    }

    public enum BonusTier
    {
        None = 0,
        Plus1 = 1,
        Plus2 = 2,
        Plus5 = 5
    }

    public enum DemonKingArchetype
    {
        Yandere = 0,
        CruelMotherlessTyrant = 1,
        ColdSociopath = 2
    }

    public enum ComicBubbleStyle
    {
        Standard = 0,
        Jagged = 1,
        Wavy = 2,
        CaptionBox = 3
    }

    public enum RealmId
    {
        HiddenDepths = 0,     // Reino Escondido en las Profundidades
        WitheredForest = 1,   // Bosque de los Susurros Marchitos
        SilentFrost = 2,      // Paramo de Escarcha Silenciosa
        ObsidianCitadel = 3   // Ciudadela de Ceniza y Obsidiana
    }

    public enum PostDefeatResolution
    {
        Escaped = 0,
        TotalGameOver = 1,
        RealmCheckpointReset = 2
    }
}
