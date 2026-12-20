using UnityEngine;

namespace LastLantern.Core.Run
{
    /// <summary>Gri kutu koridorunun ölçüleri ve yağ şişesi yerleşimi (GDD bölüm 8).</summary>
    [CreateAssetMenu(fileName = "CorridorConfig", menuName = "Last Lantern/Corridor Config")]
    public sealed class CorridorConfig : ScriptableObject
    {
        [Header("Koridor")]
        [Min(1)] public int roomCount;
        [Min(0f)] public float roomLength;
        [Min(0f)] public float width;
        [Min(0f)] public float height;

        [Tooltip("Zemin, duvar ve tavan kalınlığı (metre).")]
        [Min(0f)] public float wallThickness;

        [Tooltip("Odalar arasındaki kapı kirişinin derinliği (metre). Hareket hissi için.")]
        [Min(0f)] public float doorFrameDepth;

        [Tooltip("Sırayla odalara verilen malzemeler.")]
        public Material[] roomMaterials;

        public Material doorFrameMaterial;

        [Header("Yağ şişeleri")]
        [Min(0)] public int bottleCount;

        [Tooltip("İlk bu kadar odaya şişe konmaz.")]
        [Min(0)] public int bottleFreeStartRooms;

        [Min(0f)] public float bottleDiameter;
        [Min(0f)] public float bottleHeight;
        public Material bottleMaterial;

        [Tooltip("Aynı seed aynı yerleşimi üretir.")]
        public int seed;

        public float TotalLength => roomCount * roomLength;
    }
}
