using LastLantern.Core.Run;
using LastLantern.Events;
using LastLantern.Progression;
using LastLantern.Progression.Meta;
using NUnit.Framework;
using UnityEngine;

namespace LastLantern.Tests.EditMode
{
    /// <summary>
    /// Düşman gold'u doğuştan (RoomDirector) cüzdana (RunWallet) kadar: Altın Avcısı bir kez uygulanır
    /// ve sonuç bir kez yuvarlanır.
    /// </summary>
    public class EnemyGoldTests
    {
        private CombatScalingConfig _scaling;
        private GameObject _walletObject;

        [SetUp]
        public void SetUp()
        {
            EventBus.Clear();
            _scaling = TestConfigs.Scaling();
            _walletObject = new GameObject("RunWallet");
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_walletObject);
            var loadout = RunLoadout.Current;
            RunLoadout.Current = null;
            if (loadout != null)
            {
                // RunLoadout.Release EditMode'da uyarı veren Destroy kullanır.
                Object.DestroyImmediate(loadout.Combat);
                Object.DestroyImmediate(loadout.Health);
                Object.DestroyImmediate(loadout.Chest);
            }
            EventBus.Clear();
            TestConfigs.DestroyAll();
        }

        private static void OwnAltinAvcisi(int level)
        {
            var save = SaveData.Fresh();
            save.SetTreeLevel("altin", level);
            RunLoadout.Current = RunLoadout.Build(TestConfigs.Hero(), TestConfigs.Health(), TestConfigs.Mine(),
                TestConfigs.Chest(), TestConfigs.Tree(), TestConfigs.Equipment(), save);
        }

        private int GoldFromLeech(int turn)
        {
            var leech = TestConfigs.Leech();
            Assert.AreEqual(2, leech.gold, "beklenen değerler taban 2 gold içindir");
            var stats = RoomDirector.StatsFor(_scaling, leech, turn);
            var wallet = _walletObject.AddComponent<RunWallet>();
            wallet.OnEnemyKilled(new EnemyKilled(1, stats.Gold));
            return wallet.Gold;
        }

        // Yorumdaki "çift", ara yuvarlamalı eski sonuçtur.
        [TestCase(1, 1, 2)]    // 2,0 × 1,1 = 2,20
        [TestCase(4, 1, 3)]    // 2,3 × 1,1 = 2,53 (çift: 2)
        [TestCase(5, 1, 3)]    // 2,4 × 1,1 = 2,64 (çift: 2)
        [TestCase(10, 1, 3)]   // 2,9 × 1,1 = 3,19
        [TestCase(13, 1, 4)]   // 3,2 × 1,1 = 3,52 (çift: 3)
        [TestCase(4, 10, 5)]   // 2,3 × 2,0 = 4,60 (çift: 4; çarpan iki kez: 10)
        public void Kill_AppliesAltinAvcisiOnce_AndRoundsOnce(int turn, int level, int expected)
        {
            OwnAltinAvcisi(level);
            Assert.AreEqual(expected, GoldFromLeech(turn));
        }

        [TestCase(1, 2)]
        [TestCase(4, 2)]
        [TestCase(13, 3)]
        public void Kill_WithoutLoadout_GivesTheTurnValue(int turn, int expected)
        {
            Assert.AreEqual(expected, GoldFromLeech(turn));
        }
    }
}
