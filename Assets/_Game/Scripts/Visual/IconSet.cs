using LastLantern.Core.Run;
using LastLantern.Progression.Meta;
using UnityEngine;

namespace LastLantern.Visual
{
    /// <summary>Kodun seçtiği arayüz ikonları: oda kartları, Kandil Ağacı düğümleri, ekipman.</summary>
    [CreateAssetMenu(fileName = "IconSet", menuName = "Last Lantern/Icon Set")]
    public sealed class IconSet : ScriptableObject
    {
        [System.Serializable]
        public struct RoomIcon
        {
            public RoomKind kind;
            public Sprite sprite;
        }

        [System.Serializable]
        public struct NodeIcon
        {
            [Tooltip("SkillTreeConfig'teki düğüm kimliği.")]
            public string nodeId;
            public Sprite sprite;
        }

        public RoomIcon[] rooms;
        public NodeIcon[] nodes;
        public Sprite sword;
        public Sprite armor;

        public Sprite Room(RoomKind kind)
        {
            foreach (var icon in rooms)
            {
                if (icon.kind == kind) return icon.sprite;
            }
            return null;
        }

        public Sprite Node(string nodeId)
        {
            foreach (var icon in nodes)
            {
                if (icon.nodeId == nodeId) return icon.sprite;
            }
            return null;
        }

        public Sprite Equipment(EquipmentKind kind)
        {
            return kind == EquipmentKind.Sword ? sword : armor;
        }
    }
}
