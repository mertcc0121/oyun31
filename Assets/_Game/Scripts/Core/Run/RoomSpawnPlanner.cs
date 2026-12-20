using System;
using System.Collections.Generic;
using LastLantern.Combat.Enemies;
using UnityEngine;

namespace LastLantern.Core.Run
{
    /// <summary>Bir düşmanın doğma planı.</summary>
    public readonly struct SpawnEntry
    {
        public readonly EnemyConfig Enemy;
        public readonly float Time;
        public readonly float Lane;

        public SpawnEntry(EnemyConfig enemy, float time, float lane)
        {
            Enemy = enemy;
            Time = time;
            Lane = lane;
        }
    }

    /// <summary>
    /// Oda içeriğini seed'li üretir. Her oda sefer seed'i ve oda numarasından türetilen
    /// kendi Random'ını kullanır; aynı girdi her zaman aynı planı verir. Saf C#.
    /// </summary>
    public static class RoomSpawnPlanner
    {
        public static List<SpawnEntry> Plan(RoomConfig room, int runSeed, int roomIndex)
        {
            var plan = new List<SpawnEntry>();
            if (room == null || room.type != RoomType.Combat) return plan;

            var random = new System.Random(RoomSeed(runSeed, roomIndex));
            var enemies = new List<EnemyConfig>();

            if (room.requiredEnemies != null)
            {
                foreach (var required in room.requiredEnemies)
                {
                    if (required != null) enemies.Add(required);
                }
            }

            var min = Math.Max(room.minEnemies, enemies.Count);
            var max = Math.Max(room.maxEnemies, min);
            var count = random.Next(min, max + 1);
            while (enemies.Count < count)
            {
                var picked = PickWeighted(room.pool, random);
                if (picked == null) break;
                enemies.Add(picked);
            }

            // Fisher–Yates: zorunlu düşmanlar her zaman ilk sırada gelmesin.
            for (var i = enemies.Count - 1; i > 0; i--)
            {
                var j = random.Next(i + 1);
                (enemies[i], enemies[j]) = (enemies[j], enemies[i]);
            }

            for (var i = 0; i < enemies.Count; i++)
            {
                var lane = Mathf.Lerp(-room.laneHalfWidth, room.laneHalfWidth, (float)random.NextDouble());
                plan.Add(new SpawnEntry(enemies[i], i * room.spawnInterval, lane));
            }

            return plan;
        }

        public static int RoomSeed(int runSeed, int roomIndex)
        {
            unchecked
            {
                return (runSeed * 486187739) ^ ((roomIndex + 1) * 16777619);
            }
        }

        private static EnemyConfig PickWeighted(WeightedEnemy[] pool, System.Random random)
        {
            if (pool == null || pool.Length == 0) return null;

            var total = 0f;
            foreach (var entry in pool)
            {
                if (entry.enemy != null && entry.weight > 0f) total += entry.weight;
            }
            if (total <= 0f) return null;

            var roll = (float)random.NextDouble() * total;
            foreach (var entry in pool)
            {
                if (entry.enemy == null || entry.weight <= 0f) continue;
                roll -= entry.weight;
                if (roll < 0f) return entry.enemy;
            }

            for (var i = pool.Length - 1; i >= 0; i--)
            {
                if (pool[i].enemy != null && pool[i].weight > 0f) return pool[i].enemy;
            }
            return null;
        }
    }
}
