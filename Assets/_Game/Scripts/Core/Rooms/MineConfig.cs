using UnityEngine;

namespace LastLantern.Core.Rooms
{
    /// <summary>Maden odası. Kaynak: GDD bölüm 8.</summary>
    [CreateAssetMenu(fileName = "MineConfig", menuName = "Last Lantern/Mine Config")]
    public sealed class MineConfig : ScriptableObject
    {
        [Tooltip("Kazma süresi (sn). Süre bitince ya da bütün damarlar kırılınca oda biter.")]
        [Min(0.1f)] public float durationSeconds;

        [Min(1)] public int minVeins;
        [Min(1)] public int maxVeins;

        [Tooltip("Bir damarın dayanıklılığı.")]
        [Min(1f)] public float veinDurability;

        [Tooltip("Bir dokunuşun damardan düşürdüğü dayanıklılık (1.3c'de Kazma Ustası artırır).")]
        [Min(0.1f)] public float pickPower;

        [Tooltip("Kırılan damar başına ore: orePerVein + ⌊tur / oreTurnStep⌋.")]
        [Min(0)] public int orePerVein;

        [Min(1)] public int oreTurnStep;

        [Header("Yerleşim")]
        [Tooltip("Kayanın kahramanın ne kadar önünde durduğu (metre).")]
        [Min(0f)] public float rockDistance;

        public Vector3 rockSize;

        [Tooltip("Damarların kaya yüzeyindeki ızgarası (sütun × satır); her damar ayrı hücrede.")]
        public Vector2Int veinGrid;

        [Min(0.05f)] public float veinSize;

        [Header("Görünüm")]
        public Sprite rockSprite;
        public Sprite veinSprite;

        [Tooltip("Sprite karelerinin sahnedeki yüksekliği (metre).")]
        [Min(0.1f)] public float rockSpriteHeight = 1f;
        [Min(0.05f)] public float veinSpriteHeight = 0.5f;

        [Tooltip("Sprite yokken gösterilen kutuların rengi.")]
        public Color rockColor = Color.gray;
        public Color veinColor = Color.cyan;

        [Tooltip("Oda bitince sonucun ekranda kalma süresi (sn).")]
        [Min(0f)] public float resultSeconds;
    }
}
