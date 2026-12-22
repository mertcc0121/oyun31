using LastLantern.Combat.Hero;
using LastLantern.Core.Health;
using LastLantern.Core.Rooms;
using UnityEngine;

namespace LastLantern.Progression.Meta
{
    /// <summary>
    /// Bir seferin hazırlığı: kaydı okur, kahraman değerlerini (HeroStats) kurar ve o sefer için geçerli
    /// ayar kopyalarını oluşturur. Asset'ler değişmez; sahne sistemleri RunLoadout.Current'teki kopyaları okur.
    /// Sefer bitince bankayı güncellemek için de kullanılır (Meta, Save).
    /// Statik Current otomatik temizlenmez; ResetOnPlay onu Play Mode başında sıfırlar.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public sealed class RunLoadout
    {
        /// <summary>Sandık yeşil bölgesinin en yüksek genişliği (yayın oranı).</summary>
        private const float MaxChestZoneWidth = 0.95f;

        public static RunLoadout Current { get; set; }

        public SaveData Save { get; }
        public MetaProgress Meta { get; }
        public HeroStats Stats { get; }

        /// <summary>Sefer için geçerli ayar kopyaları: yükseltmeler uygulanmış, yükseltmesiz alanlar aynı.</summary>
        public HeroCombatConfig Combat { get; }
        public HealthConfig Health { get; }
        public ChestConfig Chest { get; }

        private RunLoadout(SaveData save, MetaProgress meta, HeroStats stats,
            HeroCombatConfig combat, HealthConfig health, ChestConfig chest)
        {
            Save = save;
            Meta = meta;
            Stats = stats;
            Combat = combat;
            Health = health;
            Chest = chest;
        }

        public static RunLoadout Build(HeroCombatConfig combat, HealthConfig health, MineConfig mine, ChestConfig chest,
            SkillTreeConfig tree, EquipmentConfig equipment, SaveData save)
        {
            var stats = HeroStatsBuilder.Build(combat, health, mine, tree, equipment, save);

            var runCombat = Object.Instantiate(combat);
            runCombat.name = combat.name + " (sefer)";
            runCombat.tapDamage = stats.TapDamage;
            runCombat.tapCooldown = stats.TapCooldown;
            runCombat.critChance = stats.CritChance;
            runCombat.critMultiplier = stats.CritMultiplier;
            runCombat.autoAttackFraction = stats.AutoAttackFraction;
            runCombat.dodgeCooldown = stats.DodgeCooldown;

            var runHealth = Object.Instantiate(health);
            runHealth.name = health.name + " (sefer)";
            runHealth.maxHealth = stats.MaxHealth;
            runHealth.armor = stats.Armor;
            runHealth.hpDrainPerSecond = stats.DrainPerSecond;
            runHealth.startingPotions = stats.StartingPotions;

            var runChest = Object.Instantiate(chest);
            runChest.name = chest.name + " (sefer)";
            runChest.greenWidth = Mathf.Min(MaxChestZoneWidth, chest.greenWidth * stats.ChestZone);

            return new RunLoadout(save, new MetaProgress(tree, equipment, save), stats, runCombat, runHealth, runChest);
        }

        /// <summary>Ayar kopyalarını bırakır; sahne kapanırken çağrılır.</summary>
        public void Release()
        {
            if (Combat != null) Object.Destroy(Combat);
            if (Health != null) Object.Destroy(Health);
            if (Chest != null) Object.Destroy(Chest);
        }

        // Domain reload kapalıyken önceki Play Mode oturumundan kalmasın.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnPlay()
        {
            Current = null;
        }
    }
}
