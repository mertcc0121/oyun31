using LastLantern.Core.Lantern;
using NUnit.Framework;

namespace LastLantern.Tests.EditMode
{
    public class LanternRadiusTests
    {
        // GDD bölüm 6: %20 altında minimum yarıçap, tam yarıçapın %35'i.
        private const float Threshold = 0.2f;
        private const float MinFraction = 0.35f;
        private const float Tolerance = 0.0001f;

        [Test]
        public void FullHealth_GivesFullRadius()
        {
            Assert.AreEqual(1f, LanternRadius.Fraction(1f, Threshold, MinFraction), Tolerance);
        }

        [TestCase(0.2f)]
        [TestCase(0.1f)]
        [TestCase(0f)]
        public void AtOrBelowThreshold_GivesMinRadius(float normalized)
        {
            Assert.AreEqual(MinFraction, LanternRadius.Fraction(normalized, Threshold, MinFraction), Tolerance);
        }

        [Test]
        public void Midway_IsLinear()
        {
            // %60, %20 ile %100'ün tam ortası.
            var expected = (MinFraction + 1f) * 0.5f;
            Assert.AreEqual(expected, LanternRadius.Fraction(0.6f, Threshold, MinFraction), Tolerance);
        }

        [Test]
        public void ShrinksMonotonically()
        {
            var previous = float.MaxValue;
            for (var n = 1f; n >= 0f; n -= 0.05f)
            {
                var fraction = LanternRadius.Fraction(n, Threshold, MinFraction);
                Assert.LessOrEqual(fraction, previous + Tolerance);
                previous = fraction;
            }
        }

        [Test]
        public void OutOfRangeInput_IsClamped()
        {
            Assert.AreEqual(1f, LanternRadius.Fraction(1.5f, Threshold, MinFraction), Tolerance);
            Assert.AreEqual(MinFraction, LanternRadius.Fraction(-1f, Threshold, MinFraction), Tolerance);
        }
    }
}
