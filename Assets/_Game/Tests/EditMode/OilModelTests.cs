using LastLantern.Core.Oil;
using LastLantern.Events;
using NUnit.Framework;

namespace LastLantern.Tests.EditMode
{
    public class OilModelTests
    {
        private const float Max = 100f;
        private const float Drain = 0.4f;
        private const float Tolerance = 0.0001f;

        private int _depletedCount;
        private int _changedCount;
        private OilChanged _lastChanged;

        [SetUp]
        public void SetUp()
        {
            EventBus.Clear();
            _depletedCount = 0;
            _changedCount = 0;
            EventBus.Subscribe<OilDepleted>(_ => _depletedCount++);
            EventBus.Subscribe<OilChanged>(e =>
            {
                _changedCount++;
                _lastChanged = e;
            });
        }

        [TearDown]
        public void TearDown()
        {
            EventBus.Clear();
        }

        [Test]
        public void StartsFull()
        {
            var oil = new OilModel(Max, Drain);
            Assert.AreEqual(Max, oil.Current, Tolerance);
            Assert.AreEqual(1f, oil.Normalized, Tolerance);
            Assert.IsFalse(oil.IsDepleted);
        }

        [Test]
        public void Tick_DrainsByRateTimesTime()
        {
            var oil = new OilModel(Max, Drain);
            oil.Tick(10f);
            Assert.AreEqual(96f, oil.Current, Tolerance);
        }

        [Test]
        public void Tick_ManySmallSteps_MatchesOneBigStep()
        {
            var oil = new OilModel(Max, Drain);
            for (var i = 0; i < 600; i++) oil.Tick(1f / 60f);
            Assert.AreEqual(96f, oil.Current, 0.001f);
        }

        [Test]
        public void Tick_FullDrainTakes250Seconds()
        {
            var oil = new OilModel(Max, Drain);
            oil.Tick(249.9f);
            Assert.IsFalse(oil.IsDepleted);
            oil.Tick(0.2f);
            Assert.IsTrue(oil.IsDepleted);
        }

        [Test]
        public void Tick_ZeroOrNegativeTime_DoesNothing()
        {
            var oil = new OilModel(Max, Drain);
            oil.Tick(0f);
            oil.Tick(-5f);
            Assert.AreEqual(Max, oil.Current, Tolerance);
        }

        [Test]
        public void TakeDamage_ReducesOil()
        {
            var oil = new OilModel(Max, Drain);
            oil.TakeDamage(10f);
            Assert.AreEqual(90f, oil.Current, Tolerance);
        }

        [Test]
        public void TakeDamage_ZeroOrNegative_IsIgnored()
        {
            var oil = new OilModel(Max, Drain);
            oil.TakeDamage(0f);
            oil.TakeDamage(-10f);
            Assert.AreEqual(Max, oil.Current, Tolerance);
        }

        [Test]
        public void TakeDamage_NeverGoesBelowZero()
        {
            var oil = new OilModel(Max, Drain);
            oil.TakeDamage(500f);
            Assert.AreEqual(0f, oil.Current, Tolerance);
        }

        [Test]
        public void Add_DoesNotExceedMax()
        {
            var oil = new OilModel(Max, Drain);
            oil.TakeDamage(5f);
            oil.Add(15f);
            Assert.AreEqual(Max, oil.Current, Tolerance);
        }

        [Test]
        public void Add_IncreasesOilBelowMax()
        {
            var oil = new OilModel(Max, Drain);
            oil.TakeDamage(40f);
            oil.Add(15f);
            Assert.AreEqual(75f, oil.Current, Tolerance);
        }

        [Test]
        public void ReachingZero_PublishesDepletedExactlyOnce()
        {
            var oil = new OilModel(Max, Drain);
            oil.TakeDamage(60f);
            Assert.AreEqual(0, _depletedCount);

            oil.TakeDamage(60f);
            oil.TakeDamage(10f);
            oil.Tick(5f);
            Assert.AreEqual(1, _depletedCount);
            Assert.IsTrue(oil.IsDepleted);
        }

        [Test]
        public void DrainingToZero_PublishesDepleted()
        {
            var oil = new OilModel(Max, Drain);
            oil.Tick(300f);
            Assert.AreEqual(1, _depletedCount);
            Assert.AreEqual(0f, _lastChanged.Current, Tolerance);
        }

        [Test]
        public void AfterDepleted_AddAndTickDoNothing()
        {
            var oil = new OilModel(Max, Drain);
            oil.TakeDamage(Max);
            oil.Add(15f);
            oil.Tick(1f);
            Assert.AreEqual(0f, oil.Current, Tolerance);
        }

        [Test]
        public void Changes_PublishOilChangedWithCurrentState()
        {
            var oil = new OilModel(Max, Drain);
            oil.TakeDamage(25f);
            Assert.AreEqual(1, _changedCount);
            Assert.AreEqual(75f, _lastChanged.Current, Tolerance);
            Assert.AreEqual(Max, _lastChanged.Max, Tolerance);
            Assert.AreEqual(Drain, _lastChanged.DrainPerSecond, Tolerance);
            Assert.AreEqual(0.75f, _lastChanged.Normalized, Tolerance);
        }

        [Test]
        public void AddAtMax_DoesNotPublish()
        {
            var oil = new OilModel(Max, Drain);
            oil.Add(15f);
            Assert.AreEqual(0, _changedCount);
        }
    }
}
