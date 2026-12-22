using UnityEngine;

namespace LastLantern.Visual
{
    /// <summary>Yürüme hissi: el ve fenerin sallanması, ekranın adımla oynaması, dururken nefes.</summary>
    [CreateAssetMenu(fileName = "WalkFeelConfig", menuName = "Last Lantern/Walk Feel Config")]
    public sealed class WalkFeelConfig : ScriptableObject
    {
        [Header("El sprite'ı")]
        [Tooltip("Ekran yüksekliğine oranı.")]
        [Range(0.05f, 1f)] public float handHeight;

        [Tooltip("Sağ alt köşeden dışarı taşma (ekran yüksekliğinin oranı); sallanınca kolun kesik ucu görünmesin.")]
        public Vector2 handOverscan;

        [Header("Yürürken (ekran yüksekliğinin oranı)")]
        [Tooltip("Saniyedeki adım.")]
        [Min(0f)] public float stepsPerSecond;

        [Tooltip("Elin çizdiği sekizin yarı genişliği ve yarı yüksekliği.")]
        public Vector2 handBob;

        [Tooltip("Ekranın her adımda aşağı yukarı oynaması.")]
        [Min(0f)] public float screenBob;

        [Tooltip("Başlarken ve odaya varınca sallanmanın yumuşama süresi (sn).")]
        [Min(0.01f)] public float settleSeconds;

        [Header("Dururken nefes")]
        [Min(0f)] public float breatheHeight;
        [Min(0.1f)] public float breatheSeconds;

        [Header("Fener ışığı")]
        [Tooltip("Sallanmanın ışığın yarıçapını değiştirme oranı.")]
        [Range(0f, 0.5f)] public float lightFlicker;
    }
}
