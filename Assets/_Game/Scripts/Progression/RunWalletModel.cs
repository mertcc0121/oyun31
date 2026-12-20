using UnityEngine;

namespace LastLantern.Progression
{
    /// <summary>Seferde toplanan gold. Ölünce de korunur (1.3c'de bankaya eklenir). Saf C#.</summary>
    public sealed class RunWalletModel
    {
        public int Gold { get; private set; }

        public void Add(int amount)
        {
            if (amount > 0) Gold += amount;
        }

        /// <summary>Sefer gold'unun bir oranını çalar (aşağı yuvarlanır).</summary>
        /// <returns>Çalınan miktar.</returns>
        public int Steal(float fraction)
        {
            var amount = Mathf.Clamp(Mathf.FloorToInt(Gold * Mathf.Clamp01(fraction)), 0, Gold);
            Gold -= amount;
            return amount;
        }
    }
}
