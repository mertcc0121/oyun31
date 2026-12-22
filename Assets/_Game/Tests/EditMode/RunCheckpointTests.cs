using System;
using System.IO;
using LastLantern.Core.Run;
using LastLantern.Events;
using LastLantern.Progression;
using LastLantern.Progression.Meta;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace LastLantern.Tests.EditMode
{
    /// <summary>
    /// Sefer ortası kaydı: uygulama arka plana alınınca ya da kapanınca kazanç, sefer o an ölümle bitmiş gibi
    /// diske yazılır (garanti hariç); oyuncu devam ederse sefer sonunda iki kez sayılmaz.
    /// </summary>
    public class RunCheckpointTests
    {
        private string _path;
        private string _oldOverride;
        private GameObject _object;
        private RunLoadout _loadout;
        private RunWallet _wallet;

        [SetUp]
        public void SetUp()
        {
            EventBus.Clear();
            _oldOverride = SaveService.OverridePath;
            _path = TempPath();
            SaveService.OverridePath = _path;
            _object = new GameObject("RunWallet");
            _wallet = NewRun(50, 1);
        }

        [TearDown]
        public void TearDown()
        {
            UnityEngine.Object.DestroyImmediate(_object);
            ReleaseLoadout();
            SaveService.Delete(_path);
            SaveService.OverridePath = _oldOverride;
            EventBus.Clear();
            TestConfigs.DestroyAll();
        }

        private static string TempPath()
        {
            return Path.Combine(Path.GetTempPath(), "ll_checkpoint_" + Guid.NewGuid().ToString("N") + ".json");
        }

        private RunWallet NewRun(int bankGold, int bankOre)
        {
            ReleaseLoadout();
            var save = SaveData.Fresh();
            save.gold = bankGold;
            save.ore = bankOre;
            SaveService.Save(_path, save);
            _loadout = RunLoadout.Build(TestConfigs.Hero(), TestConfigs.Health(), TestConfigs.Mine(),
                TestConfigs.Chest(), TestConfigs.Tree(), TestConfigs.Equipment(), save);
            RunLoadout.Current = _loadout;

            var wallet = _object.AddComponent<RunWallet>();
            var serialized = new SerializedObject(wallet);
            serialized.FindProperty("config").objectReferenceValue = TestConfigs.Run();
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return wallet;
        }

        private void ReleaseLoadout()
        {
            RunLoadout.Current = null;
            if (_loadout == null) return;
            // RunLoadout.Release EditMode'da uyarı veren Destroy kullanır.
            UnityEngine.Object.DestroyImmediate(_loadout.Combat);
            UnityEngine.Object.DestroyImmediate(_loadout.Health);
            UnityEngine.Object.DestroyImmediate(_loadout.Chest);
            _loadout = null;
        }

        private static void Play(RunWallet wallet, int turn, int gold, int ore)
        {
            wallet.OnTurnStarted(new TurnStarted(turn, 30));
            wallet.OnEnemyKilled(new EnemyKilled(1, gold));
            wallet.OnOreGained(new OreGained(ore));
        }

        private void AssertDisk(int gold, int ore, string message)
        {
            var disk = SaveService.Load(_path);
            Assert.AreEqual(gold, disk.gold, message);
            Assert.AreEqual(ore, disk.ore, message);
        }

        [Test]
        public void Checkpoint_WritesTheRunSoFar_WithTurnBonus()
        {
            Play(_wallet, 5, 12, 3);
            _wallet.OnCheckpointRequested(new RunCheckpointRequested());
            AssertDisk(50 + 12 + 5 * 6, 1 + 3, "banka + sefer + tur ödülü");
        }

        [Test]
        public void Checkpoint_EqualsEndingTheRunAtTheSameMoment()
        {
            Play(_wallet, 7, 33, 4);
            _wallet.OnCheckpointRequested(new RunCheckpointRequested());
            var checkpoint = SaveService.Load(_path);

            _wallet.OnRunEnded(new RunEnded(false, 7, true));
            AssertDisk(checkpoint.gold, checkpoint.ore, "arka plan kaydı = \"Seferi bitir\" kaydı");
        }

        [Test]
        public void ContinuingAfterCheckpoints_CountsEarningsOnce()
        {
            Play(_wallet, 5, 12, 3);
            _wallet.OnCheckpointRequested(new RunCheckpointRequested());
            _wallet.OnCheckpointRequested(new RunCheckpointRequested());
            Assert.AreEqual(50, _loadout.Save.gold, "asıl banka sefer bitene kadar değişmez");

            Play(_wallet, 6, 8, 1);
            _wallet.OnRunEnded(new RunEnded(false, 6));
            AssertDisk(50 + 20 + 6 * 6, 1 + 4, "kazanç bir kez sayılır");
        }

        [Test]
        public void OnlyDeath_AppliesTheUpgradeGuarantee_NotTheCheckpointOrEndRun()
        {
            RunSummary? summary = null;
            EventBus.Subscribe<RunSummary>(e => summary = e);

            NewPoorRun();
            _wallet.OnCheckpointRequested(new RunCheckpointRequested());
            AssertDisk(6, 0, "uygulama kapanınca yalnızca kazanç");
            Assert.AreEqual(1, SaveService.Load(_path).bestTurn, "en iyi tur da kaydedilir");

            _wallet.OnRunEnded(new RunEnded(false, 1, true));
            AssertDisk(6, 0, "\"Seferi bitir\": yalnızca kazanç");
            Assert.AreEqual(0, summary.Value.KandilBonus);
            StringAssert.DoesNotContain("Kandil bonusu", UI.RunEndPanel.Describe(summary.Value));

            // Arka plan kaydından sonra dönüp ölen oyuncu garantiyi yine alır: en iyi tur bellekte hâlâ yok.
            NewPoorRun();
            _wallet.OnCheckpointRequested(new RunCheckpointRequested());
            _wallet.OnRunEnded(new RunEnded(false, 1));
            var disk = SaveService.Load(_path);
            Assert.Greater(disk.gold, 6, "ölünce Kandil bonusu eklenir");
            StringAssert.Contains("Kandil bonusu", UI.RunEndPanel.Describe(summary.Value));
        }

        /// <summary>Boş banka ve ucuz düğümleri alınmış ağaç: 1. turun 6 gold'u hiçbir yükseltmeye yetmez.</summary>
        private void NewPoorRun()
        {
            UnityEngine.Object.DestroyImmediate(_wallet);
            _wallet = NewRun(0, 0);
            foreach (var id in new[] { "beden", "keskin", "cabuk", "altin", "fitil" }) _loadout.Save.SetTreeLevel(id, 3);
            _wallet.OnTurnStarted(new TurnStarted(1, 30));
        }

        [Test]
        public void AfterTheRunEnded_NothingIsWrittenAgain()
        {
            Play(_wallet, 5, 12, 3);
            _wallet.OnRunEnded(new RunEnded(false, 5));
            var spent = SaveService.Load(_path);
            spent.gold = 1;
            SaveService.Save(_path, spent);

            _wallet.OnCheckpointRequested(new RunCheckpointRequested());
            Assert.AreEqual(1, SaveService.Load(_path).gold);
        }

        [Test]
        public void Run_IsSavedToTheFileItStartedFrom()
        {
            Play(_wallet, 5, 12, 3);
            _wallet.OnCheckpointRequested(new RunCheckpointRequested());
            var other = TempPath();
            SaveService.OverridePath = other;

            _wallet.OnRunEnded(new RunEnded(false, 5));

            Assert.IsFalse(File.Exists(other), "testten çıkarken geliştiricinin kaydına yazılmaz");
            AssertDisk(92, 4, "sefer kendi kaydına yazıldı");
        }

        [Test]
        public void EndRun_BanksTheEarnings()
        {
            // "Seferi bitir" HealthModel.Abandon → HeroDied(Abandoned) → RunEnded(Abandoned) yolundan geçer.
            RunSummary? summary = null;
            EventBus.Subscribe<RunSummary>(e => summary = e);
            EventBus.Subscribe<HeroDied>(e => _wallet.OnRunEnded(new RunEnded(false, 4, e.Abandoned)));
            Play(_wallet, 4, 9, 2);

            new Core.Health.HealthModel(40f, 0f).Abandon();

            Assert.IsNotNull(summary);
            Assert.IsFalse(summary.Value.Victory);
            Assert.AreEqual(9 + 24, summary.Value.TotalGold);
            AssertDisk(50 + 9 + 24, 1 + 2, "kazanç bankada");
        }
    }
}
