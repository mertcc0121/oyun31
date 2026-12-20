using System;
using LastLantern.Combat.Enemies;
using UnityEngine;

namespace LastLantern.Core.Run
{
    /// <summary>Ağırlıklı düşman havuzu girdisi.</summary>
    [Serializable]
    public struct WeightedEnemy
    {
        public EnemyConfig enemy;
        [Min(0f)] public float weight;

        [Tooltip("Bu düşman bu turdan itibaren çıkar (açılım takvimi). 0 veya 1 = baştan.")]
        [Min(0)] public int fromTurn;
    }

    /// <summary>Bir tur aralığındaki savaş odası içeriği.</summary>
    [Serializable]
    public struct CombatBracket
    {
        [Tooltip("Bu dilimin son turu (dahil).")]
        [Min(1)] public int lastTurn;

        [Min(0)] public int minEnemies;
        [Min(0)] public int maxEnemies;

        [Tooltip("Ardışık düşmanların doğması arasındaki süre (sn).")]
        [Min(0f)] public float spawnInterval;

        public WeightedEnemy[] pool;
    }

    /// <summary>Savaşın tur numarasıyla zorlaşması. Kaynak: GDD bölüm 10.</summary>
    [CreateAssetMenu(fileName = "CombatScalingConfig", menuName = "Last Lantern/Combat Scaling Config")]
    public sealed class CombatScalingConfig : ScriptableObject
    {
        [Header("Tur seviyesi başına artış")]
        [Min(0f)] public float healthPerLevel;
        [Min(0f)] public float damagePerLevel;

        [Tooltip("Gold ödülü tur başına artış (tur seviyesi değil, gerçek tur).")]
        [Min(0f)] public float goldPerTurn;

        [Header("Kolay başlangıç")]
        [Tooltip("Bu tura kadar tur seviyesi yavaş ilerler.")]
        [Min(1)] public int easyTurns;

        [Tooltip("Kolay turlarda tur başına seviye artışı.")]
        [Range(0f, 1f)] public float easyRate;

        [Header("Oda içeriği")]
        [Tooltip("Tur sırasına göre; son dilim sonraki turları da kapsar.")]
        public CombatBracket[] brackets;

        [Header("Fener Hırsızı")]
        public EnemyConfig thief;
        [Min(1)] public int thiefFromTurn;
        [Range(0f, 1f)] public float thiefChance;

        [Header("Yerleşim")]
        [Tooltip("Düşmanların kahramanın ne kadar önünde doğduğu (metre).")]
        [Min(0f)] public float spawnDistance;

        [Tooltip("Düşmanların oda ortasından en fazla sapması (metre).")]
        [Min(0f)] public float laneHalfWidth;
    }
}
