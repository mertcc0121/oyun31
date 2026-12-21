using UnityEngine;

namespace LastLantern.Progression.Meta
{
    public enum SkillBranch
    {
        Combat,
        Endurance,
        Wealth
    }

    public enum SkillEffect
    {
        TapDamage,
        TapCooldown,
        CritChance,
        AutoAttack,
        MaxHealth,
        DrainReduction,
        TurnRegen,
        DodgeCooldown,
        StartingPotions,
        GoldMultiplier,
        PickPower,
        ChestZone
    }

    /// <summary>
    /// Kandil Ağacı'nın bir düğümü. Değerler GDD bölüm 13'ten gelir; hesap HeroStatsBuilder'dadır.
    /// Bir düğümün etkisi L seviyesinde: ilkDeğer + seviyeBaşına × (L − 1).
    /// </summary>
    [System.Serializable]
    public sealed class SkillNodeDefinition
    {
        [Tooltip("Kayıtta kullanılan kalıcı anahtar. Değiştirilirse o düğümün kayıtlı seviyesi kaybolur.")]
        public string id;

        public string displayName;

        [Tooltip("Oyuncuya gösterilen etki açıklaması.")]
        public string effectText;

        public SkillBranch branch;
        public SkillEffect effect;

        [Tooltip("1. seviyenin etkisi.")]
        public float firstValue;

        [Tooltip("Sonraki her seviyenin eklediği etki.")]
        public float perLevelValue;

        [Min(1)] public int maxLevel;

        [Tooltip("1. seviyenin gold fiyatı (taban). Seviye n → n+1 fiyatı: taban × büyümeⁿ.")]
        [Min(0)] public int baseCost;

        [Min(1f)] public float growth;

        [Tooltip("Gereksinim duyulan düğümün kimliği. Boşsa gereksinim yok.")]
        public string requiresId;

        [Min(1)] public int requiresLevel;

        /// <returns>Bu seviyenin toplam etkisi; seviye 0'da 0.</returns>
        public float ValueAt(int level)
        {
            return level <= 0 ? 0f : firstValue + perLevelValue * (level - 1);
        }

        /// <returns>Seviye n'den n+1'e çıkışın gold fiyatı.</returns>
        public int Cost(int level)
        {
            return UpgradeCost.Price(baseCost, growth, level);
        }
    }

    /// <summary>
    /// Kandil Ağacı: altınla alınan kalıcı düğümler. Kaynak: GDD bölüm 13. Sıra, ekrandaki sıradır.
    /// </summary>
    [CreateAssetMenu(fileName = "SkillTreeConfig", menuName = "Last Lantern/Skill Tree Config")]
    public sealed class SkillTreeConfig : ScriptableObject
    {
        public SkillNodeDefinition[] nodes;

        /// <returns>Kimliği verilen düğüm; yoksa null.</returns>
        public SkillNodeDefinition Find(string id)
        {
            if (id == null || nodes == null) return null;
            foreach (var node in nodes)
            {
                if (node != null && node.id == id) return node;
            }
            return null;
        }
    }
}
