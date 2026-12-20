using UnityEngine;

namespace LastLantern.Core.Oil
{
    /// <summary>Yağ oranından ışık yarıçapı oranını hesaplar. Kaynak: GDD bölüm 6.</summary>
    public static class LanternRadius
    {
        /// <param name="normalizedOil">Yağ / maksimum yağ (0–1).</param>
        /// <param name="shrinkThreshold">Bu oranın altında yarıçap minimumda kalır.</param>
        /// <param name="minFraction">Minimum yarıçapın tam yarıçapa oranı.</param>
        /// <returns>Tam yarıçapın çarpanı (minFraction–1).</returns>
        public static float Fraction(float normalizedOil, float shrinkThreshold, float minFraction)
        {
            var n = Mathf.Clamp01(normalizedOil);
            var span = 1f - shrinkThreshold;
            var t = span > 0f ? Mathf.Clamp01((n - shrinkThreshold) / span) : (n >= 1f ? 1f : 0f);
            return Mathf.Lerp(minFraction, 1f, t);
        }

        public static float Fraction(float normalizedOil, OilConfig config)
        {
            return Fraction(normalizedOil, config.radiusShrinkThreshold, config.minRadiusFraction);
        }
    }
}
