using LastLantern.Combat.Hero;
using NUnit.Framework;
using UnityEngine;

namespace LastLantern.Tests.EditMode
{
    public class GestureClassifierTests
    {
        private static readonly Vector2 Screen = new Vector2(1080f, 1920f);
        private InputConfig _config;

        [SetUp]
        public void SetUp()
        {
            _config = ScriptableObject.CreateInstance<InputConfig>();
            _config.tapMaxSeconds = 0.25f;
            _config.tapMaxMoveFraction = 0.03f; // 57,6 px
            _config.swipeMinFraction = 0.08f; // 86,4 px
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_config);
        }

        private Gesture Classify(float dx, float dy, float seconds)
        {
            return GestureClassifier.Classify(new Vector2(dx, dy), seconds, Screen, _config);
        }

        [Test]
        public void ShortStillPress_IsTap()
        {
            Assert.AreEqual(Gesture.Tap, Classify(3f, -2f, 0.1f));
        }

        [Test]
        public void LongPress_IsNothing()
        {
            Assert.AreEqual(Gesture.None, Classify(0f, 0f, 0.6f));
        }

        [Test]
        public void HorizontalDrag_IsSwipeInItsDirection()
        {
            Assert.AreEqual(Gesture.SwipeRight, Classify(200f, 20f, 0.2f));
            Assert.AreEqual(Gesture.SwipeLeft, Classify(-200f, 20f, 0.2f));
        }

        [Test]
        public void SlowSwipe_StillCounts()
        {
            Assert.AreEqual(Gesture.SwipeRight, Classify(300f, 0f, 0.8f));
        }

        [Test]
        public void ShortDrag_BelowSwipeThreshold_IsNotSwipe()
        {
            Assert.AreEqual(Gesture.None, Classify(80f, 0f, 0.1f));
        }

        [Test]
        public void MostlyVerticalDrag_IsNotSwipe()
        {
            Assert.AreEqual(Gesture.None, Classify(100f, 300f, 0.2f));
        }
    }
}
