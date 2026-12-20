using UnityEngine;

namespace LastLantern.Core.Health
{
    /// <summary>Seferdeki HP iksirleri: en fazla Max taşınır, fazlası kaybolur. Saf C#.</summary>
    public sealed class PotionInventory
    {
        public int Count { get; private set; }
        public int Max { get; }

        public PotionInventory(int max, int starting)
        {
            Max = Mathf.Max(0, max);
            Count = Mathf.Clamp(starting, 0, Max);
        }

        /// <returns>Gerçekte eklenen iksir (sınırı aşan kısım eklenmez).</returns>
        public int Add(int amount)
        {
            if (amount <= 0) return 0;
            var added = Mathf.Min(amount, Max - Count);
            Count += added;
            return added;
        }

        public bool TryUse()
        {
            if (Count <= 0) return false;
            Count--;
            return true;
        }

        /// <summary>Bir iksirin iyileştirdiği HP.</summary>
        public static float HealAmount(float maxHealth, float fraction)
        {
            return Mathf.Max(0f, maxHealth) * Mathf.Clamp01(fraction);
        }
    }
}
