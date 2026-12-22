using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using LastLantern.Combat.Hero;
using LastLantern.Events;
using NUnit.Framework;
using UnityEngine;

namespace LastLantern.Tests.EditMode.Balance
{
    /// <summary>
    /// Kariyerleri çekirdeklerde paralel koşturur. Ayar kopyaları (Unity nesnesi) ana iş parçacığında
    /// oluşturulur; her iş parçacığı kariyer başında havuzdan bir tane alır.
    /// </summary>
    internal sealed class BalanceRunner : IDisposable
    {
        private readonly BalanceAssets _assets;
        private readonly List<HeroCombatConfig> _copies;

        public BalanceRunner()
        {
            _assets = BalanceAssets.Load();
            _copies = new List<HeroCombatConfig>();
            for (var i = 0; i < Math.Max(1, Environment.ProcessorCount); i++) _copies.Add(_assets.CreateCombatCopy());
        }

        public BalanceAssets Assets => _assets;

        /// <returns>Seed başına bir kariyer (index 0 = seed 1).</returns>
        public List<List<BalanceRunResult>> Careers(BalancePlayer player, int seeds, int runs,
            BalanceAssumptions assumptions = BalanceAssumptions.Game)
        {
            var careers = new List<BalanceRunResult>[seeds];
            var pool = new System.Collections.Concurrent.ConcurrentBag<HeroCombatConfig>(_copies);
            var options = new System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = _copies.Count };
            System.Threading.Tasks.Parallel.For(0, seeds, options, seed =>
            {
                if (!pool.TryTake(out var combat)) throw new InvalidOperationException("İş parçacığına ayar kopyası kalmadı");
                try
                {
                    careers[seed] = BalanceCareer.Play(_assets, player, combat, seed + 1, runs, assumptions);
                }
                finally
                {
                    pool.Add(combat);
                }
            });
            return careers.ToList();
        }

        public void Dispose()
        {
            BalanceAssets.DestroyCopies(_copies);
            _copies.Clear();
        }
    }

    /// <summary>
    /// Denge raporu: gerçek asset değerleriyle seferleri oyunun gerçek sınıfları üzerinde oynatır (oyun kipi).
    /// Yeni oyuncu ve becerikli oyuncu profilleriyle 200 seed × 60 sefer; sütunlar Python modelinin raporuyla
    /// aynıdır. Ardından ilk 10 seferin Python modeliyle yan yana karşılaştırması.
    /// Rapor: Logs/balance-report.txt
    /// </summary>
    [Explicit("Denge raporu; elle çalıştırılır: unity command test run --mode editor --include-explicit true --filter BalanceSimulation")]
    public class BalanceSimulation
    {
        private const int Seeds = 200;
        private const string ReportFile = "Logs/balance-report.txt";

        [SetUp]
        public void SetUp()
        {
            EventBus.Clear();   // Modeller EventBus'a yayın yapar; sahne abonesi kalmasın.
        }

        [TearDown]
        public void TearDown()
        {
            EventBus.Clear();
        }

        [Test]
        public void Report_NewAndSkilledPlayer()
        {
            string report;
            List<List<BalanceRunResult>> newCareers;
            List<List<BalanceRunResult>> skilledCareers;
            var runs = BalanceReport.DefaultRuns;
            using (var runner = new BalanceRunner())
            {
                var bossTurn = runner.Assets.Run.bossTurn;
                var treeGold = BalanceCareer.TreeTotalGold(runner.Assets.Tree);
                newCareers = runner.Careers(BalancePlayer.New, Seeds, runs);
                skilledCareers = runner.Careers(BalancePlayer.Skilled, Seeds, runs);
                var newFirstTen = runner.Careers(BalancePlayer.New, PythonReference.Seeds, PythonReference.Runs);
                var skilledFirstTen = runner.Careers(BalancePlayer.Skilled, PythonReference.Seeds, PythonReference.Runs);

                var text = new StringBuilder();
                text.AppendLine("Last Lantern denge simülasyonu (C#, gerçek oyun sınıfları, oyun kipi) · " + DateTime.Now.ToString("yyyy-MM-dd"));
                text.AppendLine(BalanceReport.Format($"[yeni] {Seeds} seed, {runs} sefer", newCareers, runs, bossTurn, treeGold));
                text.AppendLine();
                text.AppendLine(BalanceReport.Format($"[becerikli] {Seeds} seed, {runs} sefer", skilledCareers, runs, bossTurn, treeGold));
                text.AppendLine();
                text.AppendLine($"Oyun kipinin Python modelinden ayrıldığı yer (ilk 10 sefer; oyun kipi {PythonReference.Seeds} seed / Python {PythonReference.Seeds} seed).");
                text.AppendLine("Oyun: Altın Avcısı gold'u iki kez yuvarlar; madenin ardından 1,2 sn sonuç yazısı akar ve damarlar bitince maden biter;");
                text.AppendLine("sandık ibre durdurulunca biter; madende ölen oyuncu kırduğu damarların ore'unu alır.");
                text.AppendLine();
                text.Append(BalanceReport.CompareBrief("[yeni] oyun kipi / Python", newFirstTen, PythonReference.New));
                text.AppendLine();
                text.Append(BalanceReport.CompareBrief("[becerikli] oyun kipi / Python", skilledFirstTen, PythonReference.Skilled));
                report = text.ToString();
            }

            var path = Path.GetFullPath(Path.Combine(Application.dataPath, "..", ReportFile));
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, report);
            Console.WriteLine(report);

            // Sağlamalar: tasarımın temel bekleyişleri.
            Assert.That(BalanceReport.Mean(newCareers, 0, r => r.Turn), Is.InRange(1.5f, 2.5f), "yeni oyuncunun ilk seferi 2. turda biter");
            Assert.That(BalanceReport.Mean(newCareers, 9, r => r.Turn),
                Is.GreaterThan(BalanceReport.Mean(newCareers, 4, r => r.Turn) + 3f), "seferler ilerledikçe daha ileri gidilir");
            Assert.That(BalanceReport.Mean(skilledCareers, 9, r => r.Turn),
                Is.GreaterThan(BalanceReport.Mean(newCareers, 9, r => r.Turn)), "becerikli oyuncu 10. seferde daha ileri gider");
            Assert.That(ReachedBoss(newCareers), Is.GreaterThanOrEqualTo(0.9f), "yeni oyuncuların en az %90'ı 60 seferde boss'a ulaşır");
            Assert.That(ReachedBoss(skilledCareers), Is.GreaterThanOrEqualTo(0.9f), "becerikli oyuncuların en az %90'ı 60 seferde boss'a ulaşır");
            Assert.That(WinRate(newCareers, runs - 1), Is.GreaterThanOrEqualTo(0.9f), "yeni oyuncu 60. seferde büyük ölçüde kazanır");
            Assert.That(WinRate(skilledCareers, runs - 1), Is.GreaterThanOrEqualTo(0.9f), "becerikli oyuncu 60. seferde kazanır");
        }

        private static float ReachedBoss(List<List<BalanceRunResult>> careers)
        {
            var reached = 0;
            foreach (var career in careers)
            {
                if (BalanceReport.FirstBossRun(career, 30) > 0) reached++;
            }
            return (float)reached / careers.Count;
        }

        private static float WinRate(List<List<BalanceRunResult>> careers, int run)
        {
            return BalanceReport.Mean(careers, run, result => result.Won ? 1f : 0f);
        }
    }
}
