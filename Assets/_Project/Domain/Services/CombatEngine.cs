using System;
using PokeIsekai.Domain.Models;

namespace PokeIsekai.Domain.Services
{
    public static class CombatEngine
    {
        /// <summary>
        /// Mutually exclusive Baldur's Gate outcome table:
        /// 10% Miss (0%), 20% Graze (45%), 60% Normal (100%), 10% Critical (145%).
        /// </summary>
        public static AttackOutcome RollAttackOutcome(IRandomSource rng)
        {
            double r = rng.NextDouble();
            if (r < 0.10) return AttackOutcome.Miss;
            if (r < 0.30) return AttackOutcome.Graze;
            if (r < 0.90) return AttackOutcome.NormalHit;
            return AttackOutcome.CriticalMax;
        }

        public static float GetOutcomeMultiplier(AttackOutcome outcome)
        {
            return outcome switch
            {
                AttackOutcome.Miss => 0f,
                AttackOutcome.Graze => 0.45f,
                AttackOutcome.NormalHit => 1.00f,
                AttackOutcome.CriticalMax => 1.45f,
                _ => 1.00f
            };
        }

        public static CombatStrikeResult ExecuteStrike(
            PokemonInstance attacker,
            PokemonInstance defender,
            MoveDefinition move,
            PhobiaType? defenderPlayerPhobia,
            IRandomSource rng)
        {
            AttackOutcome outcome = RollAttackOutcome(rng);
            float typeEff = TypeChart.GetEffectiveness(move.Type, defender.PrimaryType, defender.SecondaryType);
            bool phobiaTriggered = defenderPlayerPhobia.HasValue &&
                                   PhobiaRules.IsTriggeredByAttacker(defenderPlayerPhobia.Value, attacker, move.Type);
            float phobiaMult = phobiaTriggered ? PhobiaRules.PhobiaDamageMultiplier : 1f;

            int damage = 0;
            if (outcome != AttackOutcome.Miss && typeEff > 0f)
            {
                float stab = (attacker.PrimaryType == move.Type || attacker.SecondaryType == move.Type) ? 1.25f : 1.0f;
                float atkDefRatio = Math.Max(0.25f, (float)attacker.EffectiveAttack / Math.Max(1, defender.EffectiveDefense));
                float rawBase = (0.44f * move.Power * atkDefRatio + 4f) * stab * typeEff * phobiaMult;
                float outMult = GetOutcomeMultiplier(outcome);
                damage = Math.Max(1, (int)Math.Round(rawBase * outMult));
            }

            defender.CurrentHp = Math.Max(0, defender.CurrentHp - damage);

            return new CombatStrikeResult
            {
                AttackerName = attacker.Name,
                DefenderName = defender.Name,
                Move = move,
                Outcome = outcome,
                TypeEffectiveness = typeEff,
                PhobiaTriggered = phobiaTriggered,
                DamageDealt = damage,
                DefenderRemainingHp = defender.CurrentHp
            };
        }

        public static MoveDefinition ChooseBestAiMove(PokemonInstance ai, PokemonInstance target, IRandomSource rng)
        {
            if (ai.Moves == null || ai.Moves.Count == 0)
            {
                return new MoveDefinition { Id = "struggle", Name = "Embiste Desesperado", Type = ai.PrimaryType, Power = 50, Accuracy = 100 };
            }

            MoveDefinition best = ai.Moves[0];
            float bestScore = -1f;
            foreach (var m in ai.Moves)
            {
                float eff = TypeChart.GetEffectiveness(m.Type, target.PrimaryType, target.SecondaryType);
                float stab = (m.Type == ai.PrimaryType || m.Type == ai.SecondaryType) ? 1.25f : 1f;
                float score = m.Power * eff * stab * (0.9f + (float)rng.NextDouble() * 0.2f);
                if (score > bestScore)
                {
                    bestScore = score;
                    best = m;
                }
            }
            return best;
        }
    }
}
