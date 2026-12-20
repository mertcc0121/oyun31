using LastLantern.Combat.Enemies;
using LastLantern.Events;
using LastLantern.Progression;
using NUnit.Framework;

namespace LastLantern.Tests.EditMode
{
    /// <summary>Fener Hırsızı: sefer gold'unun %20'sini çalar, kaçar; 5 sn içinde ölürse geri verir.</summary>
    public class GoldThiefTests
    {
        private const float Step = 0.01f;

        [SetUp]
        public void SetUp()
        {
            EventBus.Clear();
        }

        [TearDown]
        public void TearDown()
        {
            EventBus.Clear();
            TestConfigs.DestroyAll();
        }

        private static void Run(EnemyBrain brain, float seconds)
        {
            for (var t = 0f; t < seconds - Step * 0.5f; t += Step) brain.Tick(Step, 1f);
        }

        private static EnemyBrain NewThief(out EnemyConfig config)
        {
            config = TestConfigs.Thief();
            return new EnemyBrain(config, new EnemyState(1, config.maxHealth, config.gold));
        }

        [Test]
        public void Wallet_StealsTwentyPercentRoundedDown()
        {
            var wallet = new RunWalletModel();
            wallet.Add(57);
            Assert.AreEqual(11, wallet.Steal(0.2f));
            Assert.AreEqual(46, wallet.Gold);
        }

        [Test]
        public void Wallet_EmptyPurse_StealsNothing()
        {
            var wallet = new RunWalletModel();
            Assert.AreEqual(0, wallet.Steal(0.2f));
            Assert.AreEqual(0, wallet.Gold);
        }

        [Test]
        public void FirstLandedHit_StartsFleeOnce()
        {
            var brain = NewThief(out _);
            Assert.IsTrue(brain.NotifyHitLanded());
            Assert.IsTrue(brain.IsFleeing);
            Assert.IsFalse(brain.NotifyHitLanded());
        }

        [Test]
        public void KilledWithinFiveSeconds_ReturnsStolenGold()
        {
            var brain = NewThief(out _);
            brain.NotifyHitLanded();
            brain.SetStolenGold(11);
            Run(brain, 4.9f);
            Assert.AreEqual(11, brain.GoldToReturnOnDeath());
        }

        [Test]
        public void AfterFiveSeconds_EscapesWithGold()
        {
            var brain = NewThief(out _);
            brain.NotifyHitLanded();
            brain.SetStolenGold(11);
            Run(brain, 5f);
            Assert.AreEqual(0, brain.GoldToReturnOnDeath());
        }

        [Test]
        public void KilledBeforeStealing_ReturnsNothing()
        {
            var brain = NewThief(out _);
            Assert.AreEqual(0, brain.GoldToReturnOnDeath());
        }

        [Test]
        public void NonThief_NeverSteals()
        {
            var leech = TestConfigs.Leech();
            var brain = new EnemyBrain(leech, new EnemyState(1, leech.maxHealth, leech.gold));
            Assert.IsFalse(brain.NotifyHitLanded());
        }
    }
}
