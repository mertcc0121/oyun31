using UnityEngine;

namespace LastLantern.Core.Health
{
    /// <summary>Kahramanın HP değerleri ve iksirler. Kaynak: GDD bölüm 6.</summary>
    [CreateAssetMenu(fileName = "HealthConfig", menuName = "Last Lantern/Health Config")]
    public sealed class HealthConfig : ScriptableObject
    {
        [Tooltip("Maksimum ve başlangıç HP'si.")]
        [Min(1f)] public float maxHealth;

        [Tooltip("Sefer boyunca saniyede akan HP. Kampta ve menülerde durur.")]
        [Min(0f)] public float hpDrainPerSecond;

        [Tooltip("Alınan hasarın azalma oranı (zırh). Akmayı azaltmaz. 1.3c'de Demirci'den gelecek.")]
        [Range(0f, 0.95f)] public float armor;

        [Tooltip("HP oranı bu değerin altındayken düşük HP uyarısı açılır.")]
        [Range(0f, 1f)] public float lowHealthThreshold;

        [Header("HP iksiri")]
        [Tooltip("Bir iksirin iyileştirdiği oran (maks HP'ye göre).")]
        [Range(0f, 1f)] public float potionHealFraction;

        [Tooltip("Seferde taşınabilecek en fazla iksir.")]
        [Min(0)] public int maxPotions;

        [Tooltip("Sefere kaç iksirle başlanır (1.3c'de Erzak düğümü artırır).")]
        [Min(0)] public int startingPotions;
    }
}
