using UnityEngine;

namespace LastLantern.Progression.Meta
{
    /// <summary>Demirci hesapları: seviye sınırı, fiyat, kılıç hasarı ve zırh oranı. Saf C#.</summary>
    public static class EquipmentModel
    {
        public static int MaxLevel(EquipmentConfig config, EquipmentKind kind)
        {
            return kind == EquipmentKind.Sword ? config.swordMaxLevel : config.armorMaxLevel;
        }

        public static bool IsMaxed(EquipmentConfig config, EquipmentKind kind, int level)
        {
            return level >= MaxLevel(config, kind);
        }

        public static int GoldCost(EquipmentConfig config, EquipmentKind kind, int level)
        {
            return IsMaxed(config, kind, level) ? 0 : UpgradeCost.Price(config.goldBase, config.goldGrowth, level);
        }

        public static int OreCost(EquipmentConfig config, EquipmentKind kind, int level)
        {
            return IsMaxed(config, kind, level) ? 0 : UpgradeCost.Price(config.oreBase, config.oreGrowth, level);
        }

        /// <returns>Tık hasarı: taban + seviye başına artış × kılıç seviyesi.</returns>
        public static float SwordDamage(EquipmentConfig config, float baseTapDamage, int swordLevel)
        {
            return Mathf.Max(0f, baseTapDamage) + Mathf.Max(0f, config.swordDamagePerLevel) * Mathf.Max(0, swordLevel);
        }

        /// <returns>Alınan hasarın azalma oranı (taban zırh dahil, üst sınır uygulanmış).</returns>
        public static float Armor(EquipmentConfig config, float baseArmor, int armorLevel)
        {
            return Mathf.Clamp(Mathf.Max(0f, baseArmor) + config.armorPerLevel * Mathf.Max(0, armorLevel), 0f, config.armorCap);
        }
    }
}
