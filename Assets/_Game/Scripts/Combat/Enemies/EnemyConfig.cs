using UnityEngine;

namespace LastLantern.Combat.Enemies
{
    /// <summary>Bir düşman türünün değerleri. Kaynak: GDD bölüm 10.</summary>
    [CreateAssetMenu(fileName = "enm_", menuName = "Last Lantern/Enemy Config")]
    public sealed class EnemyConfig : ScriptableObject
    {
        [Header("GDD §10")]
        public string displayName;
        [Min(1f)] public float maxHealth;

        [Tooltip("Bir saldırının toplam hasarı (birden çok vuruşa bölünebilir).")]
        [Min(0f)] public float damagePerAttack;

        [Tooltip("Saniyedeki saldırı sayısı.")]
        [Min(0.01f)] public float attacksPerSecond;

        [Min(0)] public int sparks;

        [Header("Saldırı biçimi")]
        [Tooltip("Bir saldırıdaki vuruş sayısı. Bataklık Kurdu: 2 ısırık.")]
        [Min(1)] public int hitsPerAttack;

        [Tooltip("Aynı saldırıdaki vuruşlar arası süre (sn).")]
        [Min(0f)] public float secondsBetweenHits;

        [Tooltip("Vuruştan önceki parlama süresi (sn). 0 = telegraph yok.")]
        [Min(0f)] public float telegraphSeconds;

        [Tooltip("Menzile girdikten sonra ilk saldırıya kadar geçen süre (sn).")]
        [Min(0f)] public float firstAttackDelay;

        [Header("Hareket")]
        [Min(0f)] public float moveSpeed;

        [Tooltip("Kahramana bu ileri mesafeden vurur (metre).")]
        [Min(0f)] public float attackRange;

        [Header("Fener Hırsızı")]
        public bool stealsOil;
        [Min(0f)] public float stealAmount;

        [Tooltip("Çaldıktan sonra kaçış süresi; bu sürede öldürülürse yağ geri verilir.")]
        [Min(0f)] public float fleeSeconds;

        [Min(0f)] public float fleeSpeed;

        [Header("Görünüm")]
        public Vector3 size;
        public Color color;
        public Color telegraphColor;

        public float DamagePerHit => damagePerAttack / hitsPerAttack;
        public float AttackInterval => 1f / attacksPerSecond;
    }
}
