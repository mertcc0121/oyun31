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

        public static EnemyConfig Leech() => Enemy("Sis Sülüğü", 20f, 3f, 1f, 2);

        public static EnemyConfig Wolf()
        {
            var c = Enemy("Bataklık Kurdu", 45f, 6f, 1.2f, 4);
            c.hitsPerAttack = 2;
            c.secondsBetweenHits = 0.15f;
            return c;
        }

        public static EnemyConfig Golem()
        {
            var c = Enemy("Çamur Golemi", 120f, 12f, 0.5f, 8);
            c.telegraphSeconds = 0.8f;
            return c;
        }

        public static EnemyConfig Thief()
        {
            var c = Enemy("Fener Hırsızı", 60f, 4f, 1f, 12);
            c.stealsGold = true;
            c.stealFraction = 0.2f;
            c.fleeSeconds = 5f;
            c.fleeSpeed = 4f;
            return c;
        }

        public static EnemyConfig Enemy(string name, float health, float damage, float attacksPerSecond, int gold)
        {
            var c = ScriptableObject.CreateInstance<EnemyConfig>();
            c.name = name;
            c.displayName = name;
            c.maxHealth = health;
            c.damagePerAttack = damage;
            c.attacksPerSecond = attacksPerSecond;
            c.gold = gold;
            c.hitsPerAttack = 1;
            c.attackRange = 1.5f;
            c.moveSpeed = 2f;
            Created.Add(c);
            return c;
        }

        /// <param name="autoAttackFraction">0 = oto-atak kapalı (Kandil Ağacı düğümü alınmamış).</param>
        public static HeroCombatConfig Hero(float autoAttackFraction = 0f)
        {
            var c = ScriptableObject.CreateInstance<HeroCombatConfig>();
            c.tapDamage = 6f;
            c.tapCooldown = 1.5f;
            c.tapCooldownMin = 0.5f;
            c.critChance = 0f;
            c.critMultiplier = 2f;
            c.autoAttackFraction = autoAttackFraction;
            c.autoAttackInterval = 1f;
            c.autoAttackRange = 8f;
            c.dodgeDuration = 0.4f;
            c.dodgeCooldown = 1.5f;
            Created.Add(c);
            return c;
        }

        /// <summary>GDD §10 değerleriyle ölçekleme, tur dilimleri ve açılım takvimi (spec 1.3 rev2).</summary>
        public static CombatScalingConfig Scaling()
        {
            var leech = Leech();
            var wolf = Wolf();
            var golem = Golem();
            var c = ScriptableObject.CreateInstance<CombatScalingConfig>();
            c.healthPerLevel = 0.14f;
            c.damagePerLevel = 0.11f;
            c.goldPerTurn = 0.05f;
            c.easyTurns = 8;
            c.easyRate = 0.5f;
            c.brackets = new[]
            {
                Bracket(1, 1, 1, 3f, (leech, 4f, 0)),
                Bracket(4, 2, 2, 5f, (leech, 4f, 0)),
                Bracket(10, 2, 3, 2.5f, (leech, 4f, 0), (wolf, 2f, 8)),
                Bracket(16, 3, 4, 2f, (leech, 4f, 0), (wolf, 2f, 8), (golem, 1f, 14)),
                Bracket(22, 4, 5, 1.6f, (leech, 4f, 0), (wolf, 2f, 8), (golem, 1f, 14)),
                Bracket(28, 5, 6, 1.3f, (leech, 4f, 0), (wolf, 2f, 8), (golem, 1f, 14)),
            };
            c.thief = Thief();
            c.thiefFromTurn = 15;
            c.thiefChance = 0.2f;
            c.spawnDistance = 7f;
            c.laneHalfWidth = 0.8f;
            Created.Add(c);
            return c;
        }

        /// <summary>GDD §8 sefer yapısı.</summary>
        public static RunConfig Run()
        {
            var c = ScriptableObject.CreateInstance<RunConfig>();
            c.seed = 1;
            c.turnCount = 30;
            c.campTurn = 29;
            c.bossTurn = 30;
            c.cardCount = 3;
            c.combatWeight = 50f;
            c.mineWeight = 25f;
            c.chestWeight = 25f;
            c.maxMinesPerOffer = 1;
            c.mineFromTurn = 3;
            c.chestFromTurn = 5;
            c.runBonusPerTurn = 6;
            c.placeholderSeconds = 1f;
            Created.Add(c);
            return c;
        }

        /// <summary>GDD §8 maden.</summary>
        public static Core.Rooms.MineConfig Mine()
        {
            var c = ScriptableObject.CreateInstance<Core.Rooms.MineConfig>();
            c.durationSeconds = 6f;
            c.minVeins = 3;
            c.maxVeins = 5;
            c.veinDurability = 12f;
            c.pickPower = 3f;
            c.orePerVein = 1;
            c.oreTurnStep = 10;
            c.veinGrid = new Vector2Int(3, 3);
            Created.Add(c);
            return c;
        }

        /// <summary>GDD §8 sandık.</summary>
        public static Core.Rooms.ChestConfig Chest()
        {
            var c = ScriptableObject.CreateInstance<Core.Rooms.ChestConfig>();
            c.needlePeriod = 1.2f;
            c.greenWidth = 0.25f;
            c.perfectWidth = 0.06f;
            c.goldWeight = 50f;
            c.oreWeight = 30f;
            c.potionWeight = 20f;
            c.goldBase = 6;
            c.goldPerTurn = 2;
            c.oreBase = 2;
            c.oreTurnStep = 7;
            c.potionAmount = 1;
            c.perfectMultiplier = 2f;
            c.missShare = 0.25f;
            Created.Add(c);
            return c;
        }

        private static CombatBracket Bracket(int last, int min, int max, float interval,
            params (EnemyConfig enemy, float weight, int fromTurn)[] pool)
        {
            var entries = new WeightedEnemy[pool.Length];
            for (var i = 0; i < pool.Length; i++)
            {
                entries[i] = new WeightedEnemy { enemy = pool[i].enemy, weight = pool[i].weight, fromTurn = pool[i].fromTurn };
            }
            return new CombatBracket
            {
                lastTurn = last, minEnemies = min, maxEnemies = max, spawnInterval = interval, pool = entries
            };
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
