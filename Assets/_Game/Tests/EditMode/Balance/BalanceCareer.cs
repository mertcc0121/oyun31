using System.Collections.Generic;
using LastLantern.Combat.Hero;
using LastLantern.Progression;
using LastLantern.Progression.Meta;

namespace LastLantern.Tests.EditMode.Balance
{
    /// <summary>Bir seferin sonucu: Python modelinin rapor satırıyla aynı alanlar.</summary>
    internal readonly struct BalanceRunResult
    {
        public readonly int Turn;
        public readonly bool Won;
        public readonly float Seconds;

        /// <summary>Seferde kazanılan gold + tur ödülü (Kandil bonusu hariç).</summary>
        public readonly int Gold;
        public readonly int Ore;

        /// <summary>Seferden sonra alınan yükseltme sayısı.</summary>
        public readonly int Bought;

        /// <summary>Kandil Ağacı + kılıç + zırh toplam seviyesi.</summary>
        public readonly int Levels;

        /// <summary>Kandil Ağacı'nın doluluk oranı (0–1).</summary>
        public readonly float TreeFill;

        // Karşılaştırma için sayılanlar.
        public readonly int Mines;
        public readonly int Chests;
        public readonly int Combats;
        public readonly int OreFromMines;
        public readonly int OreFromChests;
        public readonly bool DiedInMine;
        public readonly int MinesLate;
        public readonly float PickPower;

        public BalanceRunResult(int turn, bool won, float seconds, int gold, int ore, int bought, int levels, float treeFill,
            int mines, int chests, int combats, int oreFromMines, int oreFromChests, bool diedInMine,
            int minesLate, float pickPower)
        {
            Turn = turn;
            Won = won;
            Seconds = seconds;
            Gold = gold;
            Ore = ore;
            Bought = bought;
            Levels = levels;
            TreeFill = treeFill;
            Mines = mines;
            Chests = chests;
            Combats = combats;
            OreFromMines = oreFromMines;
            OreFromChests = oreFromChests;
            DiedInMine = diedInMine;
            MinesLate = minesLate;
            PickPower = pickPower;
        }
    }

    /// <summary>
    /// Kariyer: yeni kayıtla art arda seferler. Her seferden sonra sonuç bankaya işlenir (yükseltme
    /// garantisi dahil) ve oyuncu parası yeten en ucuz yükseltmeleri alır. Python: career() + shop().
    /// </summary>
    internal static class BalanceCareer
    {
        private const string SwordKey = "sword";
        private const string ArmorKey = "armor";

        public static List<BalanceRunResult> Play(BalanceAssets assets, BalancePlayer player, HeroCombatConfig combat,
            int seed, int runs, BalanceAssumptions assumptions = BalanceAssumptions.Game)
        {
            // Ardışık tohumlar System.Random'da ilk sayılarda ilişkili çıkabilir; tohum karıştırılır.
            var rng = new System.Random(unchecked((int)(seed * 2654435761u)));
            var save = SaveData.Fresh();
            var log = new List<BalanceRunResult>(runs);

            for (var run = 0; run < runs; run++)
            {
                var stats = HeroStatsBuilder.Build(assets.Combat, assets.Health, assets.Mine, assets.Tree,
                    assets.Equipment, save);
                var simulation = new BalanceRun(assets, player, stats, combat, rng, rng.Next(), assumptions);
                simulation.Play();

                var meta = new MetaProgress(assets.Tree, assets.Equipment, save);
                var bonus = RunWalletModel.TurnBonus(assets.Run.runBonusPerTurn, simulation.Turn);
                if (assumptions == BalanceAssumptions.PythonModel)
                    RunReward.Settle(meta, simulation.Gold, bonus, simulation.Ore, true);   // Python: garanti koşulsuz
                else
                    RunReward.SettleRun(meta, assets.Run, simulation.Gold, simulation.Ore, simulation.Turn, false);
                var bought = Shop(assets, meta);

                var levels = meta.TotalTreeLevels + meta.Level(EquipmentKind.Sword) + meta.Level(EquipmentKind.Armor);
                var treeMax = SkillTreeModel.TotalMaxLevels(assets.Tree);
                log.Add(new BalanceRunResult(simulation.Turn, simulation.Won, simulation.Seconds, simulation.Gold + bonus,
                    simulation.Ore, bought, levels, treeMax > 0 ? (float)meta.TotalTreeLevels / treeMax : 0f,
                    simulation.Mines, simulation.Chests, simulation.Combats, simulation.OreFromMines, simulation.OreFromChests,
                    simulation.DiedInMine, simulation.MinesLate, simulation.PickPower));
            }
            return log;
        }

        /// <summary>
        /// Parası (gold ve ore) yeten en ucuz yükseltme, bitene kadar. Eşit fiyatta adların sırası karar
        /// verir (Python: min(key=(gold, ad)). Düğüm kimlikleri modelindeki gibidir; Demirci "sword" ve "armor".
        /// </summary>
        public static int Shop(BalanceAssets assets, MetaProgress meta)
        {
            var bought = 0;
            while (true)
            {
                var bestCost = 0;
                var bestKey = string.Empty;
                var found = false;

                void Consider(int cost, string key)
                {
                    if (cost > meta.Gold) return;
                    if (found && (cost > bestCost || (cost == bestCost && string.CompareOrdinal(key, bestKey) >= 0))) return;
                    found = true;
                    bestCost = cost;
                    bestKey = key;
                }

                if (assets.Tree != null && assets.Tree.nodes != null)
                {
                    foreach (var node in assets.Tree.nodes)
                    {
                        if (node != null && SkillTreeModel.IsAvailable(assets.Tree, node, meta.Data))
                        {
                            Consider(node.Cost(meta.Level(node.id)), node.id);
                        }
                    }
                }
                foreach (var kind in new[] { EquipmentKind.Sword, EquipmentKind.Armor })
                {
                    if (!meta.IsMaxed(kind) && meta.Ore >= meta.OreCost(kind))
                    {
                        Consider(meta.GoldCost(kind), kind == EquipmentKind.Sword ? SwordKey : ArmorKey);
                    }
                }

                if (!found) return bought;

                var boughtNow = bestKey == SwordKey || bestKey == ArmorKey
                    ? meta.TryBuy(bestKey == SwordKey ? EquipmentKind.Sword : EquipmentKind.Armor)
                    : meta.TryBuy(bestKey);
                if (!boughtNow) throw new System.InvalidOperationException("Alışveriş: seçilen yükseltme alınamadı (" + bestKey + ")");
                bought++;
            }
        }

        /// <summary>Ağacın tamamının gold fiyatı: her düğümün tüm seviyeleri (Python: tree_total).</summary>
        public static long TreeTotalGold(SkillTreeConfig tree)
        {
            long total = 0;
            if (tree == null || tree.nodes == null) return 0;
            foreach (var node in tree.nodes)
            {
                if (node == null) continue;
                for (var level = 0; level < node.maxLevel; level++) total += node.Cost(level);
            }
            return total;
        }
    }
}
