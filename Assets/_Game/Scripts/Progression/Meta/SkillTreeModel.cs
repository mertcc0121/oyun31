namespace LastLantern.Progression.Meta
{
    /// <summary>Kandil Ağacı kuralları: gereksinim, maksimum seviye ve fiyat. Saf C#.</summary>
    public static class SkillTreeModel
    {
        public static bool IsMaxed(SkillNodeDefinition node, int level)
        {
            return node != null && level >= node.maxLevel;
        }

        /// <summary>Dal içi gereksinim: başka bir düğüm belirli bir seviyeye gelmiş olmalı.</summary>
        public static bool RequirementMet(SkillTreeConfig tree, SkillNodeDefinition node, SaveData state)
        {
            if (node == null) return false;
            if (string.IsNullOrEmpty(node.requiresId)) return true;
            var required = tree != null ? tree.Find(node.requiresId) : null;
            var needed = required != null ? System.Math.Min(node.requiresLevel, required.maxLevel) : node.requiresLevel;
            return state.TreeLevel(node.requiresId) >= needed;
        }

        /// <summary>Alınabilir: maksimumda değil ve gereksinimi tamam.</summary>
        public static bool IsAvailable(SkillTreeConfig tree, SkillNodeDefinition node, SaveData state)
        {
            return node != null && !IsMaxed(node, state.TreeLevel(node.id))
                                  && RequirementMet(tree, node, state);
        }

        /// <returns>Bir sonraki seviyenin gold fiyatı; düğüm yoksa 0.</returns>
        public static int Cost(SkillNodeDefinition node, SaveData state)
        {
            return node == null ? 0 : node.Cost(state.TreeLevel(node.id));
        }

        /// <summary>Ağacın toplam seviye sayısı.</summary>
        public static int TotalMaxLevels(SkillTreeConfig tree)
        {
            if (tree == null || tree.nodes == null) return 0;
            var total = 0;
            foreach (var node in tree.nodes)
            {
                if (node != null) total += node.maxLevel;
            }
            return total;
        }

        public static int TotalLevels(SkillTreeConfig tree, SaveData state)
        {
            if (tree == null || tree.nodes == null) return 0;
            var total = 0;
            foreach (var node in tree.nodes)
            {
                if (node != null) total += state.TreeLevel(node.id);
            }
            return total;
        }
    }
}
