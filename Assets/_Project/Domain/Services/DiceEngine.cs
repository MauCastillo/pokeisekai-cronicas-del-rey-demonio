using System;
using PokeIsekai.Domain.Models;

namespace PokeIsekai.Domain.Services
{
    public static class DiceEngine
    {
        public static int GetRecruitmentDifficultyClass(int evolutionStage, int trustDelta = 0)
        {
            int clampedTrust = Math.Clamp(trustDelta, -1, 1);
            return evolutionStage switch
            {
                <= 1 => Math.Clamp(9 - clampedTrust, 8, 10),
                2 => Math.Clamp(14 - clampedTrust, 13, 15),
                _ => Math.Clamp(18 - clampedTrust, 17, 19)
            };
        }

        public static int GetEscapeDifficultyClass(RealmId realm)
        {
            return realm switch
            {
                RealmId.HiddenDepths => 5,   // Exact DC 5 in Realm 1
                RealmId.WitheredForest => 8,
                RealmId.SilentFrost => 11,
                RealmId.ObsidianCitadel => 14,
                _ => 5
            };
        }

        public static DiceRollResult RollD20(int difficultyClass, int bonusApplied, IRandomSource rng)
        {
            int natural = rng.NextInt(1, 21); // [1, 20]
            int total = natural + bonusApplied;
            return new DiceRollResult
            {
                NaturalRoll = natural,
                BonusApplied = bonusApplied,
                Total = total,
                DifficultyClass = difficultyClass,
                Success = total >= difficultyClass
            };
        }
    }
}
