using LastLantern.Combat.Enemies;
using UnityEngine;

namespace LastLantern.Combat.Boss
{
    /// <summary>Seferin sonundaki boss: Bataklık Bekçisi. Kaynak: GDD bölüm 10.</summary>
    [CreateAssetMenu(fileName = "BossConfig", menuName = "Last Lantern/Boss Config")]
    public sealed class BossConfig : ScriptableObject
    {
        [Header("GDD §10")]
        public string displayName;

        [Min(1f)] public float maxHealth;

        [Tooltip("Normal vuruşun hasarı (tur çarpanı uygulanmaz).")]
        [Min(0f)] public float hitDamage;

        [Tooltip("Normal vuruşlar arasındaki süre (sn). İlk vuruş da bu sürede gelir.")]
        [Min(0.05f)] public float hitInterval;

        [Header("Çamur dalgası")]
        [Min(0f)] public float waveDamage;

        [Tooltip("Dalganın vurmadan önceki telegraph süresi (sn): boss parlar, uyarı görünür. Bu sürede kaydıran kaçınır.")]
        [Min(0f)] public float waveTelegraphSeconds;

        [Tooltip("Faz 1'de (HP %100–60) dalgalar arasındaki süre (sn).")]
        [Min(0.05f)] public float waveIntervalPhase1;

        [Tooltip("Faz 2 ve 3'te dalgalar arasındaki süre (sn).")]
        [Min(0.05f)] public float waveIntervalPhase2;

        [Header("Fazlar")]
        [Tooltip("HP bu oranın üstündeyken faz 1.")]
        [Range(0.01f, 1f)] public float phase2Threshold;

        [Tooltip("HP bu oranın üstündeyken faz 2; altında faz 3 (öfke).")]
        [Range(0f, 1f)] public float phase3Threshold;

        [Tooltip("Faz 3'te normal vuruşların hız çarpanı.")]
        [Min(1f)] public float enrageMultiplier;

        [Tooltip("Faz 3'te, çamur dalgasının telegraph'ı boyunca fener ışığı bu çarpana iner (yalnızca görsel).")]
        [Range(0.05f, 1f)] public float enrageLightScale;

        [Header("Çağırma")]
        [Tooltip("Faz 2'ye geçince bir kez çağırılan düşmanlar (Sis Sülüğü). Boss turunun çarpanıyla güçlenir.")]
        public EnemyConfig summon;

        [Min(0)] public int summonCount;

        [Tooltip("Ardışık çağırılan düşmanların doğması arasındaki süre (sn).")]
        [Min(0f)] public float summonSpacing;

        [Header("Ödül")]
        [Tooltip("Yenilince verilen gold; Altın Avcısı çarpanı uygulanır.")]
        [Min(0)] public int gold;

        [Min(0)] public int ore;

        [Tooltip("Boss yenilince sonuç yazısının ekranda kalma süresi (sn).")]
        [Min(0f)] public float resultSeconds;

        [Header("Yerleşim ve görünüm")]
        [Tooltip("Boss'un kahramanın ne kadar önünde durduğu (metre).")]
        [Min(1f)] public float distance;

        [Tooltip("Dokunma kutusu (metre).")]
        public Vector3 size;

        public Sprite sprite;

        [Tooltip("Çamur dalgasının telegraph'ında gösterilen sprite; boşsa boss kırmızı parlar.")]
        public Sprite telegraphSprite;

        [Tooltip("Sprite karesinin sahnedeki yüksekliği (metre).")]
        [Min(0.1f)] public float spriteHeight = 1f;

        [Tooltip("Sprite yokken gösterilen kutunun rengi.")]
        public Color color;
    }
}
