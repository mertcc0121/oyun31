using UnityEngine;

namespace LastLantern.Combat.Hero
{
    /// <summary>Kahramanın savaş değerleri. Kaynak: GDD bölüm 7.</summary>
    [CreateAssetMenu(fileName = "HeroCombatConfig", menuName = "Last Lantern/Hero Combat Config")]
    public sealed class HeroCombatConfig : ScriptableObject
    {
        [Header("Otomatik saldırı")]
        [Min(0f)] public float autoAttackDamage;
        [Min(0.01f)] public float autoAttackInterval;

        [Tooltip("Otomatik saldırının erişebildiği en uzak düşman (metre).")]
        [Min(0f)] public float autoAttackRange;

        [Header("Fener Parlaması")]
        [Min(0f)] public float flareDamage;
        [Min(0f)] public float flareStunSeconds;
        [Min(0f)] public float flareCooldown;

        [Tooltip("Koninin toplam açısı (derece).")]
        [Range(0f, 180f)] public float flareConeAngle;

        [Min(0f)] public float flareRange;

        [Header("Kaçınma")]
        [Tooltip("Hasar alınmayan süre (sn).")]
        [Min(0f)] public float dodgeDuration;

        [Min(0f)] public float dodgeCooldown;

        [Tooltip("Kaçınmada kameranın yana kayma miktarı (metre).")]
        [Min(0f)] public float dodgeCameraShift;
    }
}
