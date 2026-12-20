using LastLantern.Events;
using NUnit.Framework;

namespace LastLantern.Tests.EditMode
{
    public class EventBusTests
    {
        private int _received;

        [SetUp]
        public void SetUp()
        {
            EventBus.Clear();
            _received = 0;
        }

        [TearDown]
        public void TearDown()
        {
            EventBus.Clear();
        }

        private void OnDamage(HeroDamageRequested evt)
        {
            _received++;
        }

        [Test]
        public void Publish_ReachesSubscriberWithPayload()
        {
            var amount = 0f;
            EventBus.Subscribe<HeroDamageRequested>(e => amount = e.Amount);
            EventBus.Publish(new HeroDamageRequested(10f));
            Assert.AreEqual(10f, amount);
        }

        [Test]
        public void Publish_WithoutSubscribers_DoesNotThrow()
        {
            Assert.DoesNotThrow(() => EventBus.Publish(new HeroDied()));
        }

        [Test]
        public void Unsubscribe_StopsDelivery()
        {
            EventBus.Subscribe<HeroDamageRequested>(OnDamage);
            EventBus.Publish(new HeroDamageRequested(1f));
            EventBus.Unsubscribe<HeroDamageRequested>(OnDamage);
            EventBus.Publish(new HeroDamageRequested(1f));
            Assert.AreEqual(1, _received);
        }

        [Test]
        public void Publish_OnlyReachesMatchingEventType()
        {
            EventBus.Subscribe<HeroDamageRequested>(OnDamage);
            EventBus.Publish(new HeroDied());
            Assert.AreEqual(0, _received);
        }

        [Test]
        public void Clear_RemovesAllSubscribers()
        {
            EventBus.Subscribe<HeroDamageRequested>(OnDamage);
            EventBus.Clear();
            EventBus.Publish(new HeroDamageRequested(1f));
            Assert.AreEqual(0, _received);
        }
    }
}
