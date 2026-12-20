using UnityEngine;

namespace LastLantern.Core.Health
{
    /// <summary>Kahramanın HP değerleri. Kaynak: GDD bölüm 6.</summary>
    [CreateAssetMenu(fileName = "HealthConfig", menuName = "Last Lantern/Health Config")]
    public sealed class HealthConfig : ScriptableObject
    {
        [Tooltip("Maksimum ve başlangıç HP'si.")]
        [Min(1f)] public float maxHealth;

        [Tooltip("Alınan hasarın azalma oranı (zırh). 1.3c'de Demirci'den gelecek.")]
        [Range(0f, 0.95f)] public float armor;

        [Tooltip("HP oranı bu değerin altındayken düşük HP uyarısı açılır.")]
        [Range(0f, 1f)] public float lowHealthThreshold;
    }
}
