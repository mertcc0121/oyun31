using UnityEngine;

namespace LastLantern.Core.Run
{
    /// <summary>Tek oda alanının ölçüleri ve gri kutu malzemeleri.</summary>
    [CreateAssetMenu(fileName = "ArenaConfig", menuName = "Last Lantern/Arena Config")]
    public sealed class ArenaConfig : ScriptableObject
    {
        [Tooltip("Kahramanın önünde kalan oda uzunluğu (metre).")]
        [Min(1f)] public float frontLength;

        [Tooltip("Kahramanın arkasında kalan oda uzunluğu; giriş yürüyüşü bu bölgeden gelir (metre).")]
        [Min(0f)] public float backLength;

        [Min(1f)] public float width;
        [Min(1f)] public float height;
        [Min(0.01f)] public float wallThickness;

        [Tooltip("Giriş kapısı çerçevesinin kalınlığı; 0 ise çerçeve yok.")]
        [Min(0f)] public float doorFrameDepth;

        [Tooltip("Kapı çerçevesinin kahramana göre z konumu (metre, negatif = arkada).")]
        public float doorFrameZ;

        [Tooltip("Her turda sıradaki malzemeye geçilir; oda değişti hissi verir.")]
        public Material[] roomMaterials;

        public Material doorFrameMaterial;
    }
}
