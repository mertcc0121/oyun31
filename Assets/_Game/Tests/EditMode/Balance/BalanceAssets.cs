using LastLantern.Combat.Boss;
using LastLantern.Combat.Hero;
using LastLantern.Core.Health;
using LastLantern.Core.Movement;
using LastLantern.Core.Rooms;
using LastLantern.Core.Run;
using LastLantern.Progression.Meta;
using UnityEditor;
using UnityEngine;

namespace LastLantern.Tests.EditMode.Balance
{
    /// <summary>
    /// Denge simülasyonunun okuduğu gerçek oyun verisi. Asset'ler yalnızca okunur; değişmez.
    /// </summary>
    internal sealed class BalanceAssets
    {
        private const string Data = "Assets/_Game/Data/";

        public RunConfig Run { get; }
        public CombatScalingConfig Scaling { get; }
        public HeroCombatConfig Combat { get; }
        public HealthConfig Health { get; }
        public MineConfig Mine { get; }
        public ChestConfig Chest { get; }
        public SkillTreeConfig Tree { get; }
        public EquipmentConfig Equipment { get; }
        public BossConfig Boss { get; }
        public MovementConfig Movement { get; }

        private BalanceAssets(RunConfig run, CombatScalingConfig scaling, HeroCombatConfig combat, HealthConfig health,
            MineConfig mine, ChestConfig chest, SkillTreeConfig tree, EquipmentConfig equipment, BossConfig boss,
            MovementConfig movement)
        {
            Run = run;
            Scaling = scaling;
            Combat = combat;
            Health = health;
            Mine = mine;
            Chest = chest;
            Tree = tree;
            Equipment = equipment;
            Boss = boss;
            Movement = movement;
        }

        public static BalanceAssets Load()
        {
            return new BalanceAssets(
                Load<RunConfig>("Run/RunConfig"), Load<CombatScalingConfig>("Run/CombatScalingConfig"),
                Load<HeroCombatConfig>("Run/HeroCombatConfig"), Load<HealthConfig>("Run/HealthConfig"),
                Load<MineConfig>("Run/MineConfig"), Load<ChestConfig>("Run/ChestConfig"),
                Load<SkillTreeConfig>("Meta/SkillTreeConfig"), Load<EquipmentConfig>("Meta/EquipmentConfig"),
                Load<BossConfig>("Run/BossConfig"), Load<MovementConfig>("Run/MovementConfig"));
        }

        private static T Load<T>(string path) where T : Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(Data + path + ".asset");
            if (asset == null) throw new System.InvalidOperationException("Denge simülasyonu asset'i bulamadı: " + path);
            return asset;
        }

        /// <summary>Odaya yürüyüş süresi (sn): tur başında ve kamptan boss'a.</summary>
        public float WalkSeconds => Movement.walkInDistance / Movement.walkSpeed;

        /// <summary>
        /// Kahraman değerlerini taşıyacak savaş ayarı kopyası. Yalnızca ana iş parçacığında çağrılır
        /// (Object.Instantiate). Kopyayı kullanan her iş parçacığı sefer başında değerlerini yazar.
        /// </summary>
        public HeroCombatConfig CreateCombatCopy()
        {
            var copy = Object.Instantiate(Combat);
            copy.name = Combat.name + " (denge)";
            return copy;
        }

        /// <summary>RunLoadout.Build'in kopyaya yazdığı kahraman değerleri; HeroCombatState ve TapDamage bunları okur.</summary>
        public static void Apply(HeroCombatConfig copy, HeroStats stats)
        {
            copy.tapDamage = stats.TapDamage;
            copy.tapCooldown = stats.TapCooldown;
            copy.critChance = stats.CritChance;
            copy.critMultiplier = stats.CritMultiplier;
            copy.autoAttackFraction = stats.AutoAttackFraction;
            copy.dodgeCooldown = stats.DodgeCooldown;
        }

        /// <summary>Kopyalar hemen yıkılır (EditMode'da Destroy uyarı verir).</summary>
        public static void DestroyCopies(System.Collections.Generic.IEnumerable<HeroCombatConfig> copies)
        {
            foreach (var copy in copies)
            {
                if (copy != null) Object.DestroyImmediate(copy);
            }
        }
    }
}
