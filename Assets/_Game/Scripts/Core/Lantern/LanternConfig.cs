using UnityEngine;

namespace LastLantern.Core.Lantern
{
    /// <summary>Fener ışığının görünümü ve düşük HP uyarısı ayarları. Işık yalnızca görseldir.</summary>
    [CreateAssetMenu(fileName = "LanternConfig", menuName = "Last Lantern/Lantern Config")]
    public sealed class LanternConfig : ScriptableObject
    {
        [Header("Karartma maskesi")]
        [Tooltip("HP %100'deyken ışık dairesinin yarıçapı (ekran yüksekliğinin oranı).")]
        [Min(0f)] public float fullRadius;

        [Tooltip("Dairenin merkezi (ekranın oranı; 0,0 sol alt).")]
        public Vector2 center;

        [Tooltip("Karanlığın başladığı yerden tam karanlığa geçişin yarıçapa oranı.")]
        [Range(0.01f, 1f)] public float softness;

        [Tooltip("Karanlığa geçişteki basamak sayısı; az basamak piksel görünümü verir.")]
        [Min(1f)] public float steps;

        [Tooltip("Işığın dışındaki karanlık; saydamlık en koyu yerin şiddetidir.")]
        public Color darkColor;

        [Tooltip("Işığın sıcak rengi; saydamlık şiddetidir.")]
        public Color warmColor;

        [Tooltip("Yarıçapın hedefe yaklaşma hızı (tam yarıçap/sn). İyileşmede ani sıçramayı yumuşatır.")]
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

        [Header("Hasar alınca ekran kenarı")]
        [Tooltip("Kırmızı vinyetin sönme süresi (sn).")]
        [Min(0.01f)] public float hurtSeconds;

        [Tooltip("Vinyetin rengi; saydamlık en kenardaki şiddetidir.")]
        public Color hurtColor;

        [Tooltip("Vinyetin kalınlığı (ekran yüksekliğinin oranı).")]
        [Range(0.01f, 0.5f)] public float hurtWidth;
    }
}
