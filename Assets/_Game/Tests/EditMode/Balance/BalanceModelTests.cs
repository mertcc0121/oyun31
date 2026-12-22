using System.Collections.Generic;
using System.Globalization;
using System.IO;
using LastLantern.Events;
using NUnit.Framework;
using UnityEngine;

namespace LastLantern.Tests.EditMode.Balance
{
    /// <summary>
    /// C# denge simülasyonunun Python modeliyle (tools/sim/roguelite_sim.py) uyuşması: ilk 10 seferde
    /// ulaşılan tur, gold ve ore ortalamaları ±%15 içinde. İki model ayrı yazılmıştır; bu test oyunun
    /// sayıları değiştiğinde modelden uzaklaştığını gösterir. Karşılaştırma aynı akış varsayımlarıyla
    /// yapılır (BalanceAssumptions.PythonModel); oyundaki gerçek akışın farkı BalanceSimulation raporunda.
    /// </summary>
    public class BalanceModelTests
    {
        private const float RelativeTolerance = 0.15f;

        /// <summary>Küçük ortalamalar için ek pay (ör. 2. seferde 0,4 ore).</summary>
        private const float AbsoluteTolerance = 0.10f;

        private const string ReportFolder = "Logs";

        [SetUp]
        public void SetUp()
        {
            EventBus.Clear();
        }

        [TearDown]
        public void TearDown()
        {
            EventBus.Clear();
        }

        [Test]
        public void NewPlayer_FirstTenRuns_MatchThePythonModel()
        {
            AssertAgrees(BalancePlayer.New);
        }

        [Test]
        public void SkilledPlayer_FirstTenRuns_MatchThePythonModel()
        {
            AssertAgrees(BalancePlayer.Skilled);
        }

        private static void AssertAgrees(BalancePlayer player)
        {
            var reference = PythonReference.For(player);
            List<List<BalanceRunResult>> careers;
            using (var runner = new BalanceRunner())
            {
                careers = runner.Careers(player, PythonReference.Seeds, PythonReference.Runs, BalanceAssumptions.PythonModel);
            }

            var mismatches = new List<string>();
            var names = new[] { "tur", "gold", "ore" };
            for (var run = 0; run < PythonReference.Runs; run++)
            {
                var simulation = BalanceReport.Core(careers, run);
                for (var metric = 0; metric < names.Length; metric++)
                {
                    var expected = reference[run][metric];
                    var allowed = expected * RelativeTolerance + AbsoluteTolerance;
                    if (Mathf.Abs(simulation[metric] - expected) <= allowed) continue;
                    mismatches.Add(string.Format(CultureInfo.InvariantCulture, "{0}. sefer {1}: C# {2:0.00}, Python {3:0.00} (sınır ±{4:0.00})",
                        run + 1, names[metric], simulation[metric], expected, allowed));
                }
            }

            var folder = Path.GetFullPath(Path.Combine(Application.dataPath, "..", ReportFolder));
            Directory.CreateDirectory(folder);
            var table = BalanceReport.CompareDetailed(
                string.Format(CultureInfo.InvariantCulture, "[{0}] {1} seed, ilk {2} sefer · C# (Python varsayımları) / Python",
                    player.Name, PythonReference.Seeds, PythonReference.Runs),
                careers, reference);
            File.WriteAllText(Path.Combine(folder, "balance-vs-python-" + player.Name + ".txt"), table);

            Assert.That(mismatches, Is.Empty,
                player.Name + ": C# simülasyonu Python modelinden ±%15'ten fazla uzaklaştı (karşılaştırma: Logs/balance-vs-python-"
                + player.Name + ".txt)\n" + string.Join("\n", mismatches));
        }
    }
}
