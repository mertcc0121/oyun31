using LastLantern.Combat.Enemies;
using LastLantern.Events;
using NUnit.Framework;

namespace LastLantern.Tests.EditMode
{
    public class EnemyStateTests
    {
        private const float Tolerance = 0.0001f;
        private int _killed;
        private int _lastSparks;

        [SetUp]
        public void SetUp()
        {
            EventBus.Clear();
            _killed = 0;
            EventBus.Subscribe<EnemyKilled>(e =>
            {
                _killed++;
                _lastSparks = e.Sparks;
            });
        }

        [TearDown]
        public void TearDown()
        {
            EventBus.Clear();
            TestConfigs.DestroyAll();
        }

        [Test]
        public void TakeDamage_ReducesHealth()
        {
            var state = new EnemyState(1, 45f, 3);
            Assert.AreEqual(10f, state.TakeDamage(10f), Tolerance);
            Assert.AreEqual(35f, state.Health, Tolerance);
        }

        [Test]
        public void AutoAttack_KillsLeechInTwoHits()
        {
            var state = new EnemyState(1, 20f, 1);
            state.TakeDamage(10f);
            Assert.IsFalse(state.IsDead);
            state.TakeDamage(10f);
            Assert.IsTrue(state.IsDead);
        }

        [Test]
        public void Overkill_DealsOnlyRemainingHealth()
        {
            var state = new EnemyState(1, 20f, 1);
            Assert.AreEqual(20f, state.TakeDamage(500f), Tolerance);
            Assert.AreEqual(0f, state.Health, Tolerance);
        }

        [Test]
        public void Death_PublishesKilledOnceWithSparks()
        {
            var state = new EnemyState(7, 20f, 3);
            state.TakeDamage(25f);
            state.TakeDamage(10f);
            state.Kill();
            Assert.AreEqual(1, _killed);
            Assert.AreEqual(3, _lastSparks);
        }

        [Test]
        public void ZeroOrNegativeDamage_IsIgnored()
        {
            var state = new EnemyState(1, 20f, 1);
            state.TakeDamage(0f);
            state.TakeDamage(-5f);
            Assert.AreEqual(20f, state.Health, Tolerance);
        }

        [Test]
        public void Stun_LastsExactDuration()
        {
            var state = new EnemyState(1, 20f, 1);
            state.Stun(1.5f);
            state.TickStun(1.4f);
            Assert.IsTrue(state.IsStunned);
            state.TickStun(0.1f);
            Assert.IsFalse(state.IsStunned);
        }

        [Test]
        public void Stun_DoesNotShortenLongerStun()
        {
            var state = new EnemyState(1, 20f, 1);
            state.Stun(1.5f);
            state.Stun(0.5f);
            Assert.AreEqual(1.5f, state.StunRemaining, Tolerance);
        }

        [Test]
        public void DeadEnemy_CannotBeStunned()
        {
            var state = new EnemyState(1, 20f, 1);
            state.Kill();
            state.Stun(1.5f);
            Assert.IsFalse(state.IsStunned);
        }
    }
}
