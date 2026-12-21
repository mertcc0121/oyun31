using LastLantern.Progression.Meta;
using NUnit.Framework;

namespace LastLantern.Tests.EditMode
{
    /// <summary>Kandil Ağacı fiyatları, gereksinimleri ve etkileri (GDD bölüm 13).</summary>
    public class SkillTreeModelTests
    {
        private SkillTreeConfig _tree;
        private SaveData _state;

        [SetUp]
        public void SetUp()
        {
            _tree = TestConfigs.Tree();
            _state = SaveData.Fresh();
        }

        [TearDown]
        public void TearDown()
        {
            TestConfigs.DestroyAll();
        }

        [TestCase("keskin", new[] { 5, 9, 17, 32, 59 })]
        [TestCase("cabuk", new[] { 6, 11, 21, 38, 70 })]
        [TestCase("kritik", new[] { 32, 59, 110, 203 })]
        [TestCase("ruh", new[] { 450, 810, 1458 })]
        [TestCase("beden", new[] { 4, 7, 14, 25, 47 })]
        [TestCase("fitil", new[] { 8, 21, 54 })]
        [TestCase("nefes", new[] { 48, 89, 164 })]
        [TestCase("cevik", new[] { 40, 72, 130 })]
        [TestCase("erzak", new[] { 160, 400 })]
        [TestCase("altin", new[] { 8, 15, 27, 51, 94 })]
        [TestCase("kazma", new[] { 20, 34, 58 })]
        [TestCase("sandik", new[] { 32, 58, 104 })]
        public void FirstPrices_MatchGdd(string id, int[] expected)
        {
            var node = _tree.Find(id);
            for (var level = 0; level < expected.Length; level++)
            {
                Assert.AreEqual(expected[level], node.Cost(level), $"{id} seviye {level} → {level + 1}");
            }
        }

        [Test]
        public void HalfWayPrice_RoundsToEven_LikeGdd()
        {
            // 10 × 1,85 = 18,5; GDD 18 der. Float gösterim hatası (1,85000002) sonucu 19'a çevirmemeli.
            Assert.AreEqual(18, UpgradeCost.Price(10, 1.85f, 1));
            Assert.AreEqual(0, UpgradeCost.Price(0, 1.85f, 3), "taban 0 ise fiyat 0");
            Assert.AreEqual(7, UpgradeCost.Price(7, 1.85f, 0), "seviye 0'da fiyat tabanın kendisi");
        }

        [Test]
        public void WholeTree_IsSeventyFourLevels_AndThirtyThousandFourHundredNinetySevenGold()
        {
            var levels = SkillTreeModel.TotalMaxLevels(_tree);
            var gold = 0;
            foreach (var node in _tree.nodes)
            {
                for (var level = 0; level < node.maxLevel; level++) gold += node.Cost(level);
            }

            Assert.AreEqual(12, _tree.nodes.Length);
            Assert.AreEqual(74, levels);
            Assert.AreEqual(30497, gold);
        }

        [Test]
        public void Node_WithoutRequirement_IsAvailableFromTheStart()
        {
            var node = _tree.Find("beden");
            Assert.IsTrue(SkillTreeModel.IsAvailable(_tree, node, _state));
            Assert.AreEqual(4, SkillTreeModel.Cost(node, _state));
        }

        [Test]
        public void Node_WithRequirement_IsLockedUntilItIsMet()
        {
            var node = _tree.Find("kritik");
            Assert.IsFalse(SkillTreeModel.IsAvailable(_tree, node, _state), "Keskin Bilek 2 gerek");

            _state.SetTreeLevel("keskin", 1);
            Assert.IsFalse(SkillTreeModel.RequirementMet(_tree, node, _state));

            _state.SetTreeLevel("keskin", 2);
            Assert.IsTrue(SkillTreeModel.RequirementMet(_tree, node, _state));
            Assert.IsTrue(SkillTreeModel.IsAvailable(_tree, node, _state));
        }

        [Test]
        public void Node_AtMaxLevel_IsNotAvailable()
        {
            var node = _tree.Find("fitil");
            _state.SetTreeLevel("fitil", node.maxLevel);
            Assert.IsTrue(SkillTreeModel.IsMaxed(node, _state.TreeLevel("fitil")));
            Assert.IsFalse(SkillTreeModel.IsAvailable(_tree, node, _state));
        }

        [Test]
        public void Effect_IsZeroAtLevelZero_AndGrowsPerLevel()
        {
            var sharp = _tree.Find("keskin");
            Assert.AreEqual(0f, sharp.ValueAt(0));
            Assert.AreEqual(0.10f, sharp.ValueAt(1), 0.0001f);
            Assert.AreEqual(0.50f, sharp.ValueAt(5), 0.0001f);

            var lantern = _tree.Find("ruh");
            Assert.AreEqual(0f, lantern.ValueAt(0));
            Assert.AreEqual(0.30f, lantern.ValueAt(1), 0.0001f, "Fener Ruhu 1. seviyede tık hasarının %30'u");
            Assert.AreEqual(0.40f, lantern.ValueAt(2), 0.0001f);
            Assert.AreEqual(0.70f, lantern.ValueAt(5), 0.0001f);
        }

        [Test]
        public void TotalLevels_CountsOnlyOwnedLevels()
        {
            _state.SetTreeLevel("beden", 3);
            _state.SetTreeLevel("altin", 2);
            Assert.AreEqual(5, SkillTreeModel.TotalLevels(_tree, _state));
        }

        [Test]
        public void MissingNode_IsNeverAvailable_AndCostsNothing()
        {
            Assert.IsNull(_tree.Find("yok"));
            Assert.IsFalse(SkillTreeModel.IsAvailable(_tree, null, _state));
            Assert.AreEqual(0, SkillTreeModel.Cost(null, _state));
        }
    }
}
