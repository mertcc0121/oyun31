using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace LastLantern.Tests.EditMode.Balance
{
    /// <summary>
    /// Simülasyon raporu: Python modelinin report.py'siyle aynı sütunlar ve özet satırları
    /// (sefer | ort tur | hedef | süre | gold | ore | alınan | seviye | takılma | kazanan).
    /// </summary>
    internal static class BalanceReport
    {
        public const int DefaultRuns = 60;

        /// <summary>GDD'nin hedeflediği ortalama tur: ilk 10 seferde sefer + 1, sonra sefer başına yarım tur.</summary>
        public static float Target(int run)
        {
            return run <= 10 ? run + 1 : 11 + (run - 10) / 2f;
        }

        /// <returns>Boss'a ilk ulaşılan sefer (1'den başlar); ulaşılmadıysa 0.</returns>
        public static int FirstBossRun(List<BalanceRunResult> log, int bossTurn)
        {
            for (var i = 0; i < log.Count; i++)
            {
                if (log[i].Turn == bossTurn) return i + 1;
            }
            return 0;
        }

        public static string Format(string title, IReadOnlyList<List<BalanceRunResult>> careers, int runs, int bossTurn,
            long treeGold)
        {
            var sb = new StringBuilder();
            sb.AppendLine(title);
            sb.AppendLine("sefer | ort tur | hedef | süre sn | gold | ore | alınan (min) | ağaç+ekipman sv | takılma% | kazanan%");

            var count = careers.Count;
            var totalSeconds = 0f;
            var firstBoss = new int[count];
            for (var c = 0; c < count; c++) firstBoss[c] = FirstBossRun(careers[c], bossTurn);

            for (var r = 0; r < runs; r++)
            {
                double turn = 0, seconds = 0, gold = 0, ore = 0, bought = 0, levels = 0;
                var minBought = int.MaxValue;
                var stalled = 0;
                var won = 0;
                foreach (var log in careers)
                {
                    var x = log[r];
                    turn += x.Turn;
                    seconds += x.Seconds;
                    gold += x.Gold;
                    ore += x.Ore;
                    bought += x.Bought;
                    levels += x.Levels;
                    if (x.Bought < minBought) minBought = x.Bought;
                    if (x.Won) won++;
                    // Takılma: son üç sefer aynı turda bitmiş (boss hariç).
                    if (r >= 2 && x.Turn == log[r - 1].Turn && x.Turn == log[r - 2].Turn && x.Turn < bossTurn) stalled++;
                }

                totalSeconds += (float)(seconds / count);
                var stallPercent = 100.0 * stalled / count;
                sb.AppendLine(string.Format(CultureInfo.InvariantCulture,
                    "{0,5} | {1,6:0.0} | {2,5:0.0} | {3,6:0} | {4,5:0} | {5,4:0.0} | {6,5:0.0} (min {7}) | {8,5:0.0} | {9,4:0} | {10,3:0}{11}",
                    r + 1, turn / count, Target(r + 1), seconds / count, gold / count, ore / count, bought / count, minBought,
                    levels / count, stallPercent, 100.0 * won / count, stallPercent > 25.0 ? " ◄ takılma" : ""));
            }

            var firstTurn = 0.0;
            var diedOnFirst = 0;
            foreach (var log in careers)
            {
                firstTurn += log[0].Turn;
                if (log[0].Turn == 1) diedOnFirst++;
            }
            sb.AppendLine(string.Format(CultureInfo.InvariantCulture, "İlk sefer: ort {0:0.00}. tur, 1. turda ölen %{1:0}",
                firstTurn / count, 100.0 * diedOnFirst / count));

            var reached = new List<int>();
            for (var c = 0; c < count; c++)
            {
                if (firstBoss[c] > 0) reached.Add(firstBoss[c]);
            }

            if (reached.Count == 0)
            {
                sb.AppendLine("Boss'a ulaşan yok");
            }
            else
            {
                reached.Sort();
                double bossSeconds = 0;
                var fillSum = 0f;
                var fillMax = 0f;
                for (var c = 0; c < count; c++)
                {
                    var at = firstBoss[c];
                    if (at <= 0) continue;
                    for (var r = 0; r < at; r++) bossSeconds += careers[c][r].Seconds;
                    var fill = careers[c][at - 1].TreeFill;
                    fillSum += fill;
                    if (fill > fillMax) fillMax = fill;
                }

                sb.AppendLine(string.Format(CultureInfo.InvariantCulture,
                    "Boss'a ilk ulaşma: ort {0:0.0}. sefer, medyan {1}, ulaşamayan {2}/{3}",
                    (double)Sum(reached) / reached.Count, reached[reached.Count / 2], count - reached.Count, count));
                sb.AppendLine(string.Format(CultureInfo.InvariantCulture,
                    "Boss'a kadar oyun süresi: ort {0:0.00} saat (sefer süreleri toplamı)", bossSeconds / reached.Count / 3600.0));
                sb.AppendLine(string.Format(CultureInfo.InvariantCulture,
                    "Boss'a ilk ulaşınca Kandil Ağacı doluluğu: ort %{0:0}, en yüksek %{1:0}",
                    100.0 * fillSum / reached.Count, 100.0 * fillMax));
            }

            sb.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0} sefer toplam süre: {1:0.00} saat · Ağacın tamamı {2} gold",
                runs, totalSeconds / 3600f, treeGold));
            return sb.ToString();
        }

        public static float Mean(IReadOnlyList<List<BalanceRunResult>> careers, int run,
            System.Func<BalanceRunResult, float> value)
        {
            var total = 0f;
            foreach (var career in careers) total += value(career[run]);
            return total / careers.Count;
        }

        /// <summary>Bir seferin üç temel ölçüsü: ulaşılan tur, gold, ore.</summary>
        public static float[] Core(IReadOnlyList<List<BalanceRunResult>> careers, int run)
        {
            return new[]
            {
                Mean(careers, run, result => result.Turn),
                Mean(careers, run, result => result.Gold),
                Mean(careers, run, result => result.Ore),
            };
        }

        /// <summary>İlk seferlerde oyun kipinin Python modelinden ayrıldığı yer: tur, gold, ore.</summary>
        public static string CompareBrief(string title, IReadOnlyList<List<BalanceRunResult>> careers, float[][] reference)
        {
            var sb = new StringBuilder();
            sb.AppendLine(title);
            sb.AppendLine("sefer | tur oyun / Python | gold oyun / Python | ore oyun / Python");
            for (var run = 0; run < reference.Length; run++)
            {
                var simulation = Core(careers, run);
                sb.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0,5} | {1,5:0.00} / {2,5:0.00} | {3,6:0.0} / {4,6:0.0} | {5,5:0.00} / {6,5:0.00}",
                    run + 1, simulation[0], reference[run][0], simulation[1], reference[run][1], simulation[2], reference[run][2]));
            }
            return sb.ToString();
        }

        /// <summary>
        /// Uyuşma testinin ayrıntılı karşılaştırması: tur, gold, ore ve farkın kaynağını aramak için maden ve
        /// sandık sayaçları. Reference satırları PythonReference'daki sıradadır.
        /// </summary>
        public static string CompareDetailed(string title, IReadOnlyList<List<BalanceRunResult>> careers, float[][] reference)
        {
            var sb = new StringBuilder();
            sb.AppendLine(title);
            sb.AppendLine("sefer | tur sim / py | gold sim / py | ore sim / py | maden sim / py | sandık sim / py | maden ore sim / py | sandık ore sim / py | madende ölüm% | geç maden sim / py | kazma sim / py");
            for (var run = 0; run < reference.Length; run++)
            {
                var core = Core(careers, run);
                sb.AppendLine(string.Format(CultureInfo.InvariantCulture,
                    "{0,5} | {1,5:0.00} / {2,5:0.00} | {3,6:0.0} / {4,6:0.0} | {5,5:0.00} / {6,5:0.00} | {7,5:0.00} / {8,5:0.00} | {9,5:0.00} / {10,5:0.00} | {11,5:0.00} / {12,5:0.00} | {13,5:0.00} / {14,5:0.00} | {15,3:0} | {16,5:0.00} / {17,5:0.00} | {18,4:0.00} / {19,4:0.00}",
                    run + 1, core[0], reference[run][0], core[1], reference[run][1], core[2], reference[run][2],
                    Mean(careers, run, result => result.Mines), reference[run][3],
                    Mean(careers, run, result => result.Chests), reference[run][4],
                    Mean(careers, run, result => result.OreFromMines), reference[run][5],
                    Mean(careers, run, result => result.OreFromChests), reference[run][6],
                    100f * Mean(careers, run, result => result.DiedInMine ? 1f : 0f),
                    Mean(careers, run, result => result.MinesLate), reference[run][7],
                    Mean(careers, run, result => result.PickPower), reference[run][8]));
            }
            return sb.ToString();
        }

        private static int Sum(List<int> values)
        {
            var total = 0;
            foreach (var value in values) total += value;
            return total;
        }
    }
}
