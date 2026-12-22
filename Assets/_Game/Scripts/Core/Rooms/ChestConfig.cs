using UnityEngine;

namespace LastLantern.Core.Rooms
{
    /// <summary>Sandık odası: zamanlama mini oyunu ve ödüller. Kaynak: GDD bölüm 8.</summary>
    [CreateAssetMenu(fileName = "ChestConfig", menuName = "Last Lantern/Chest Config")]
    public sealed class ChestConfig : ScriptableObject
    {
        [Header("İbre")]
        [Tooltip("İbrenin bir gidiş-geliş süresi (sn).")]
        [Min(0.1f)] public float needlePeriod;

        [Tooltip("Yeşil bölgenin yay içindeki payı (0–1). 1.3c'de Sandık Gözü genişletir.")]
        [Range(0.01f, 1f)] public float greenWidth;

        [Tooltip("Ortadaki mükemmel bölgenin payı (0–1).")]
        [Range(0f, 1f)] public float perfectWidth;

        [Header("Ödül ağırlıkları")]
        [Min(0f)] public float goldWeight;
        [Min(0f)] public float oreWeight;
        [Min(0f)] public float potionWeight;

        [Header("Ödül miktarı")]
        [Tooltip("Gold: goldBase + goldPerTurn·tur.")]
        [Min(0)] public int goldBase;

        [Min(0)] public int goldPerTurn;

        [Tooltip("Ore: oreBase + ⌊tur / oreTurnStep⌋.")]
        [Min(0)] public int oreBase;

        [Min(1)] public int oreTurnStep;

        [Min(0)] public int potionAmount;

        [Header("Sonuç")]
        [Tooltip("Mükemmel bölgede ödül çarpanı.")]
        [Min(1f)] public float perfectMultiplier;

        [Tooltip("Iskada verilen ödül payı (iksir ıskada verilmez).")]
        [Range(0f, 1f)] public float missShare;

        [Tooltip("Sonucun ekranda kalma süresi (sn).")]
        [Min(0f)] public float resultSeconds;

        [Header("Yerleşim")]
        [Min(0f)] public float chestDistance;

        [Header("Görünüm")]
        public Sprite closedSprite;
        public Sprite openSprite;

        [Tooltip("Sprite karesinin sahnedeki yüksekliği (metre).")]
        [Min(0.1f)] public float spriteHeight = 1f;

        [Tooltip("Sprite yokken gösterilen kutunun rengi: kapalı ve açık.")]
        public Color closedColor = Color.gray;
        public Color openColor = Color.yellow;
    }
}
