using LastLantern.Core.Run;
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
        /// Yükseltme garantisi yalnızca ciddi bir denemede işler: sefer ölümle ya da zaferle bitmiş olmalı
        /// (yarıda bırakılmamış) ve ulaşılan tur en iyi turun en fazla margin gerisinde olmalı.
        /// En iyi tur yoksa (ilk sefer) tur koşulu aranmaz.
        /// </summary>
        public static bool GuaranteeApplies(int bestTurn, int turn, bool abandoned, int margin)
        {
            return !abandoned && (bestTurn <= 0 || turn >= bestTurn - margin);
        }

        /// <summary>
        /// Seferin tamamını bankaya işler: tur ödülü, garanti kuralı ve en iyi tur. Garanti, bu seferden
        /// önceki en iyi tura göre değerlendirilir.
        /// </summary>
        /// <param name="abandoned">"Seferi bitir" ya da uygulamanın kapanması.</param>
        public static RunSettlement SettleRun(MetaProgress meta, RunConfig config, int runGold, int runOre, int turn, bool abandoned)
        {
            var guarantee = GuaranteeApplies(meta.BestTurn, turn, abandoned, config.guaranteeTurnMargin);
            var bonus = RunWalletModel.TurnBonus(config.runBonusPerTurn, turn);
            var settlement = Settle(meta, runGold, bonus, runOre, guarantee);
            meta.RecordTurn(turn);
            return settlement;
        }

        /// <summary>
        /// Seferde toplananı ve tur ödülünü bankaya ekler; guarantee açıksa bankadaki gold en ucuz
        /// alınabilir yükseltmeye yetmediğinde o fiyata tamamlanır.
        /// Eklenen fark KandilBonus'tur; sefer sonu panelinde ayrı satır olarak gösterilir.
        /// Sefer nasıl biterse bitsin toplanan gold ve ore kaybolmaz.
        /// </summary>
        public static RunSettlement Settle(MetaProgress meta, int runGold, int turnBonus, int runOre, bool guarantee)
        {
            meta.AddGold(Mathf.Max(0, runGold) + Mathf.Max(0, turnBonus));
            meta.AddOre(runOre);

            var kandil = 0;
            var cheapest = meta.CheapestUpgradeGoldCost();
            if (guarantee && cheapest > meta.Gold)
            {
                kandil = cheapest - meta.Gold;
                meta.AddGold(kandil);
            }

            return new RunSettlement(runGold, turnBonus, kandil, runOre, meta.Gold, meta.Ore);
        }
    }
}
