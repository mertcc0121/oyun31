using UnityEngine;

namespace LastLantern.Progression
{
    /// <summary>Seferde toplanan gold ve ore. Ölünce de korunur (1.3c'de bankaya eklenir). Saf C#.</summary>
    public sealed class RunWalletModel
    {
        public int Gold { get; private set; }
        public int Ore { get; private set; }

        public void Add(int amount)
        {
            if (amount > 0) Gold += amount;
        }

        public void AddOre(int amount)
        {
            if (amount > 0) Ore += amount;
        }

        /// <summary>Sefer gold'unun bir oranını çalar (aşağı yuvarlanır).</summary>
        /// <returns>Çalınan miktar.</returns>
        public int Steal(float fraction)
        {
            var amount = Mathf.Clamp(Mathf.FloorToInt(Gold * Mathf.Clamp01(fraction)), 0, Gold);
            Gold -= amount;
            return amount;
        }

        /// <summary>Sefer sonu ödülü: ulaşılan tur başına sabit gold. Ölünce de verilir.</summary>
        public static int TurnBonus(int bonusPerTurn, int turn)
        {
            return Mathf.Max(0, bonusPerTurn) * Mathf.Max(0, turn);
        }
    }
}
