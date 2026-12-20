using UnityEngine;

namespace LastLantern.Core.Run
{
    /// <summary>Sefer yapısı: tur sayısı, kamp, boss ve oda teklifi kuralları. Kaynak: GDD bölüm 8.</summary>
    [CreateAssetMenu(fileName = "RunConfig", menuName = "Last Lantern/Run Config")]
    public sealed class RunConfig : ScriptableObject
    {
        [Tooltip("Sefer seed'i: teklifleri ve oda içeriklerini belirler.")]
        public int seed;

        [Tooltip("Açıksa her sefer yeni rastgele seed alınır; kapalıysa seed kullanılır (test).")]
        public bool randomizeSeed;

        [Header("Turlar")]
        [Min(1)] public int turnCount;
        [Min(1)] public int campTurn;
        [Min(1)] public int bossTurn;

        [Header("Teklif")]
        [Min(1)] public int cardCount;

        [Tooltip("İlk karttan sonraki kartlar için ağırlıklar. İlk kart her zaman Savaş.")]
        [Min(0f)] public float combatWeight;

        [Min(0f)] public float mineWeight;
        [Min(0f)] public float chestWeight;

        [Tooltip("Bir teklifte en fazla kaç Maden olabilir.")]
        [Min(0)] public int maxMinesPerOffer;

        [Header("Açılım takvimi")]
        [Tooltip("Maden odası bu turdan itibaren teklif edilir.")]
        [Min(1)] public int mineFromTurn;

        [Tooltip("Sandık odası bu turdan itibaren teklif edilir.")]
        [Min(1)] public int chestFromTurn;

        [Header("Sefer sonu")]
        [Tooltip("Ulaşılan tur başına verilen gold; ölünce de verilir.")]
        [Min(0)] public int runBonusPerTurn;

        [Header("Geçici odalar (kamp; boss 1.3d'de gerçek odayla gelir)")]
        [Tooltip("Kamp ve henüz yapılmamış odaların ekranda kalma süresi (sn).")]
        [Min(0f)] public float placeholderSeconds;
    }
}
