using LastLantern.Core.Health;
using LastLantern.Events;
using NUnit.Framework;

namespace LastLantern.Tests.EditMode
{
    public class HealthModelTests
    {
        private const float Tolerance = 0.0001f;
        private int _died;
        private HeroHealthChanged _last;

        [SetUp]
        public void SetUp()
        {
            EventBus.Clear();
            _died = 0;
            EventBus.Subscribe<HeroDied>(_ => _died++);
            EventBus.Subscribe<HeroHealthChanged>(e => _last = e);
        }

        [TearDown]
        public void TearDown()
        {
            EventBus.Clear();
        }

        [Test]
        public void StartsFull()
        {
            var hp = new HealthModel(120f, 0f);
            Assert.AreEqual(120f, hp.Current, Tolerance);
        }

        [Test]
        public void Damage_ReducedByArmor()
        {
            var hp = new HealthModel(120f, 0.25f);
            Assert.AreEqual(15f, hp.TakeDamage(20f), Tolerance);
            Assert.AreEqual(105f, hp.Current, Tolerance);
            Assert.AreEqual(105f, _last.Current, Tolerance);
        }

        [Test]
        public void Heal_DoesNotExceedMax()
        {
            var hp = new HealthModel(120f, 0f);
            hp.TakeDamage(30f);
            Assert.AreEqual(30f, hp.Heal(50f), Tolerance);
            Assert.AreEqual(120f, hp.Current, Tolerance);
        }

        [Test]
        public void HealFull_RestoresMax()
        {
            var hp = new HealthModel(120f, 0f);
            hp.TakeDamage(100f);
            hp.HealFull();
            Assert.AreEqual(120f, hp.Current, Tolerance);
        }

        [Test]
        public void ReachingZero_PublishesDiedOnce_AndStopsChanges()
        {
            var hp = new HealthModel(120f, 0f);
            hp.TakeDamage(200f);
            hp.TakeDamage(10f);
            Assert.AreEqual(1, _died);
            Assert.AreEqual(0f, hp.Current, Tolerance);
            Assert.AreEqual(0f, hp.Heal(50f), Tolerance);
        }

        [Test]
        public void Drain_LosesRateTimesSeconds_IgnoringArmor()
        {
            var hp = new HealthModel(40f, 0.5f);
            Assert.AreEqual(2.5f, hp.Drain(2.5f, 1f), Tolerance);
            Assert.AreEqual(37.5f, hp.Current, Tolerance);
        }

        [Test]
        public void Drain_FortySecondsAtOnePerSecond_Kills_AndPublishesDiedOnce()
        {
            var hp = new HealthModel(40f, 0f);
            for (var i = 0; i < 4100; i++) hp.Drain(0.01f, 1f);
            Assert.IsTrue(hp.IsDead);
            Assert.AreEqual(1, _died);
        }

        [Test]
        public void Drain_ZeroRateOrTime_ChangesNothing()
        {
            var hp = new HealthModel(40f, 0f);
            Assert.AreEqual(0f, hp.Drain(1f, 0f), Tolerance);
            Assert.AreEqual(0f, hp.Drain(0f, 1f), Tolerance);
            Assert.AreEqual(40f, hp.Current, Tolerance);
        }
    }
}
