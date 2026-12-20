using UnityEngine;

namespace LastLantern.Core.Run
{
    /// <summary>Tur numarasından düşman çarpanlarını hesaplar. Saf C#.</summary>
    public static class CombatScaling
    {
        /// <summary>
        /// Ölçekleme seviyesi: 1. tur 0. İlk easyTurns turda easyRate hızında, sonra tur başına 1 artar.
        /// </summary>
        public static float Level(CombatScalingConfig config, int turn)
        {
            var t = Mathf.Max(1, turn);
            var easy = Mathf.Min(t, config.easyTurns) - 1;
            return easy * config.easyRate + Mathf.Max(0, t - config.easyTurns);
        }

        public static float HealthMultiplier(CombatScalingConfig config, int turn)
        {
            return 1f + config.healthPerLevel * Level(config, turn);
        }

        public static float DamageMultiplier(CombatScalingConfig config, int turn)
        {
            return 1f + config.damagePerLevel * Level(config, turn);
        }

        public static float GoldMultiplier(CombatScalingConfig config, int turn)
        {
            return 1f + config.goldPerTurn * (Mathf.Max(1, turn) - 1);
        }

        /// <summary>Taban gold ödülünü tur çarpanıyla yuvarlar.</summary>
        public static int Gold(CombatScalingConfig config, int baseGold, int turn)
        {
            return Mathf.RoundToInt(baseGold * GoldMultiplier(config, turn));
        }

        /// <returns>Turu kapsayan ilk dilimin sırası; dilim yoksa -1.</returns>
        public static int BracketIndex(CombatScalingConfig config, int turn)
        {
            var brackets = config.brackets;
            if (brackets == null || brackets.Length == 0) return -1;
            for (var i = 0; i < brackets.Length; i++)
            {
                if (turn <= brackets[i].lastTurn) return i;
            }
            return brackets.Length - 1;
        }
    }
}
