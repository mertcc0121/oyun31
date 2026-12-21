using System.IO;
using LastLantern.Progression.Meta;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace LastLantern.Tests.EditMode
{
    /// <summary>
    /// Projedeki gerçek ayar dosyaları GDD bölüm 13 ile aynı mı? TestConfigs'teki değerler koddan
    /// üretilir; bu test diske yazılan asset'leri denetler.
    /// </summary>
    public class MetaAssetsTests
    {
        private const string TreePath = "Assets/_Game/Data/Meta/SkillTreeConfig.asset";
        private const string EquipmentPath = "Assets/_Game/Data/Meta/EquipmentConfig.asset";

        [Test]
        public void TreeAsset_HasTwelveNodes_WithUniqueIds_AndKnownRequirements()
        {
            var tree = AssetDatabase.LoadAssetAtPath<SkillTreeConfig>(TreePath);
            Assert.IsNotNull(tree, "SkillTreeConfig.asset yok");
            Assert.AreEqual(12, tree.nodes.Length);

            var seen = new System.Collections.Generic.HashSet<string>();
            foreach (var node in tree.nodes)
            {
                Assert.IsFalse(string.IsNullOrEmpty(node.id), "kimliksiz düğüm");
                Assert.IsTrue(seen.Add(node.id), $"yinelenen kimlik: {node.id}");
                Assert.IsFalse(string.IsNullOrEmpty(node.displayName), $"{node.id}: adsız");
                Assert.IsFalse(string.IsNullOrEmpty(node.effectText), $"{node.id}: etki açıklaması yok");
                if (string.IsNullOrEmpty(node.requiresId)) continue;
                Assert.IsNotNull(tree.Find(node.requiresId), $"{node.id}: gereksinim {node.requiresId} ağaçta yok");
            }
        }

        [Test]
        public void TreeAsset_MatchesGdd_Totals()
        {
            var tree = AssetDatabase.LoadAssetAtPath<SkillTreeConfig>(TreePath);
            var levels = 0;
            var gold = 0L;
            foreach (var node in tree.nodes)
            {
                levels += node.maxLevel;
                for (var level = 0; level < node.maxLevel; level++) gold += node.Cost(level);
            }

            Assert.AreEqual(74, levels);
            Assert.AreEqual(30497, gold);
        }

        [Test]
        public void TreeAsset_FirstPrices_MatchGdd()
        {
            var tree = AssetDatabase.LoadAssetAtPath<SkillTreeConfig>(TreePath);
            Assert.AreEqual(new[] { 5, 9, 17, 32, 59 }, Prices(tree, "keskin", 5));
            Assert.AreEqual(new[] { 6, 11, 21, 38, 70 }, Prices(tree, "cabuk", 5));
            Assert.AreEqual(new[] { 450, 810, 1458 }, Prices(tree, "ruh", 3));
            Assert.AreEqual(new[] { 4, 7, 14, 25, 47 }, Prices(tree, "beden", 5));
            Assert.AreEqual(new[] { 8, 21, 54 }, Prices(tree, "fitil", 3));
            Assert.AreEqual(new[] { 160, 400 }, Prices(tree, "erzak", 2));
            Assert.AreEqual(new[] { 20, 34, 58 }, Prices(tree, "kazma", 3));
        }

        [Test]
        public void TreeAsset_EffectValues_MatchGdd()
        {
            var tree = AssetDatabase.LoadAssetAtPath<SkillTreeConfig>(TreePath);
            Assert.AreEqual(0.30f, tree.Find("ruh").ValueAt(1), 0.0001f, "Fener Ruhu: tık hasarının %30'u");
            Assert.AreEqual(0.70f, tree.Find("ruh").ValueAt(5), 0.0001f);
            Assert.AreEqual(0.30f, tree.Find("fitil").ValueAt(3), 0.0001f, "Fitil: akma en fazla %30 azalır");
            Assert.AreEqual(0.50f, 1.5f - tree.Find("cabuk").ValueAt(10), 0.0001f, "Çabuk El 10: bekleme 0,5 sn");
        }

        [Test]
        public void EquipmentAsset_MatchesGdd()
        {
            var equipment = AssetDatabase.LoadAssetAtPath<EquipmentConfig>(EquipmentPath);
            Assert.IsNotNull(equipment, "EquipmentConfig.asset yok");
            Assert.AreEqual(20, equipment.swordMaxLevel);
            Assert.AreEqual(3f, equipment.swordDamagePerLevel);
            Assert.AreEqual(10, equipment.armorMaxLevel);
            Assert.AreEqual(0.04f, equipment.armorPerLevel, 0.0001f);
            Assert.AreEqual(0.40f, equipment.armorCap, 0.0001f);

            Assert.AreEqual(10, EquipmentModel.GoldCost(equipment, EquipmentKind.Sword, 0));
            Assert.AreEqual(18, EquipmentModel.GoldCost(equipment, EquipmentKind.Sword, 1));
            Assert.AreEqual(117, EquipmentModel.GoldCost(equipment, EquipmentKind.Sword, 4));
            Assert.AreEqual(2, EquipmentModel.OreCost(equipment, EquipmentKind.Armor, 0));
            Assert.AreEqual(6, EquipmentModel.OreCost(equipment, EquipmentKind.Armor, 4));
        }

        [Test]
        public void TreeAsset_MatchesTheTestConfig()
        {
            // TestConfigs.Tree ile asset aynı olmalı; farklılık olursa birim testleri gerçeği temsil etmez.
            try
            {
                var tree = AssetDatabase.LoadAssetAtPath<SkillTreeConfig>(TreePath);
                var reference = TestConfigs.Tree();
                Assert.AreEqual(reference.nodes.Length, tree.nodes.Length);
                foreach (var node in reference.nodes)
                {
                    var actual = tree.Find(node.id);
                    Assert.IsNotNull(actual, $"asset'te {node.id} yok");
                    Assert.AreEqual(node.maxLevel, actual.maxLevel, node.id);
                    Assert.AreEqual(node.baseCost, actual.baseCost, node.id);
                    Assert.AreEqual(node.growth, actual.growth, node.id);
                    Assert.AreEqual(node.effect, actual.effect, node.id);
                    Assert.AreEqual(node.firstValue, actual.firstValue, 0.0001f, node.id);
                    Assert.AreEqual(node.perLevelValue, actual.perLevelValue, 0.0001f, node.id);
                    Assert.AreEqual(node.requiresId ?? "", actual.requiresId ?? "", node.id);
                    Assert.AreEqual(node.requiresLevel, actual.requiresLevel, node.id);
                }
            }
            finally
            {
                TestConfigs.DestroyAll();
            }
        }

        private static int[] Prices(SkillTreeConfig tree, string id, int count)
        {
            var node = tree.Find(id);
            Assert.IsNotNull(node, id);
            var prices = new int[count];
            for (var level = 0; level < count; level++) prices[level] = node.Cost(level);
            return prices;
        }
    }
}
