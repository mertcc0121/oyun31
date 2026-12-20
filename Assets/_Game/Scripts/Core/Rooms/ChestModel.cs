using UnityEngine;

namespace LastLantern.Core.Rooms
{
    public enum ChestResult
    {
        Miss,
        Hit,
        Perfect
    }

    public enum ChestRewardKind
    {
        Gold,
        Ore,
        Potion
    }

    /// <summary>Sandığın seed'li içeriği: yeşil bölgenin yeri ve ödül tipi.</summary>
    public readonly struct ChestPlan
    {
        public readonly float ZoneCenter;
        public readonly ChestRewardKind Kind;

        public ChestPlan(float zoneCenter, ChestRewardKind kind)
        {
            ZoneCenter = zoneCenter;
            Kind = kind;
        }
    }

    /// <summary>Sandık mini oyununun mantığı: ibre, sonuç ve ödül. Saf C#.</summary>
    public static class ChestModel
    {
        /// <summary>İbrenin konumu (0–1): yarım periyotta 0'dan 1'e gider, kalan yarıda geri döner.</summary>
        public static float Needle(float elapsed, float period)
        {
            if (period <= 0f) return 0f;
            var phase = Mathf.Repeat(elapsed / period, 1f);
            return phase < 0.5f ? phase * 2f : 2f - phase * 2f;
        }

        public static ChestResult Judge(float needle, float zoneCenter, float greenWidth, float perfectWidth)
        {
            var distance = Mathf.Abs(needle - zoneCenter);
            if (distance <= perfectWidth * 0.5f) return ChestResult.Perfect;
            return distance <= greenWidth * 0.5f ? ChestResult.Hit : ChestResult.Miss;
        }

        public static ChestPlan Plan(ChestConfig config, int runSeed, int turn, int slot)
        {
            var random = new System.Random(Run.RunSeeds.Room(runSeed, turn, slot));
            var half = Mathf.Clamp(config.greenWidth * 0.5f, 0f, 0.5f);
            var center = Mathf.Lerp(half, 1f - half, (float)random.NextDouble());

            var total = config.goldWeight + config.oreWeight + config.potionWeight;
            var roll = random.NextDouble() * (total > 0f ? total : 1f);
            var kind = roll < config.goldWeight ? ChestRewardKind.Gold
                : roll < config.goldWeight + config.oreWeight ? ChestRewardKind.Ore
                : ChestRewardKind.Potion;
            if (total <= 0f) kind = ChestRewardKind.Gold;
            return new ChestPlan(center, kind);
        }

        /// <summary>Sonuca göre verilecek miktar: mükemmel ×çarpan, ıska ×pay (iksir ıskada 0).</summary>
        public static int Reward(ChestConfig config, ChestRewardKind kind, ChestResult result, int turn)
        {
            var t = Mathf.Max(1, turn);
            switch (kind)
            {
                case ChestRewardKind.Gold:
                    return Mathf.RoundToInt((config.goldBase + config.goldPerTurn * t) * Multiplier(config, result));
                case ChestRewardKind.Ore:
                    var ore = config.oreBase + t / Mathf.Max(1, config.oreTurnStep);
                    return Mathf.FloorToInt(ore * Multiplier(config, result) + 1e-4f);
                default:
                    return result == ChestResult.Miss
                        ? 0
                        : Mathf.FloorToInt(config.potionAmount * Multiplier(config, result) + 1e-4f);
            }
        }

        private static float Multiplier(ChestConfig config, ChestResult result)
        {
            switch (result)
            {
                case ChestResult.Perfect: return config.perfectMultiplier;
                case ChestResult.Hit: return 1f;
                default: return config.missShare;
            }
        }
    }
}
