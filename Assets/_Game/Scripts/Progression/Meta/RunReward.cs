using UnityEngine;

namespace LastLantern.Progression.Meta
{
    /// <summary>Sefer sonucunun bankaya işlenmesi. KandilBonus 0'dan büyükse yükseltme garantisi devreye girmiştir.</summary>
    public readonly struct RunSettlement
    {
        public readonly int RunGold;
        public readonly int TurnBonus;
        public readonly int KandilBonus;
        public readonly int RunOre;
        public readonly int BankGold;
        public readonly int BankOre;

        public RunSettlement(int runGold, int turnBonus, int kandilBonus, int runOre, int bankGold, int bankOre)
        {
            RunGold = runGold;
            TurnBonus = turnBonus;
            KandilBonus = kandilBonus;
            RunOre = runOre;
            BankGold = bankGold;
            BankOre = bankOre;
        }

        public int TotalGold => RunGold + TurnBonus + KandilBonus;
    }

    /// <summary>Sefer sonu ödülü ve yükseltme garantisi. Saf C#. Kaynak: GDD bölüm 8.</summary>
    public static class RunReward
    {
        /// <summary>
        /// Seferde toplananı ve tur ödülünü bankaya ekler, sonra garantiyi uygular: bankadaki gold en ucuz
        /// alınabilir yükseltmeye yetmiyorsa o fiyata tamamlanır. Böylece hiçbir sefer boşa gitmez.
        /// Eklenen fark KandilBonus'tur; sefer sonu panelinde ayrı satır olarak gösterilir.
        /// Ölüm de zafer de aynı hesapla işlenir; gold ve ore kaybolmaz.
        /// </summary>
        public static RunSettlement Settle(MetaProgress meta, int runGold, int turnBonus, int runOre)
        {
            meta.AddGold(Mathf.Max(0, runGold) + Mathf.Max(0, turnBonus));
            meta.AddOre(runOre);

            var kandil = 0;
            var cheapest = meta.CheapestUpgradeGoldCost();
            if (cheapest > meta.Gold)
            {
                kandil = cheapest - meta.Gold;
                meta.AddGold(kandil);
            }

            return new RunSettlement(runGold, turnBonus, kandil, runOre, meta.Gold, meta.Ore);
        }
    }
}
