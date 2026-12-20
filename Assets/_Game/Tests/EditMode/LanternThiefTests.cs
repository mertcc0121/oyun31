using LastLantern.Combat.Enemies;
using LastLantern.Events;
using NUnit.Framework;

namespace LastLantern.Tests.EditMode
{
    public class LanternThiefTests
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

        [Test]
        public void FirstLandedHit_StealsTenAndFlees()
        {
            var thief = TestConfigs.Thief();
            var brain = new EnemyBrain(thief, new EnemyState(1, thief.maxHealth, thief.sparks));
            Assert.AreEqual(10f, brain.NotifyHitLanded());
            Assert.IsTrue(brain.IsFleeing);
            Assert.AreEqual(-1, brain.Tick(Step, 1f).Move);
        }

        [Test]
        public void StealsOnlyOnce()
        {
            var thief = TestConfigs.Thief();
            var brain = new EnemyBrain(thief, new EnemyState(1, thief.maxHealth, thief.sparks));
            brain.NotifyHitLanded();
            Assert.AreEqual(0f, brain.NotifyHitLanded());
        }

        [Test]
        public void KilledWithinFiveSeconds_ReturnsOil()
        {
            var thief = TestConfigs.Thief();
            var state = new EnemyState(1, thief.maxHealth, thief.sparks);
            var brain = new EnemyBrain(thief, state);
            brain.NotifyHitLanded();
            Run(brain, 4.9f);
            state.Kill();
            Assert.AreEqual(10f, brain.OilToReturnOnDeath());
        }

        [Test]
        public void AfterFiveSeconds_EscapesWithOil()
        {
            var thief = TestConfigs.Thief();
            var brain = new EnemyBrain(thief, new EnemyState(1, thief.maxHealth, thief.sparks));
            brain.NotifyHitLanded();
            Run(brain, 4.95f);
            Assert.IsTrue(brain.Tick(0.06f, 1f).Escaped);
            Assert.AreEqual(0f, brain.OilToReturnOnDeath());
        }

        [Test]
        public void KilledBeforeStealing_ReturnsNothing()
        {
            var thief = TestConfigs.Thief();
            var state = new EnemyState(1, thief.maxHealth, thief.sparks);
            var brain = new EnemyBrain(thief, state);
            state.Kill();
            Assert.AreEqual(0f, brain.OilToReturnOnDeath());
        }

        [Test]
        public void NonThief_NeverSteals()
        {
            var leech = TestConfigs.Leech();
            var brain = new EnemyBrain(leech, new EnemyState(1, leech.maxHealth, leech.sparks));
            Assert.AreEqual(0f, brain.NotifyHitLanded());
            Assert.IsFalse(brain.IsFleeing);
        }
    }
}
