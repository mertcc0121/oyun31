using LastLantern.Core.Run;
using UnityEngine;

namespace LastLantern.Visual
{
    /// <summary>Oda tiplerinin 2D arka planları, yürürken yaklaşma ve sis. Yalnızca görsel.</summary>
    [CreateAssetMenu(fileName = "RoomVisualConfig", menuName = "Last Lantern/Room Visual Config")]
    public sealed class RoomVisualConfig : ScriptableObject
    {
        [System.Serializable]
        public struct RoomBackground
        {
            public RoomKind kind;
            public Sprite sprite;
        }

        public RoomBackground[] backgrounds;

        [Tooltip("Arka planı olmayan odada gösterilen düz renk.")]
        public Color placeholderColor;

        [Header("Arka plan")]
        [Tooltip("Kameraya uzaklık (metre); bütün düşman ve objelerin arkasında olmalı.")]
        [Min(1f)] public float distance;

        [Tooltip("Ekranı kaplamanın üstüne eklenen pay: ekran sallanınca kenar görünmesin.")]
        [Min(1f)] public float coverMargin;

        [Header("Yürürken yaklaşma")]
        [Tooltip("Odaya varınca arka planın büyüklüğü (1 = yaklaşma yok).")]
        [Min(1f)] public float walkZoom;

        [Tooltip("Büyümenin odağı: ekran ortasından yukarı (ekran yüksekliğinin oranı). Koridorun ufku.")]
        [Range(-0.5f, 0.5f)] public float zoomFocus;

        [Tooltip("Yürüyüşün bu anında, sis en yoğunken yeni odanın arka planı gelir (0–1).")]
        [Range(0.05f, 0.95f)] public float swapAt;

        [Header("Sis (kodla üretilen gürültü dokusu)")]
        public Color fogColor;

        [Tooltip("Oda değişirken sisin büründüğü koyu renk; geçiş karanlıkta parlamasın.")]
        public Color fogSwapColor;

        [Tooltip("Dokunun kenarı (piksel).")]
        [Min(16)] public int fogTextureSize;

        [Tooltip("Dokudaki en büyük sis kümelerinin kenar başına sayısı.")]
        [Min(1)] public int fogCells;

        [Min(1)] public int fogOctaves;
        public int fogSeed;

        [Tooltip("Saydamlık basamağı sayısı; az basamak piksel görünümü verir.")]
        [Min(2)] public int fogSteps;

        [Tooltip("Sisin ekran genişliğinde ve yüksekliğinde kaç kez döşendiği.")]
        public Vector2 fogTiling;

        [Range(0f, 1f)] public float fogDensity;

        [Tooltip("Oda değişirken ulaşılan yoğunluk; arka planın değişmesini örter.")]
        [Range(0f, 1f)] public float fogSwapDensity;

        [Tooltip("Sisin kayma hızı (doku/sn).")]
        public Vector2 fogDrift;

        [Tooltip("İkinci sis katmanının hız ve ölçek çarpanı (parallax).")]
        [Min(0f)] public float fogParallax;

        [Tooltip("Yürürken kayma hızının çarpanı.")]
        [Min(1f)] public float fogWalkBoost;

        [Tooltip("Sis kuşağının ekrandaki orta yüksekliği ve yarı kalınlığı (0 alt, 1 üst).")]
        public Vector2 fogBand;

        public Sprite BackgroundOf(RoomKind kind)
        {
            if (backgrounds == null) return null;
            foreach (var entry in backgrounds)
            {
                if (entry.kind == kind) return entry.sprite;
            }
            return null;
        }
    }
}
