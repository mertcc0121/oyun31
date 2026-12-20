using UnityEngine;

namespace LastLantern.Core.Lantern
{
    /// <summary>Fener ışığının görünümü ve düşük HP uyarısı ayarları. Işık yalnızca görseldir.</summary>
    [CreateAssetMenu(fileName = "LanternConfig", menuName = "Last Lantern/Lantern Config")]
    public sealed class LanternConfig : ScriptableObject
    {
        [Header("Işık")]
        [Tooltip("HP %100'deyken ışığın menzili (metre).")]
        [Min(0f)] public float fullRadius;

        [Min(0f)] public float intensity;
        public Color color;

        [Tooltip("Yarıçapın hedefe yaklaşma hızı (metre/sn). İyileşmede ani sıçramayı yumuşatır.")]
        [Min(0f)] public float radiusChangeSpeed;

        [Tooltip("HP oranı bu değerin altındayken yarıçap minimumda kalır.")]
        [Range(0f, 1f)] public float shrinkThreshold;

        [Tooltip("Minimum yarıçapın tam yarıçapa oranı.")]
        [Range(0f, 1f)] public float minRadiusFraction;

        [Header("Düşük HP uyarısı")]
        [Tooltip("Işık şiddetinin titreme sırasında en fazla düşeceği oran.")]
        [Range(0f, 1f)] public float flickerAmplitude;

        [Min(0f)] public float flickerSpeed;

        [Tooltip("Vinyetin nabız tepesindeki şiddeti.")]
        [Range(0f, 1f)] public float vignetteMaxIntensity;

        [Tooltip("Vinyetin nabız dibindeki şiddeti.")]
        [Range(0f, 1f)] public float vignetteMinIntensity;

        [Tooltip("Vinyet nabzının saniyedeki tekrar sayısı.")]
        [Min(0f)] public float vignettePulsesPerSecond;
    }
}
