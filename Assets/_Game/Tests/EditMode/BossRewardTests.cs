using System;
using System.IO;
using LastLantern.Events;
using LastLantern.Progression;
using LastLantern.Progression.Meta;
using LastLantern.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using LastLantern.Core.Run;

namespace LastLantern.Tests.EditMode
{
    /// <summary>
    /// Boss'u yenince zafer ödülü: GDD'deki 150 gold + 10 ore. Gold'a Altın Avcısı uygulanır; ödül
    /// bankaya işlenir ve sefer sonu panelinde ayrı satır olarak görünür.
    /// </summary>
    public class BossRewardTests
    {
        private const int BossGold = 150;
        private const int BossOre = 10;

        private string _path;
        private string _oldOverride;
        private GameObject _walletObject;
        private RunConfig _runConfig;
        private RunLoadout _loadout;
        private RunSummary? _summary;

        [SetUp]
        public void SetUp()
        {
            EventBus.Clear();
            _oldOverride = SaveService.OverridePath;
            _path = Path.Combine(Path.GetTempPath(), "ll_boss_reward_" + Guid.NewGuid().ToString("N") + ".json");
            SaveService.OverridePath = _path;

            _runConfig = TestConfigs.Run();
            var save = SaveData.Fresh();
            save.SetTreeLevel("altin", 1);   // Altın Avcısı 1: gold +%10
            _loadout = RunLoadout.Build(TestConfigs.Hero(), TestConfigs.Health(), TestConfigs.Mine(),
                TestConfigs.Chest(), TestConfigs.Tree(), TestConfigs.Equipment(), save);
            RunLoadout.Current = _loadout;

            _walletObject = new GameObject("RunWallet");
            EventBus.Subscribe<RunSummary>(OnRunSummary);
        }

        [TearDown]
        public void TearDown()
        {
            EventBus.Unsubscribe<RunSummary>(OnRunSummary);
            if (_walletObject != null) UnityEngine.Object.DestroyImmediate(_walletObject);
            RunLoadout.Current = null;
            // RunLoadout.Release EditMode'da uyarı veren Destroy kullanır; kopyalar burada hemen yıkılır.
            if (_loadout != null)
            {
                if (_loadout.Combat != null) UnityEngine.Object.DestroyImmediate(_loadout.Combat);
                if (_loadout.Health != null) UnityEngine.Object.DestroyImmediate(_loadout.Health);
                if (_loadout.Chest != null) UnityEngine.Object.DestroyImmediate(_loadout.Chest);
            }
            SaveService.Delete(_path);
            SaveService.OverridePath = _oldOverride;
            EventBus.Clear();
            TestConfigs.DestroyAll();
        }

        private void OnRunSummary(RunSummary evt)
        {
            _summary = evt;
        }

        private RunWallet NewWallet()
        {
            var wallet = _walletObject.AddComponent<RunWallet>();
            var serialized = new SerializedObject(wallet);
            serialized.FindProperty("config").objectReferenceValue = _runConfig;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return wallet;
        }

        [Test]
        public void BossDefeated_AddsRewardToTheRun_GoldWithAltinAvcisi()
        {
            var wallet = NewWallet();

            wallet.OnBossDefeated(new BossDefeated(BossGold, BossOre));

            Assert.AreEqual(165, wallet.Gold, "150 gold, Altın Avcısı +%10 ile 165");
            Assert.AreEqual(10, wallet.Ore);
        }

        [Test]
        public void BossDefeated_WithoutGoldMultiplier_GivesTheGddValue()
        {
            RunLoadout.Current = null;
            var wallet = NewWallet();

            wallet.OnBossDefeated(new BossDefeated(BossGold, BossOre));

            Assert.AreEqual(BossGold, wallet.Gold);
            Assert.AreEqual(BossOre, wallet.Ore);
        }

        [Test]
        public void Victory_SummaryCarriesTheBossReward_AndBanksEverything()
        {
            var wallet = NewWallet();
            wallet.OnBossDefeated(new BossDefeated(BossGold, BossOre));

            wallet.OnRunEnded(new RunEnded(true, 30));

            Assert.IsNotNull(_summary, "RunSummary yayınlandı");
            Assert.IsTrue(_summary.Value.Victory);
            Assert.AreEqual(30, _summary.Value.Turn);
            Assert.AreEqual(165, _summary.Value.BossGold);
            Assert.AreEqual(10, _summary.Value.BossOre);
            Assert.AreEqual(165, _summary.Value.RunGold, "boss gold'u sefer gold'u içinde");
            Assert.AreEqual(180, _summary.Value.TurnBonus, "30 tur × 6 gold");
            Assert.AreEqual(345, _summary.Value.TotalGold);
            Assert.AreEqual(10, _summary.Value.Ore);

            Assert.IsTrue(File.Exists(_path), "sefer sonu kaydı diske yazıldı");
            var bank = SaveService.Load(_path);
            Assert.AreEqual(345, bank.gold, "boss ödülü ve tur ödülü bankada");
            Assert.AreEqual(10, bank.ore, "boss ore'u bankada");
        }

        [Test]
        public void Defeat_SummaryHasNoBossReward()
        {
            var wallet = NewWallet();

            wallet.OnRunEnded(new RunEnded(false, 12));

            Assert.IsNotNull(_summary);
            Assert.AreEqual(0, _summary.Value.BossGold);
            Assert.AreEqual(0, _summary.Value.BossOre);
            StringAssert.DoesNotContain("Boss ödülü", RunEndPanel.Describe(_summary.Value));
        }

        [Test]
        public void EndPanel_ShowsTheBossRewardAsItsOwnLine()
        {
            var text = RunEndPanel.Describe(new RunSummary(true, 30, 315, 180, 0, 14, 165, 10));

            StringAssert.Contains("Boss ödülü  +165 gold, +10 ore", text);
            StringAssert.Contains("Toplam gold  495", text);
            StringAssert.Contains("Ore  14", text);
        }

        [Test]
        public void RewardArrivingAfterTheRunEnded_IsIgnored()
        {
            var wallet = NewWallet();
            wallet.OnRunEnded(new RunEnded(false, 12));
            var summary = _summary;
            var goldAfterRun = wallet.Gold;   // tur ödülü (72) sefer biterken eklenmiş olur

            wallet.OnBossDefeated(new BossDefeated(BossGold, BossOre));

            Assert.AreEqual(goldAfterRun, wallet.Gold, "sefer bittikten sonra boss gold'u eklenmez");
            Assert.AreEqual(0, wallet.Ore, "sefer bittikten sonra boss ore'u eklenmez");
            Assert.AreEqual(summary, _summary, "özet yeniden yayınlanmaz");
        }
    }
}
