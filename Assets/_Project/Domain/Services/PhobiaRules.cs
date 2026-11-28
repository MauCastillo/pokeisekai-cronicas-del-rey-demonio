using PokeIsekai.Domain.Models;

namespace PokeIsekai.Domain.Services
{
    public static class PhobiaRules
    {
        public const float PhobiaDamageMultiplier = 1.10f;

        public static bool IsTypeMatchingPhobia(PhobiaType phobia, ElementType type)
        {
            return phobia switch
            {
                PhobiaType.Darkness => type == ElementType.Dark || type == ElementType.Ghost,
                PhobiaType.Insects => type == ElementType.Bug,
                PhobiaType.Death => type == ElementType.Ghost || type == ElementType.Poison || type == ElementType.Dark,
                _ => false
            };
        }

        public static bool IsTriggeredByAttacker(PhobiaType phobia, PokemonInstance attacker, ElementType moveType)
        {
            if (attacker == null) return false;
            return IsTypeMatchingPhobia(phobia, moveType) ||
                   IsTypeMatchingPhobia(phobia, attacker.PrimaryType) ||
                   IsTypeMatchingPhobia(phobia, attacker.SecondaryType);
        }

        public static float GetDamageMultiplier(PhobiaType phobia, PokemonInstance attacker, ElementType moveType)
        {
            return IsTriggeredByAttacker(phobia, attacker, moveType) ? PhobiaDamageMultiplier : 1f;
        }
    }
}
