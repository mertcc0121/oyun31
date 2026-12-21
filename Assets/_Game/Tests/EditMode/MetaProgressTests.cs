using LastLantern.Progression.Meta;
using NUnit.Framework;

namespace LastLantern.Tests.EditMode
{
    /// <summary>Satın alma ve "en ucuz yükseltme" seçimi (Kandil Ağacı + Demirci).</summary>
    public class MetaProgressTests
    {
        private SkillTreeConfig _tree;
        private EquipmentConfig _equipment;
        private SaveData _state;
        private MetaProgress _meta;

        [SetUp]
        public void SetUp()
        {
            _tree = TestConfigs.Tree();
            _equipment = TestConfigs.Equipment();
            _state = SaveData.Fresh();
            _meta = new MetaProgress(_tree, _equipment, _state);
        }

        [TearDown]
        public void TearDown()
        {
            TestConfigs.DestroyAll();
        }

        [Test]
        public void BuyNode_DeductsGold_AndRaisesLevel()
        {
            _meta.AddGold(100);
            Assert.AreEqual(0, _meta.Level("keskin"));
            Assert.IsTrue(_meta.TryBuy("keskin"));

            Assert.AreEqual(95, _meta.Gold, "ilk seviye 5 gold");
            Assert.AreEqual(1, _meta.Level("keskin"));
            Assert.AreEqual(9, _meta.Cost("keskin"), "sonraki seviye 9 gold");
            Assert.IsTrue(_meta.TryBuy("keskin"));
            Assert.AreEqual(2, _meta.Level("keskin"));
            Assert.AreEqual(86, _meta.Gold);
        }

        [Test]
        public void BuyNode_WithoutEnoughGold_Fails_AndChangesNothing()
        {
            _meta.AddGold(4);
            Assert.IsFalse(_meta.CanBuy("keskin"));
            Assert.IsFalse(_meta.TryBuy("keskin"));
            Assert.AreEqual(4, _meta.Gold);
            Assert.AreEqual(0, _meta.Level("keskin"));
        }

        [Test]
        public void BuyNode_WhileLocked_Fails()
        {
            _meta.AddGold(1000);
            Assert.IsFalse(_meta.RequirementMet("kritik"), "Keskin Bilek 2 gerek");
            Assert.IsFalse(_meta.TryBuy("kritik"));
            Assert.AreEqual(1000, _meta.Gold);
            Assert.AreEqual(0, _meta.Level("kritik"));
        }

        [Test]
        public void BuyNode_AtMaxLevel_Fails()
        {
            _state.SetTreeLevel("fitil", 3);
            _meta.AddGold(1000);
            Assert.IsTrue(_meta.IsMaxed("fitil"));
            Assert.IsFalse(_meta.TryBuy("fitil"));
            Assert.AreEqual(1000, _meta.Gold);
        }

        [Test]
        public void BuyNode_WithUnknownId_Fails()
        {
            _meta.AddGold(1000);
            Assert.IsFalse(_meta.TryBuy("yok"));
            Assert.AreEqual(1000, _meta.Gold);
        }

        [Test]
        public void BuySword_NeedsGoldAndOre()
        {
            _meta.AddGold(10);
            Assert.IsFalse(_meta.TryBuy(EquipmentKind.Sword), "ore yok");

            _meta.AddOre(1);
            Assert.IsFalse(_meta.TryBuy(EquipmentKind.Sword), "1 ore yetmez, 2 gerek");

            _meta.AddOre(1);
            Assert.IsTrue(_meta.TryBuy(EquipmentKind.Sword), "10 gold + 2 ore");
            Assert.AreEqual(0, _meta.Gold);
            Assert.AreEqual(0, _meta.Ore);
            Assert.AreEqual(1, _meta.Level(EquipmentKind.Sword));
            Assert.AreEqual(9f, _meta.SwordDamage(6f), 0.0001f, "6 + 3");
        }

        [Test]
        public void BuyArmor_RaisesArmor_AndStopsAtMax()
        {
            _state.armorLevel = 10;
            _meta.AddGold(10000);
            _meta.AddOre(1000);
            Assert.IsTrue(_meta.IsMaxed(EquipmentKind.Armor));
            Assert.IsFalse(_meta.TryBuy(EquipmentKind.Armor));
            Assert.AreEqual(0.40f, _meta.Armor(0f), 0.0001f);
        }

        [Test]
        public void CheapestUpgrade_OnFreshSave_IsTheCheapestNode()
        {
            Assert.AreEqual(4, _meta.CheapestUpgradeGoldCost(), "Sağlam Beden 4 gold; Demirci 10 gold");
        }

        [Test]
        public void CheapestUpgrade_SkipsLockedNodes()
        {
            _state.SetTreeLevel("keskin", 10);
            _state.SetTreeLevel("cabuk", 10);
            _state.SetTreeLevel("beden", 10);
            _state.SetTreeLevel("fitil", 3);
            _state.SetTreeLevel("altin", 10);
            _meta.AddOre(0);

            // Elde kalanlar: kritik 32 (açık), ruh 450, nefes 48, çevik 40, erzak 160, kazma 20, sandık 32; Demirci ore yetmediği için sayılmaz.
            Assert.AreEqual(20, _meta.CheapestUpgradeGoldCost());
        }

        [Test]
        public void CheapestUpgrade_CountsSmith_OnlyWhenOreIsEnough()
        {
            foreach (var node in _tree.nodes) _state.SetTreeLevel(node.id, node.maxLevel);
            Assert.AreEqual(-1, _meta.CheapestUpgradeGoldCost(), "ore yoksa alınabilir yükseltme yok");

            _meta.AddOre(2);
            Assert.AreEqual(10, _meta.CheapestUpgradeGoldCost(), "kılıç ya da zırh: 10 gold");
        }

        [Test]
        public void CheapestUpgrade_IsMinusOne_WhenEverythingIsMaxed()
        {
            foreach (var node in _tree.nodes) _state.SetTreeLevel(node.id, node.maxLevel);
            _state.swordLevel = 20;
            _state.armorLevel = 10;
            Assert.AreEqual(-1, _meta.CheapestUpgradeGoldCost());
        }

        [Test]
        public void Progress_ReportsTreeTotals()
        {
            _state.SetTreeLevel("beden", 3);
            Assert.AreEqual(3, _meta.TotalTreeLevels);
            Assert.AreEqual(74, _meta.TotalTreeMaxLevels);
        }
    }
}
