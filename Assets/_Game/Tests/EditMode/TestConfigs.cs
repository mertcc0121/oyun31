using System.Collections.Generic;
using LastLantern.Combat.Enemies;
using LastLantern.Combat.Hero;
using LastLantern.Core.Run;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace LastLantern.Tests.EditMode
{
    /// <summary>Testler için GDD değerleriyle config üretir; TearDown'da DestroyAll çağrılmalı.</summary>
    [NoAutoStaticsCleanup]
    internal static class TestConfigs
    {
        private static readonly List<Object> Created = new List<Object>();

        public static EnemyConfig Leech() => Enemy("Sis Sülüğü", 20f, 3f, 1f, 1);

        public static EnemyConfig Wolf()
        {
            var c = Enemy("Bataklık Kurdu", 45f, 6f, 1.2f, 3);
            c.hitsPerAttack = 2;
            c.secondsBetweenHits = 0.15f;
            return c;
        }

        public static EnemyConfig Golem()
        {
            var c = Enemy("Çamur Golemi", 120f, 12f, 0.5f, 6);
            c.telegraphSeconds = 0.8f;
            return c;
        }

        public static EnemyConfig Thief()
        {
            var c = Enemy("Fener Hırsızı", 60f, 4f, 1f, 10);
            c.stealsOil = true;
            c.stealAmount = 10f;
            c.fleeSeconds = 5f;
            c.fleeSpeed = 4f;
            return c;
        }

        public static EnemyConfig Enemy(string name, float health, float damage, float attacksPerSecond, int sparks)
        {
            var c = ScriptableObject.CreateInstance<EnemyConfig>();
            c.name = name;
            c.displayName = name;
            c.maxHealth = health;
            c.damagePerAttack = damage;
            c.attacksPerSecond = attacksPerSecond;
            c.sparks = sparks;
            c.hitsPerAttack = 1;
            c.attackRange = 1.5f;
            c.moveSpeed = 2f;
            Created.Add(c);
            return c;
        }

        public static HeroCombatConfig Hero()
        {
            var c = ScriptableObject.CreateInstance<HeroCombatConfig>();
            c.autoAttackDamage = 10f;
            c.autoAttackInterval = 1f;
            c.autoAttackRange = 6f;
            c.flareDamage = 15f;
            c.flareStunSeconds = 1.5f;
            c.flareCooldown = 8f;
            c.flareConeAngle = 60f;
            c.flareRange = 6f;
            c.dodgeDuration = 0.4f;
            c.dodgeCooldown = 1.5f;
            Created.Add(c);
            return c;
        }

        public static RoomConfig CombatRoom(int min, int max, EnemyConfig[] required, params WeightedEnemy[] pool)
        {
            var c = ScriptableObject.CreateInstance<RoomConfig>();
            c.type = RoomType.Combat;
            c.minEnemies = min;
            c.maxEnemies = max;
            c.requiredEnemies = required;
            c.pool = pool;
            c.spawnInterval = 1.5f;
            c.spawnDistance = 7f;
            c.laneHalfWidth = 0.8f;
            Created.Add(c);
            return c;
        }

        public static void DestroyAll()
        {
            foreach (var o in Created)
            {
                if (o != null) Object.DestroyImmediate(o);
            }
            Created.Clear();
        }
    }
}
