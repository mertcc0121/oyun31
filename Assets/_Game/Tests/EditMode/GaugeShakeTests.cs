using LastLantern.UI;
using NUnit.Framework;
using UnityEngine;

namespace LastLantern.Tests.EditMode
{
    public class GaugeShakeTests
    {
        private const float Duration = 0.15f;
        private const float Amplitude = 8f;

        [Test]
        public void BeforeTrigger_DoesNotMove()
        {
            var shake = new GaugeShake(Duration, Amplitude);
            shake.Tick(0.05f);
            Assert.IsFalse(shake.Shaking);
            Assert.AreEqual(0f, shake.Offset);
        }

        [Test]
        public void AfterTrigger_MovesSidewaysWithinAmplitude()
        {
            var shake = new GaugeShake(Duration, Amplitude);
            shake.Trigger();
            var seenPositive = false;
            var seenNegative = false;
            for (var i = 0; i < 15; i++)
            {
                var offset = shake.Offset;
                Assert.LessOrEqual(Mathf.Abs(offset), Amplitude + 0.0001f);
                seenPositive |= offset > 0f;
                seenNegative |= offset < 0f;
                shake.Tick(0.01f);
            }

            Assert.IsTrue(seenPositive, "sağa gitmeli");
            Assert.IsTrue(seenNegative, "sola gitmeli");
        }

        [Test]
        public void StartsAtFullAmplitude_AndFadesOut()
        {
            var shake = new GaugeShake(Duration, Amplitude);
            shake.Trigger();
            Assert.AreEqual(Amplitude, shake.Offset, 0.0001f);

            shake.Tick(Duration * 0.25f);
            Assert.AreEqual(-Amplitude * 0.75f, shake.Offset, 0.0001f, "ilk çeyreğin sonunda sola, %75 genlikte");

            shake.Tick(Duration * 0.25f);
            Assert.AreEqual(Amplitude * 0.5f, shake.Offset, 0.0001f, "yarısında sağa, %50 genlikte");
        }

        [Test]
        public void LastsExactlyPointOneFiveSeconds_ThenReturnsToZero()
        {
            var shake = new GaugeShake(Duration, Amplitude);
            shake.Trigger();
            shake.Tick(0.149f);
            Assert.IsTrue(shake.Shaking);
            shake.Tick(0.001f);
            Assert.IsFalse(shake.Shaking);
            Assert.AreEqual(0f, shake.Offset);
        }

        [Test]
        public void Overshoot_DoesNotLeaveNegativeTime()
        {
            var shake = new GaugeShake(Duration, Amplitude);
            shake.Trigger();
            shake.Tick(5f);
            Assert.IsFalse(shake.Shaking);
            Assert.AreEqual(0f, shake.Offset);
        }

        [Test]
        public void NonPositiveDeltaTime_IsIgnored()
        {
            var shake = new GaugeShake(Duration, Amplitude);
            shake.Trigger();
            var before = shake.Offset;
            shake.Tick(0f);
            shake.Tick(-0.1f);
            Assert.AreEqual(before, shake.Offset);
            Assert.IsTrue(shake.Shaking);
        }

        [Test]
        public void Retrigger_RestartsTheWholeDuration()
        {
            var shake = new GaugeShake(Duration, Amplitude);
            shake.Trigger();
            shake.Tick(0.14f);
            shake.Trigger();
            Assert.AreEqual(Amplitude, shake.Offset, 0.0001f);
            shake.Tick(0.14f);
            Assert.IsTrue(shake.Shaking);
        }

        [Test]
        public void ZeroDuration_OrZeroAmplitude_NeverMoves()
        {
            var noTime = new GaugeShake(0f, Amplitude);
            noTime.Trigger();
            Assert.IsFalse(noTime.Shaking);
            Assert.AreEqual(0f, noTime.Offset);

            var noAmplitude = new GaugeShake(Duration, 0f);
            noAmplitude.Trigger();
            Assert.AreEqual(0f, noAmplitude.Offset);
        }
    }
}
