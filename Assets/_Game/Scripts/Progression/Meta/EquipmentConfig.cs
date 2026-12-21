using UnityEngine;

namespace LastLantern.Progression.Meta
{
    public enum EquipmentKind
    {
        Sword,
        Armor
    }

    /// <summary>
    /// Demirci: kılıç ve zırh, gold + ore ile yükseltilir. Kaynak: GDD bölüm 13.
    /// Kılıç tık hasarını, zırh alınan hasarı değiştirir; hesap EquipmentModel'dedir.
    /// Taban tık hasarı HeroCombatConfig'te (kılıç seviye 0), taban zırh HealthConfig'tedir.
    /// </summary>
    [CreateAssetMenu(fileName = "EquipmentConfig", menuName = "Last Lantern/Equipment Config")]
    public sealed class EquipmentConfig : ScriptableObject
    {
        [Header("Fiyat (iki ekipman için aynı)")]
        [Tooltip("Seviye n → n+1 fiyatı: taban × büyümeⁿ.")]
        [Min(0)] public int goldBase;

        [Min(1f)] public float goldGrowth;

        [Min(0)] public int oreBase;

        [Min(1f)] public float oreGrowth;

        [Header("Kılıç")]
        [Min(1)] public int swordMaxLevel;

        [Tooltip("Kılıç seviyesi başına eklenen tık hasarı.")]
        [Min(0f)] public float swordDamagePerLevel;

        [Header("Zırh")]
        [Min(1)] public int armorMaxLevel;

        [Tooltip("Zırh seviyesi başına azalan hasar oranı.")]
        [Range(0f, 1f)] public float armorPerLevel;

        [Tooltip("Zırhın inebileceği en yüksek oran.")]
        [Range(0f, 1f)] public float armorCap;
    }
}
