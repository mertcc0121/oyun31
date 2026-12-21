using LastLantern.Combat.Hero;
using LastLantern.Progression.Meta;
using LastLantern.UI;
using NUnit.Framework;

namespace LastLantern.Tests.EditMode
{
    /// <summary>Kandil Ağacı ve Demirci ekranlarının metinleri: durum ve fiyat doğru görünsün.</summary>
    public class MetaScreensTests
    {
        private SkillTreeConfig _tree;
        private EquipmentConfig _equipment;
        private HeroCombatConfig _combat;
        private SaveData _state;
        private MetaProgress _meta;

        [SetUp]
        public void SetUp()
        {
            _tree = TestConfigs.Tree();
            _equipment = TestConfigs.Equipment();
            _combat = TestConfigs.Hero();
            _state = SaveData.Fresh();
            _meta = new MetaProgress(_tree, _equipment, _state);
        }

        [TearDown]
        public void TearDown()
        {
            TestConfigs.DestroyAll();
        }

        [Test]
        public void Node_WhenAffordable_ShowsPrice_AndIsBuyable()
        {
            _meta.AddGold(10);
            var sharp = _tree.Find("keskin");

            Assert.AreEqual(NodeState.Buyable, SkillTreeScreen.StateOf(_tree, sharp, _meta));
            var text = SkillTreeScreen.Describe(_tree, sharp, _meta);
            StringAssert.Contains("Keskin Bilek", text);
            StringAssert.Contains("Tık hasarı +%10", text);
            StringAssert.Contains("Seviye 0/10", text);
            StringAssert.EndsWith("5 gold", text);
        }

        [Test]
        public void Node_WhenTooExpensive_ShowsPrice_ButIsNotBuyable()
        {
            var sharp = _tree.Find("keskin");
            Assert.AreEqual(NodeState.TooExpensive, SkillTreeScreen.StateOf(_tree, sharp, _meta));
            StringAssert.EndsWith("5 gold", SkillTreeScreen.Describe(_tree, sharp, _meta));
        }

        [Test]
        public void Node_WhenLocked_ShowsWhatItNeeds()
        {
            var crit = _tree.Find("kritik");
            Assert.AreEqual(NodeState.Locked, SkillTreeScreen.StateOf(_tree, crit, _meta));
            StringAssert.EndsWith("Kilitli: Keskin Bilek 2", SkillTreeScreen.Describe(_tree, crit, _meta));
        }

        [Test]
        public void Node_AtMax_ShowsMax()
        {
            _state.SetTreeLevel("fitil", 3);
            var wick = _tree.Find("fitil");
            Assert.AreEqual(NodeState.Maxed, SkillTreeScreen.StateOf(_tree, wick, _meta));
            StringAssert.Contains("Seviye 3/3", SkillTreeScreen.Describe(_tree, wick, _meta));
            StringAssert.EndsWith("Maks", SkillTreeScreen.Describe(_tree, wick, _meta));
        }

        [Test]
        public void Node_NextLevelPrice_FollowsCurrentLevel()
        {
            _state.SetTreeLevel("keskin", 2);
            _meta.AddGold(100);
            StringAssert.EndsWith("17 gold", SkillTreeScreen.Describe(_tree, _tree.Find("keskin"), _meta));
        }

        [Test]
        public void Branches_AreNamedInTurkish()
        {
            Assert.AreEqual("Savaş", SkillTreeScreen.BranchName(SkillBranch.Combat));
            Assert.AreEqual("Dayanıklılık", SkillTreeScreen.BranchName(SkillBranch.Endurance));
            Assert.AreEqual("Zenginlik", SkillTreeScreen.BranchName(SkillBranch.Wealth));
        }

        [Test]
        public void Smith_ShowsEffectLevelAndBothCosts()
        {
            _state.swordLevel = 3;
            _state.armorLevel = 2;

            var sword = SmithScreen.Describe(_equipment, EquipmentKind.Sword, _meta, _combat.tapDamage);
            StringAssert.Contains("Kılıç", sword);
            StringAssert.Contains("Tık hasarı 15", sword);
            StringAssert.Contains("Seviye 3/20", sword);
            StringAssert.EndsWith("63 gold + 4 ore", sword);

            var armor = SmithScreen.Describe(_equipment, EquipmentKind.Armor, _meta, _combat.tapDamage);
            StringAssert.Contains("Zırh", armor);
            StringAssert.Contains("Alınan hasar −%8", armor);
            StringAssert.EndsWith("34 gold + 3 ore", armor);
        }

        [Test]
        public void Smith_AtMax_ShowsMaxEffect_AndMax()
        {
            _state.armorLevel = 10;
            var armor = SmithScreen.Describe(_equipment, EquipmentKind.Armor, _meta, _combat.tapDamage);
            StringAssert.Contains("Alınan hasar −%40", armor);
            StringAssert.Contains("Seviye 10/10", armor);
            StringAssert.EndsWith("Maks", armor);
        }

        [Test]
        public void Smith_WithoutArmor_SaysSo_InsteadOfMinusZeroPercent()
        {
            var armor = SmithScreen.Describe(_equipment, EquipmentKind.Armor, _meta, _combat.tapDamage);
            StringAssert.Contains("Hasar azalması yok", armor);
            StringAssert.DoesNotContain("−%0", armor);
        }

        [Test]
        public void Smith_CanBuy_NeedsBothCurrencies()
        {
            _meta.AddGold(10);
            Assert.IsFalse(_meta.CanBuy(EquipmentKind.Sword), "ore yok");
            _meta.AddOre(2);
            Assert.IsTrue(_meta.CanBuy(EquipmentKind.Sword));
        }
    }
}
