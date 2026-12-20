using UnityEngine;

namespace LastLantern.Core.Lantern
{
    /// <summary>Fener ışığının görünümü ve düşük yağ uyarısı ayarları.</summary>
    [CreateAssetMenu(fileName = "LanternConfig", menuName = "Last Lantern/Lantern Config")]
    public sealed class LanternConfig : ScriptableObject
    {
        [Header("Işık")]
        [Tooltip("Yağ %100'deyken ışığın menzili (metre).")]
        [Min(0f)] public float fullRadius;

        [Min(0f)] public float intensity;
        public Color color;

        [Tooltip("Yarıçapın hedefe yaklaşma hızı (metre/sn). Şişe alınca ani sıçramayı yumuşatır.")]
        [Min(0f)] public float radiusChangeSpeed;

        [Header("Fener Parlaması")]
        [Tooltip("Parlama anında menzile eklenen miktar (metre).")]
        [Min(0f)] public float flareRangeBoost;

        [Tooltip("Parlama ışığının sönme süresi (sn).")]
        [Min(0f)] public float flareFadeSeconds;

        [Header("Düşük yağ uyarısı")]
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
