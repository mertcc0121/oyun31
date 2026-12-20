using UnityEngine;

namespace LastLantern.Combat.Hero
{
    public enum Gesture
    {
        None,
        Tap,
        SwipeLeft,
        SwipeRight
    }

    /// <summary>Bir basıp bırakma hareketinin dokunma mı, kaydırma mı olduğuna karar verir. Saf C#.</summary>
    public static class GestureClassifier
    {
        /// <param name="delta">Basma ile bırakma arasındaki ekran hareketi (piksel).</param>
        /// <param name="duration">Basılı kalma süresi (sn).</param>
        /// <param name="screenSize">Ekran boyutu (piksel).</param>
        public static Gesture Classify(Vector2 delta, float duration, Vector2 screenSize, InputConfig config)
        {
            var horizontal = Mathf.Abs(delta.x);
            if (horizontal >= config.swipeMinFraction * screenSize.x && horizontal > Mathf.Abs(delta.y))
            {
                return delta.x > 0f ? Gesture.SwipeRight : Gesture.SwipeLeft;
            }

            if (duration <= config.tapMaxSeconds && delta.magnitude <= config.tapMaxMoveFraction * screenSize.y)
            {
                return Gesture.Tap;
            }

            return Gesture.None;
        }
    }
}
