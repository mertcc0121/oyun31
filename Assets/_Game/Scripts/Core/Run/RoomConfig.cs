using System;
using LastLantern.Combat.Enemies;
using UnityEngine;

namespace LastLantern.Core.Run
{
    public enum RoomType
    {
        Transit,
        Combat
    }

    /// <summary>Ağırlıklı düşman havuzu girdisi.</summary>
    [Serializable]
    public struct WeightedEnemy
    {
        public EnemyConfig enemy;
        [Min(0f)] public float weight;
    }

    /// <summary>Bir odanın içeriği. Kaynak: GDD bölüm 8.</summary>
    [CreateAssetMenu(fileName = "room_", menuName = "Last Lantern/Room Config")]
    public sealed class RoomConfig : ScriptableObject
    {
        public RoomType type;

        [Header("Düşman sayısı (zorunlular dahil)")]
        [Min(0)] public int minEnemies;
        [Min(0)] public int maxEnemies;

        [Tooltip("Her seferde odada bulunan düşmanlar.")]
        public EnemyConfig[] requiredEnemies;

        [Tooltip("Kalan sayı bu havuzdan ağırlığa göre seçilir.")]
        public WeightedEnemy[] pool;

        [Header("Doğma")]
        [Tooltip("Ardışık düşmanların doğması arasındaki süre (sn).")]
        [Min(0f)] public float spawnInterval;

        [Tooltip("Düşmanların kahramanın ne kadar önünde doğduğu (metre).")]
        [Min(0f)] public float spawnDistance;

        [Tooltip("Düşmanların koridor ortasından en fazla sapması (metre).")]
        [Min(0f)] public float laneHalfWidth;
    }
}
