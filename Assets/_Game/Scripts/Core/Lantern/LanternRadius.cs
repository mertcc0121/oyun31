using UnityEngine;

namespace LastLantern.Core.Lantern
{
    /// <summary>HP oranından ışık yarıçapı oranını hesaplar (yalnızca görsel). Kaynak: GDD bölüm 6.</summary>
    public static class LanternRadius
    {
        /// <param name="normalized">HP / maksimum HP (0–1).</param>
        /// <param name="shrinkThreshold">Bu oranın altında yarıçap minimumda kalır.</param>
        /// <param name="minFraction">Minimum yarıçapın tam yarıçapa oranı.</param>
        /// <returns>Tam yarıçapın çarpanı (minFraction–1).</returns>
        public static float Fraction(float normalized, float shrinkThreshold, float minFraction)
        {
            var n = Mathf.Clamp01(normalized);
            var span = 1f - shrinkThreshold;
            var t = span > 0f ? Mathf.Clamp01((n - shrinkThreshold) / span) : (n >= 1f ? 1f : 0f);
            return Mathf.Lerp(minFraction, 1f, t);
        }

        public static float Fraction(float normalized, LanternConfig config)
        {
            return Fraction(normalized, config.shrinkThreshold, config.minRadiusFraction);
        }
    }
}
