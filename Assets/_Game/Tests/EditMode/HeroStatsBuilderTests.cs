using LastLantern.Combat.Hero;
using LastLantern.Core.Health;
using LastLantern.Core.Rooms;
using LastLantern.Progression.Meta;
using NUnit.Framework;

namespace LastLantern.Tests.EditMode
{
    /// <summary>Kılıç, zırh ve Kandil Ağacı'nın sefer değerlerine etkisi (GDD bölüm 13).</summary>
    public class HeroStatsBuilderTests
    {
        private HeroCombatConfig _combat;
        private HealthConfig _health;
        private MineConfig _mine;
        private SkillTreeConfig _tree;
        private EquipmentConfig _equipment;
        private SaveData _state;

        [SetUp]
        public void SetUp()
        {
            _combat = TestConfigs.Hero();
            _health = TestConfigs.Health();
            _mine = TestConfigs.Mine();
            _tree = TestConfigs.Tree();
            _equipment = TestConfigs.Equipment();
            _state = SaveData.Fresh();
        }

        [TearDown]
        public void TearDown()
        {
            TestConfigs.DestroyAll();
        }

        private HeroStats Build()
        {
            return HeroStatsBuilder.Build(_combat, _health, _mine, _tree, _equipment, _state);
        }

        [Test]
        public void FreshSave_GivesBaseValues()
        {
            var stats = Build();
            Assert.AreEqual(6f, stats.TapDamage, 0.0001f);
            Assert.AreEqual(1.5f, stats.TapCooldown, 0.0001f);
            Assert.AreEqual(0f, stats.CritChance, 0.0001f);
            Assert.AreEqual(0f, stats.AutoAttackFraction, 0.0001f, "Fener Ruhu alınmadan oto-atak kapalı");
            Assert.AreEqual(1.5f, stats.DodgeCooldown, 0.0001f);
            Assert.AreEqual(40f, stats.MaxHealth, 0.0001f);
            Assert.AreEqual(0f, stats.Armor, 0.0001f);
            Assert.AreEqual(1f, stats.DrainPerSecond, 0.0001f);
            Assert.AreEqual(0f, stats.RegenPerTurn, 0.0001f);
            Assert.AreEqual(0, stats.StartingPotions);
            Assert.AreEqual(1f, stats.GoldMultiplier, 0.0001f);
            Assert.AreEqual(3f, stats.PickPower, 0.0001f);
            Assert.AreEqual(1f, stats.ChestZone, 0.0001f);
        }

        [Test]
        public void Sword_AndKeskinBilek_RaiseTapDamage()
        {
            _state.swordLevel = 2;
            _state.SetTreeLevel("keskin", 3);
            var stats = Build();
            Assert.AreEqual((6f + 2f * 3f) * 1.30f, stats.TapDamage, 0.0001f, "(6 + kılıç 6) × 1,3");
        }

        [Test]
        public void CabukEl_ShortensTapCooldown_ToTheFloor()
        {
            _state.SetTreeLevel("cabuk", 5);
            Assert.AreEqual(1.0f, Build().TapCooldown, 0.0001f);

            _state.SetTreeLevel("cabuk", 10);
            Assert.AreEqual(0.5f, Build().TapCooldown, 0.0001f, "en düşük 0,5 sn");

            _state.SetTreeLevel("cabuk", 15);
            Assert.AreEqual(0.5f, Build().TapCooldown, 0.0001f, "0,5'in altına inmez");
        }

        [Test]
        public void Fitil_ReducesDrain_ByTenPercentPerLevel()
        {
            _state.SetTreeLevel("fitil", 1);
            Assert.AreEqual(0.9f, Build().DrainPerSecond, 0.0001f);

            _state.SetTreeLevel("fitil", 3);
            Assert.AreEqual(0.7f, Build().DrainPerSecond, 0.0001f, "en fazla %30 azalır; akma hiç kapanmaz");
        }

        [Test]
        public void FenerRuhu_UnlocksAutoAttack_AndGrowsPerLevel()
        {
            _state.SetTreeLevel("ruh", 1);
            var first = Build();
            Assert.AreEqual(0.30f, first.AutoAttackFraction, 0.0001f);
            Assert.AreEqual(1.5f, first.TapCooldown, 0.0001f, "oto-atak tık bekleme süresini değiştirmez");

            _state.SetTreeLevel("ruh", 5);
            Assert.AreEqual(0.70f, Build().AutoAttackFraction, 0.0001f, "%30 + %10 × 4");
        }

        [Test]
        public void AutoAttackDamage_IsAFractionOfTapDamage()
        {
            _state.swordLevel = 2;
            _state.SetTreeLevel("ruh", 2);
            var stats = Build();

            // HeroCombat'in kullandığı hesap: TapDamage.Auto(config) = tık hasarı × oran.
            var runCombat = TestConfigs.Hero(autoAttackFraction: stats.AutoAttackFraction);
            runCombat.tapDamage = stats.TapDamage;
            Assert.AreEqual(12f * 0.40f, TapDamage.Auto(runCombat), 0.0001f);
        }

        [Test]
        public void SaglamBeden_AddsMaxHealth_AndNefesRegenerates()
        {
            _state.SetTreeLevel("beden", 4);
            _state.SetTreeLevel("nefes", 2);
            var stats = Build();
            Assert.AreEqual(80f, stats.MaxHealth, 0.0001f);
            Assert.AreEqual(4f, stats.RegenPerTurn, 0.0001f);
        }

        [Test]
        public void Armor_FromSmith_ReducesDamage()
        {
            _state.armorLevel = 5;
            Assert.AreEqual(0.20f, Build().Armor, 0.0001f);
        }

        [Test]
        public void WealthNodes_RaiseGoldPickaxeAndChestZone()
        {
            _state.SetTreeLevel("altin", 3);
            _state.SetTreeLevel("kazma", 2);
            _state.SetTreeLevel("sandik", 1);
            var stats = Build();
            Assert.AreEqual(1.30f, stats.GoldMultiplier, 0.0001f);
            Assert.AreEqual(5f, stats.PickPower, 0.0001f);
            Assert.AreEqual(1.15f, stats.ChestZone, 0.0001f);
        }

        [Test]
        public void CevikAdim_ShortensDodgeCooldown()
        {
            _state.SetTreeLevel("cevik", 3);
            Assert.AreEqual(0.9f, Build().DodgeCooldown, 0.0001f);
        }

        [Test]
        public void Erzak_AddsStartingPotions()
        {
            _state.SetTreeLevel("erzak", 2);
            Assert.AreEqual(2, Build().StartingPotions);
        }

        [Test]
        public void KritikGoz_AddsCritChance()
        {
            _state.SetTreeLevel("kritik", 4);
            Assert.AreEqual(0.12f, Build().CritChance, 0.0001f);
        }

        [Test]
        public void UnknownNodeInSave_IsIgnored()
        {
            _state.SetTreeLevel("eski_dugum", 5);
            var stats = Build();
            Assert.AreEqual(6f, stats.TapDamage, 0.0001f);
            Assert.AreEqual(40f, stats.MaxHealth, 0.0001f);
        }

        [Test]
        public void MissingTree_GivesBaseValues()
        {
            var stats = HeroStatsBuilder.Build(_combat, _health, _mine, null, _equipment, _state);
            Assert.AreEqual(6f, stats.TapDamage, 0.0001f);
            Assert.AreEqual(0f, stats.AutoAttackFraction, 0.0001f);
        }
    }
}
