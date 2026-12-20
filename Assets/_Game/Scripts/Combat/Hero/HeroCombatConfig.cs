using UnityEngine;

namespace LastLantern.Combat.Hero
{
    /// <summary>
    /// Kahramanın savaş değerleri. Kaynak: GDD bölüm 7 ve 13.
    /// Kılıç seviyesi ve Kandil Ağacı bunları 1.3c'de sefer başında değiştirecek.
    /// </summary>
    [CreateAssetMenu(fileName = "HeroCombatConfig", menuName = "Last Lantern/Hero Combat Config")]
    public sealed class HeroCombatConfig : ScriptableObject
    {
        [Header("Tık saldırısı")]
        [Tooltip("Bir dokunuşun hasarı (kılıç 0. seviye).")]
        [Min(0f)] public float tapDamage;

        [Range(0f, 1f)] public float critChance;
        [Min(1f)] public float critMultiplier;

        [Header("Oto-atak (Kandil Ağacı: Fener Ruhu)")]
        [Tooltip("Tık hasarının oranı. 0 = oto-atak kapalı.")]
        [Range(0f, 1f)] public float autoAttackFraction;

        [Min(0.01f)] public float autoAttackInterval;

        [Tooltip("Oto-atağın erişebildiği en uzak düşman (metre).")]
        [Min(0f)] public float autoAttackRange;

        [Header("Kaçınma")]
        [Tooltip("Hasar alınmayan süre (sn).")]
        [Min(0f)] public float dodgeDuration;

        [Min(0f)] public float dodgeCooldown;

        [Tooltip("Kaçınmada kameranın yana kayma miktarı (metre).")]
        [Min(0f)] public float dodgeCameraShift;
    }
}
