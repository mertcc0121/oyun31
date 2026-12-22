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
            c.guaranteeTurnMargin = 1;
            Created.Add(c);
            return c;
        }

        /// <summary>GDD §10 Bataklık Bekçisi (boss).</summary>
        public static LastLantern.Combat.Boss.BossConfig Boss()
        {
            var c = ScriptableObject.CreateInstance<LastLantern.Combat.Boss.BossConfig>();
            c.displayName = "Bataklık Bekçisi";
            c.maxHealth = 2500f;
            c.hitDamage = 6f;
            c.hitInterval = 1.2f;
            c.waveDamage = 15f;
            c.waveTelegraphSeconds = 0.8f;
            c.waveIntervalPhase1 = 6f;
            c.waveIntervalPhase2 = 4f;
            c.phase2Threshold = 0.6f;
            c.phase3Threshold = 0.25f;
            c.enrageMultiplier = 1.5f;
            c.enrageLightScale = 0.5f;
            c.summon = Leech();
            c.summonCount = 2;
            c.summonSpacing = 0.5f;
            c.gold = 150;
            c.ore = 10;
            c.resultSeconds = 1.6f;
            c.distance = 4f;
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

        /// <summary>GDD §6 kahramanın HP değerleri (yükseltmesiz).</summary>
        public static Core.Health.HealthConfig Health(float maxHealth = 40f, float drain = 1f, int startingPotions = 0)
        {
            var c = ScriptableObject.CreateInstance<Core.Health.HealthConfig>();
            c.maxHealth = maxHealth;
            c.hpDrainPerSecond = drain;
            c.armor = 0f;
            c.lowHealthThreshold = 0.2f;
            c.potionHealFraction = 0.3f;
            c.maxPotions = 3;
            c.startingPotions = startingPotions;
            Created.Add(c);
            return c;
        }

        /// <summary>GDD §13 Demirci.</summary>
        public static Progression.Meta.EquipmentConfig Equipment()
        {
            var c = ScriptableObject.CreateInstance<Progression.Meta.EquipmentConfig>();
            c.goldBase = 10;
            c.goldGrowth = 1.85f;
            c.oreBase = 2;
            c.oreGrowth = 1.3f;
            c.swordMaxLevel = 20;
            c.swordDamagePerLevel = 3f;
            c.armorMaxLevel = 10;
            c.armorPerLevel = 0.04f;
            c.armorCap = 0.40f;
            Created.Add(c);
            return c;
        }

        /// <summary>GDD §13 Kandil Ağacı: 12 düğüm. Kimlikleri Python denge modeliyle aynıdır.</summary>
        public static Progression.Meta.SkillTreeConfig Tree()
        {
            var c = ScriptableObject.CreateInstance<Progression.Meta.SkillTreeConfig>();
            c.nodes = new[]
            {
                Node("keskin", "Keskin Bilek", "Tık hasarı +%10", Progression.Meta.SkillBranch.Combat, Progression.Meta.SkillEffect.TapDamage, 0.10f, 0.10f, 10, 5, 1.85f, null, 1),
                Node("cabuk", "Çabuk El", "Tık bekleme −0,1 sn", Progression.Meta.SkillBranch.Combat, Progression.Meta.SkillEffect.TapCooldown, 0.10f, 0.10f, 10, 6, 1.85f, null, 1),
                Node("kritik", "Kritik Göz", "Kritik şansı +%3", Progression.Meta.SkillBranch.Combat, Progression.Meta.SkillEffect.CritChance, 0.03f, 0.03f, 8, 32, 1.85f, "keskin", 2),
                Node("ruh", "Fener Ruhu", "Oto-atak: tık hasarının %30'u, seviye başına +%10", Progression.Meta.SkillBranch.Combat, Progression.Meta.SkillEffect.AutoAttack, 0.30f, 0.10f, 5, 450, 1.8f, "cabuk", 3),
                Node("beden", "Sağlam Beden", "Maks HP +10", Progression.Meta.SkillBranch.Endurance, Progression.Meta.SkillEffect.MaxHealth, 10f, 10f, 10, 4, 1.85f, null, 1),
                Node("fitil", "Fitil", "HP akması −%10", Progression.Meta.SkillBranch.Endurance, Progression.Meta.SkillEffect.DrainReduction, 0.10f, 0.10f, 3, 8, 2.6f, null, 1),
                Node("nefes", "Nefes", "Her tur sonunda +2 HP", Progression.Meta.SkillBranch.Endurance, Progression.Meta.SkillEffect.TurnRegen, 2f, 2f, 5, 48, 1.85f, "beden", 2),
                Node("cevik", "Çevik Adım", "Kaçınma bekleme −0,2 sn", Progression.Meta.SkillBranch.Endurance, Progression.Meta.SkillEffect.DodgeCooldown, 0.2f, 0.2f, 3, 40, 1.8f, "beden", 1),
                Node("erzak", "Erzak", "Sefere +1 iksirle başla", Progression.Meta.SkillBranch.Endurance, Progression.Meta.SkillEffect.StartingPotions, 1f, 1f, 2, 160, 2.5f, "beden", 4),
                Node("altin", "Altın Avcısı", "Gold kazancı +%10", Progression.Meta.SkillBranch.Wealth, Progression.Meta.SkillEffect.GoldMultiplier, 0.10f, 0.10f, 10, 8, 1.85f, null, 1),
                Node("kazma", "Kazma Ustası", "Kazma gücü +1", Progression.Meta.SkillBranch.Wealth, Progression.Meta.SkillEffect.PickPower, 1f, 1f, 5, 20, 1.7f, "altin", 1),
                Node("sandik", "Sandık Gözü", "Sandık yeşil bölgesi +%15", Progression.Meta.SkillBranch.Wealth, Progression.Meta.SkillEffect.ChestZone, 0.15f, 0.15f, 3, 32, 1.8f, "altin", 1),
            };
            Created.Add(c);
            return c;
        }

        private static Progression.Meta.SkillNodeDefinition Node(string id, string displayName, string effectText,
            Progression.Meta.SkillBranch branch, Progression.Meta.SkillEffect effect, float firstValue, float perLevelValue,
            int maxLevel, int baseCost, float growth, string requiresId, int requiresLevel)
        {
            return new Progression.Meta.SkillNodeDefinition
            {
                id = id, displayName = displayName, effectText = effectText, branch = branch, effect = effect,
                firstValue = firstValue, perLevelValue = perLevelValue, maxLevel = maxLevel, baseCost = baseCost,
                growth = growth, requiresId = requiresId, requiresLevel = requiresLevel
            };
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
