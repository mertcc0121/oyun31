using UnityEngine;

namespace LastLantern.Core.Run
{
    /// <summary>Seferin oda sırası ve seed'i. Kaynak: GDD bölüm 8.</summary>
    [CreateAssetMenu(fileName = "RunLayoutConfig", menuName = "Last Lantern/Run Layout Config")]
    public sealed class RunLayoutConfig : ScriptableObject
    {
        [Tooltip("Aynı seed aynı seferi üretir (oda içerikleri ve şişeler).")]
        public int seed;

        [Tooltip("Odalar sırasıyla. Sayısı CorridorConfig.roomCount ile aynı olmalı.")]
        public RoomConfig[] rooms;

        [Tooltip("Kahramanın oda başından ne kadar içeride durup savaşa girdiği (metre).")]
        [Min(0f)] public float combatEntryOffset;

        [Tooltip("Oda giriş trigger'ının derinliği (metre).")]
        [Min(0.01f)] public float triggerDepth;

        public RoomConfig RoomAt(int index)
        {
            return rooms != null && index >= 0 && index < rooms.Length ? rooms[index] : null;
        }
    }
}
