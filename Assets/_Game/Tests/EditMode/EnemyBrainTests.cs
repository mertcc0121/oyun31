using LastLantern.Combat.Enemies;
using LastLantern.Events;
using NUnit.Framework;

namespace LastLantern.Tests.EditMode
{
    public class EnemyBrainTests
    {
        private const float Step = 0.01f;
        private const float InRange = 1f;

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

        private static (EnemyBrain brain, EnemyState state) Make(EnemyConfig config)
        {
            var state = new EnemyState(1, config.maxHealth, config.sparks);
            return (new EnemyBrain(config, state), state);
        }

        /// <returns>Verilen süre içinde atılan vuruş sayısı.</returns>
        private static int Run(EnemyBrain brain, float seconds, float distance)
        {
            var hits = 0;
            for (var t = 0f; t < seconds - Step * 0.5f; t += Step) hits += brain.Tick(Step, distance).Hits;
            return hits;
        }

        [Test]
        public void OutOfRange_MovesTowardHero()
        {
            var (brain, _) = Make(TestConfigs.Leech());
            var intent = brain.Tick(Step, 5f);
            Assert.AreEqual(1, intent.Move);
            Assert.AreEqual(0, intent.Hits);
        }

        [Test]
        public void ClampedToRangeWithFloatError_StillAttacks()
        {
            // Sahnede düşman z = kahramanZ + menzil'e sabitlenir; çıkarma 1,7000001 gibi çıkabilir.
            var golem = TestConfigs.Golem();
            golem.attackRange = 1.7f;
            var heroZ = 52.8f;
            var distance = (heroZ + golem.attackRange) - heroZ;
            var (brain, _) = Make(golem);
            Assert.AreEqual(0, brain.Tick(Step, distance).Move);
            Assert.AreEqual(1, Run(brain, 1f, distance));
        }

        [Test]
        public void Leech_HitsOncePerSecond()
        {
            var (brain, _) = Make(TestConfigs.Leech());
            Assert.AreEqual(5, Run(brain, 5f, InRange));
        }

        [Test]
        public void Wolf_EachAttackIsTwoBites()
        {
            var wolf = TestConfigs.Wolf();
            var (brain, _) = Make(wolf);
            Assert.AreEqual(2, Run(brain, 0.2f, InRange));
            Assert.AreEqual(3f, wolf.DamagePerHit, 0.0001f);
        }

        [Test]
        public void Golem_HitLandsExactlyAfterTelegraph()
        {
            var (brain, _) = Make(TestConfigs.Golem());
            brain.Tick(Step, InRange);
            Assert.IsTrue(brain.IsTelegraphing);
            Assert.AreEqual(0, Run(brain, 0.78f, InRange));
            Assert.AreEqual(1, Run(brain, 0.04f, InRange));
            Assert.IsFalse(brain.IsTelegraphing);
        }

        [Test]
        public void Golem_AttacksEveryTwoSeconds()
        {
            var (brain, _) = Make(TestConfigs.Golem());
            Assert.AreEqual(3, Run(brain, 5f, InRange));
        }

        [Test]
        public void Stun_CancelsTelegraphAndStopsAttacks()
        {
            var (brain, state) = Make(TestConfigs.Golem());
            brain.Tick(Step, InRange);
            Assert.IsTrue(brain.IsTelegraphing);

            state.Stun(1.5f);
            brain.Tick(Step, InRange);
            Assert.IsFalse(brain.IsTelegraphing);
            Assert.AreEqual(0, Run(brain, 1.4f, InRange));
        }

        [Test]
        public void AfterStun_AttackTimerRestarts()
        {
            var leech = TestConfigs.Leech();
            leech.firstAttackDelay = 0.5f;
            var (brain, state) = Make(leech);
            Run(brain, 0.3f, InRange);

            state.Stun(1.5f);
            Assert.AreEqual(0, Run(brain, 1.5f, InRange));
            Assert.AreEqual(0, Run(brain, 0.45f, InRange));
            Assert.AreEqual(1, Run(brain, 0.1f, InRange));
        }
    }
}
