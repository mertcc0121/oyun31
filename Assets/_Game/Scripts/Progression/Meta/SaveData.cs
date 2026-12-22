using System.Collections.Generic;

namespace LastLantern.Progression.Meta
{
    /// <summary>
    /// Kalıcı ilerleme: bankadaki gold ve ore, Kandil Ağacı düğüm seviyeleri ve ekipman seviyeleri.
    /// save.json'a JsonUtility ile yazılır. Saf C#. Seferle sıfırlananlar (HP, iksir, tur) burada tutulmaz.
    /// </summary>
    [System.Serializable]
    public sealed class SaveData
    {
        public const int CurrentVersion = 1;

        public int version = CurrentVersion;

        public int gold;
        public int ore;

        /// <summary>Düğüm kimlikleri ve seviyeleri. İki dizi paraleldir; sıra kayda bağlıdır, ağacın sırasına değil.</summary>
        public string[] treeIds = System.Array.Empty<string>();
        public int[] treeLevels = System.Array.Empty<int>();

        public int swordLevel;
        public int armorLevel;

        /// <summary>Şimdiye kadar ulaşılan en ileri tur; 0: henüz sefer yok (alanı olmayan eski kayıtlarda da 0).</summary>
        public int bestTurn;

        public static SaveData Fresh()
        {
            return new SaveData();
        }

        /// <returns>Düğümün seviyesi; kayıtta yoksa 0.</returns>
        public int TreeLevel(string id)
        {
            if (id == null || treeIds == null) return 0;
            for (var i = 0; i < treeIds.Length; i++)
            {
                if (treeIds[i] == id) return i < treeLevels.Length ? System.Math.Max(0, treeLevels[i]) : 0;
            }
            return 0;
        }

        public void SetTreeLevel(string id, int level)
        {
            if (id == null) return;
            Normalize();
            level = System.Math.Max(0, level);
            for (var i = 0; i < treeIds.Length; i++)
            {
                if (treeIds[i] != id) continue;
                treeLevels[i] = level;
                return;
            }

            var ids = new List<string>(treeIds) { id };
            var levels = new List<int>(treeLevels) { level };
            treeIds = ids.ToArray();
            treeLevels = levels.ToArray();
        }

        /// <summary>Eksik ya da tutarsız dizileri onarır. Yüklemeden sonra ve yazmadan önce çağrılır.</summary>
        public void Normalize()
        {
            treeIds ??= System.Array.Empty<string>();
            treeLevels ??= System.Array.Empty<int>();

            if (treeLevels.Length != treeIds.Length) System.Array.Resize(ref treeLevels, treeIds.Length);
            for (var i = 0; i < treeLevels.Length; i++) treeLevels[i] = System.Math.Max(0, treeLevels[i]);

            gold = System.Math.Max(0, gold);
            ore = System.Math.Max(0, ore);
            swordLevel = System.Math.Max(0, swordLevel);
            armorLevel = System.Math.Max(0, armorLevel);
            bestTurn = System.Math.Max(0, bestTurn);
        }

        public SaveData Clone()
        {
            var copy = new SaveData
            {
                version = version,
                gold = gold,
                ore = ore,
                treeIds = (string[])treeIds.Clone(),
                treeLevels = (int[])treeLevels.Clone(),
                swordLevel = swordLevel,
                armorLevel = armorLevel,
                bestTurn = bestTurn
            };
            copy.Normalize();
            return copy;
        }
    }
}
