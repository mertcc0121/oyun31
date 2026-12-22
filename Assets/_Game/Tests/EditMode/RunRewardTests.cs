using LastLantern.Progression.Meta;
using NUnit.Framework;

namespace LastLantern.Tests.EditMode
{
    /// <summary>Sefer sonu ödülü ve yükseltme garantisi (GDD bölüm 8).</summary>
    public class RunRewardTests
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
        public void Settle_BanksRunGold_TurnBonus_AndOre()
        {
            _meta.AddGold(50);
            var result = RunReward.Settle(_meta, runGold: 20, turnBonus: 12, runOre: 3, guarantee: true);

            Assert.AreEqual(82, _meta.Gold, "50 + 20 + 12");
            Assert.AreEqual(3, _meta.Ore);
            Assert.AreEqual(0, result.KandilBonus, "en ucuz yükseltmeye zaten yetiyor");
            Assert.AreEqual(32, result.TotalGold);
        }

        [Test]
        public void Guarantee_TopsBankUpToCheapestUpgrade()
        {
            var result = RunReward.Settle(_meta, runGold: 0, turnBonus: 0, runOre: 0, guarantee: true);

            Assert.AreEqual(4, result.KandilBonus, "banka 0, en ucuz yükseltme 4 gold");
            Assert.AreEqual(4, _meta.Gold);
            Assert.IsTrue(_meta.CanBuy("beden"), "garantiden sonra en az bir yükseltme alınabilir");
        }

        [Test]
        public void Guarantee_AddsOnlyTheMissingPart()
        {
            var result = RunReward.Settle(_meta, runGold: 2, turnBonus: 0, runOre: 0, guarantee: true);

            Assert.AreEqual(2, result.KandilBonus, "2 gold vardı, 4'e tamamlanır");
            Assert.AreEqual(4, _meta.Gold);
            Assert.AreEqual(2, result.RunGold);
        }

        [Test]
        public void Guarantee_UsesCheapestAvailable_AfterPurchase()
        {
            // Keskin Bilek, Çabuk El ve Altın Avcısı dolu: geriye kalan en ucuz düğüm Sağlam Beden (4 gold).
            _state.SetTreeLevel("keskin", 10);
            _state.SetTreeLevel("cabuk", 10);
            _state.SetTreeLevel("altin", 10);
            _meta.AddGold(4);
            Assert.IsTrue(_meta.TryBuy("beden"));
            Assert.AreEqual(0, _meta.Gold);
            Assert.AreEqual(7, _meta.CheapestUpgradeGoldCost(), "Sağlam Beden'in sıradaki seviyesi 7 gold");

            var result = RunReward.Settle(_meta, runGold: 5, turnBonus: 0, runOre: 0, guarantee: true);
            Assert.AreEqual(2, result.KandilBonus);
            Assert.AreEqual(7, _meta.Gold);
        }

        [Test]
        public void Guarantee_SkipsSmith_WhenOreIsNotEnough()
        {
            foreach (var node in _tree.nodes) _state.SetTreeLevel(node.id, node.maxLevel);

            var result = RunReward.Settle(_meta, runGold: 0, turnBonus: 0, runOre: 0, guarantee: true);
            Assert.AreEqual(0, result.KandilBonus, "ore yetmediği için alınabilir yükseltme yok");

            var withOre = RunReward.Settle(_meta, runGold: 0, turnBonus: 0, runOre: 5, guarantee: true);
            Assert.AreEqual(10, withOre.KandilBonus, "ore artık yetiyor: kılıç 10 gold");
            Assert.AreEqual(10, _meta.Gold);
        }

        [Test]
        public void Guarantee_DoesNothing_WhenEverythingIsMaxed()
        {
            foreach (var node in _tree.nodes) _state.SetTreeLevel(node.id, node.maxLevel);
            _state.swordLevel = 20;
            _state.armorLevel = 10;

            var result = RunReward.Settle(_meta, runGold: 7, turnBonus: 6, runOre: 1, guarantee: true);
            Assert.AreEqual(0, result.KandilBonus);
            Assert.AreEqual(13, _meta.Gold);
        }

        [Test]
        public void Settlement_Total_IsTheSumOfItsParts()
        {
            var result = RunReward.Settle(_meta, runGold: 3, turnBonus: 12, runOre: 0, guarantee: true);
            Assert.AreEqual(result.RunGold + result.TurnBonus + result.KandilBonus, result.TotalGold);
            Assert.AreEqual(_meta.Gold, result.BankGold);
        }

        [Test]
        public void NegativeInput_NeverTakesFromTheBank()
        {
            var result = RunReward.Settle(_meta, runGold: -5, turnBonus: -5, runOre: 0, guarantee: true);
            Assert.AreEqual(4, result.KandilBonus);
            Assert.AreEqual(4, _meta.Gold, "eksiler bankadan düşmez, garanti 4 gold'a tamamlar");
            Assert.AreEqual(0, _meta.Ore);
        }

        private RunSettlement Run(int turn, bool abandoned = false)
        {
            // Tur ödülü (en çok 60 gold) en ucuz yükseltmeye yetmesin: ucuz düğümler dolu, kalanlar pahalı.
            foreach (var node in _tree.nodes) _state.SetTreeLevel(node.id, node.maxLevel);
            _state.SetTreeLevel("beden", 8);
            _state.gold = 0;
            return RunReward.SettleRun(_meta, TestConfigs.Run(), runGold: 5, runOre: 0, turn: turn, abandoned: abandoned);
        }

        private void AssertNoGuarantee(RunSettlement result, int turn)
        {
            Assert.AreEqual(0, result.KandilBonus, "garanti işlemez");
            Assert.AreEqual(5 + turn * 6, _meta.Gold, "normal kazanç yine bankada");
        }

        private void AssertGuarantee(RunSettlement result)
        {
            Assert.Greater(result.KandilBonus, 0, "garanti işler");
            Assert.AreEqual(_meta.CheapestUpgradeGoldCost(), _meta.Gold);
        }

        [Test]
        public void Guarantee_FirstRun_AppliesWithoutABestTurn()
        {
            AssertGuarantee(Run(1));
            Assert.AreEqual(1, _state.bestTurn);
        }

        [TestCase(10)]
        [TestCase(9)]
        [TestCase(11)]
        public void Guarantee_AppliesUpToOneTurnBehindTheBest(int turn)
        {
            _state.bestTurn = 10;
            AssertGuarantee(Run(turn));
            Assert.AreEqual(System.Math.Max(10, turn), _state.bestTurn, "en iyi tur düşmez");
        }

        [TestCase(8)]
        [TestCase(1)]
        public void Guarantee_DoesNotApplyTwoOrMoreTurnsBehindTheBest(int turn)
        {
            _state.bestTurn = 10;
            AssertNoGuarantee(Run(turn), turn);
            Assert.AreEqual(10, _state.bestTurn);
        }

        [TestCase(0, 1)]
        [TestCase(10, 10)]
        [TestCase(10, 12)]
        public void Guarantee_NeverAppliesToAnAbandonedRun(int best, int turn)
        {
            _state.bestTurn = best;
            AssertNoGuarantee(Run(turn, abandoned: true), turn);
            Assert.AreEqual(System.Math.Max(best, turn), _state.bestTurn, "ulaşılan tur yine kaydedilir");
        }
    }
}
