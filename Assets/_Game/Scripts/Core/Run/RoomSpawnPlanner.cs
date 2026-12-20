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

    /// <summary>Bir savaş odasının içeriği.</summary>
    public sealed class RoomPlan
    {
        public readonly List<SpawnEntry> Spawns = new List<SpawnEntry>();
        public bool HasElite;
    }

    /// <summary>
    /// Savaş odası içeriğini tur dilimine göre seed'li üretir. Aynı (seed, tur, kart) her zaman
    /// aynı planı verir; bu yüzden kart özeti ile odaya girince doğan düşmanlar aynıdır. Saf C#.
    /// </summary>
    public static class RoomSpawnPlanner
    {
        public static RoomPlan Plan(CombatScalingConfig config, int runSeed, int turn, int slot)
        {
            var plan = new RoomPlan();
            var bracketIndex = CombatScaling.BracketIndex(config, turn);
            if (bracketIndex < 0) return plan;

            var bracket = config.brackets[bracketIndex];
            var random = new System.Random(RunSeeds.Room(runSeed, turn, slot));
            var min = Mathf.Max(0, bracket.minEnemies);
            var max = Mathf.Max(min, bracket.maxEnemies);
            var count = random.Next(min, max + 1);

            var enemies = new List<EnemyConfig>(count);
            for (var i = 0; i < count; i++)
            {
                var picked = PickWeighted(bracket.pool, random, turn);
                if (picked == null) break;
                enemies.Add(picked);
            }

            if (enemies.Count > 0 && config.thief != null && turn >= config.thiefFromTurn
                && random.NextDouble() < config.thiefChance)
            {
                enemies[random.Next(enemies.Count)] = config.thief;
                plan.HasElite = true;
            }

            for (var i = 0; i < enemies.Count; i++)
            {
                var lane = Mathf.Lerp(-config.laneHalfWidth, config.laneHalfWidth, (float)random.NextDouble());
                plan.Spawns.Add(new SpawnEntry(enemies[i], i * bracket.spawnInterval, lane));
            }

            return plan;
        }

        /// <summary>Açılmış düşmanlar arasından ağırlıkla seçer; açılmamış olanlar havuzda yok sayılır.</summary>
        private static EnemyConfig PickWeighted(WeightedEnemy[] pool, System.Random random, int turn)
        {
            if (pool == null || pool.Length == 0) return null;

            var total = 0f;
            foreach (var entry in pool)
            {
                if (Available(entry, turn)) total += entry.weight;
            }
            if (total <= 0f) return null;

            var roll = (float)random.NextDouble() * total;
            foreach (var entry in pool)
            {
                if (!Available(entry, turn)) continue;
                roll -= entry.weight;
                if (roll < 0f) return entry.enemy;
            }

            for (var i = pool.Length - 1; i >= 0; i--)
            {
                if (Available(pool[i], turn)) return pool[i].enemy;
            }
            return null;
        }

        private static bool Available(WeightedEnemy entry, int turn)
        {
            return entry.enemy != null && entry.weight > 0f && turn >= entry.fromTurn;
        }
    }
}
