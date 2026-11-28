using PokeIsekai.Domain.Models;

namespace PokeIsekai.Domain.Services
{
    public static class BonusLootService
    {
        /// <summary>
        /// Mutually exclusive drop table per victory:
        /// +5 (1%), +2 (5%), +1 (15%), None (79%). Total drop = 21%, Expected = +0.30.
        /// </summary>
        public static BonusTier RollVictoryBonus(IRandomSource rng)
        {
            double r = rng.NextDouble();
            if (r < 0.01) return BonusTier.Plus5;
            if (r < 0.06) return BonusTier.Plus2;
            if (r < 0.21) return BonusTier.Plus1;
            return BonusTier.None;
        }
    }
}
