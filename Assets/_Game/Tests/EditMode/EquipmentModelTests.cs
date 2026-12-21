using LastLantern.Progression.Meta;
using NUnit.Framework;

namespace LastLantern.Tests.EditMode
{
    /// <summary>Demirci: fiyat eğrisi, kılıç hasarı ve zırh oranı (GDD bölüm 13).</summary>
    public class EquipmentModelTests
    {
        private EquipmentConfig _config;

        [SetUp]
        public void SetUp()
        {
            _config = TestConfigs.Equipment();
        }

        [TearDown]
        public void TearDown()
        {
            TestConfigs.DestroyAll();
        }

        private static readonly int[] GoldSteps = { 10, 18, 34, 63, 117, 217, 401, 742, 1372, 2538 };
        private static readonly int[] OreSteps = { 2, 3, 3, 4, 6, 7, 10, 13, 16, 21 };

        [Test]
        public void FirstPrices_MatchGdd([Range(0, 9)] int step)
        {
            Assert.AreEqual(GoldSteps[step], EquipmentModel.GoldCost(_config, EquipmentKind.Sword, step), $"kılıç {step} → {step + 1} gold");
            Assert.AreEqual(OreSteps[step], EquipmentModel.OreCost(_config, EquipmentKind.Sword, step), $"kılıç {step} → {step + 1} ore");
            Assert.AreEqual(GoldSteps[step], EquipmentModel.GoldCost(_config, EquipmentKind.Armor, step), "zırh fiyatı kılıçla aynı");
            Assert.AreEqual(OreSteps[step], EquipmentModel.OreCost(_config, EquipmentKind.Armor, step));
        }

        [Test]
        public void MaxLevels_AreTwentyForSword_AndTenForArmor()
        {
            Assert.AreEqual(20, EquipmentModel.MaxLevel(_config, EquipmentKind.Sword));
            Assert.AreEqual(10, EquipmentModel.MaxLevel(_config, EquipmentKind.Armor));
        }

        [TestCase(0, 6f)]
        [TestCase(1, 9f)]
        [TestCase(2, 12f)]
        [TestCase(20, 66f)]
        public void Sword_AddsThreeDamagePerLevel(int level, float expected)
        {
            Assert.AreEqual(expected, EquipmentModel.SwordDamage(_config, 6f, level), 0.0001f);
        }

        [TestCase(0, 0f)]
        [TestCase(1, 0.04f)]
        [TestCase(5, 0.20f)]
        [TestCase(10, 0.40f)]
        [TestCase(15, 0.40f)]
        public void Armor_ReducesDamageFourPercentPerLevel_CappedAtForty(int level, float expected)
        {
            Assert.AreEqual(expected, EquipmentModel.Armor(_config, 0f, level), 0.0001f);
        }

        [Test]
        public void Armor_AddsToBaseArmor_ThenCaps()
        {
            Assert.AreEqual(0.28f, EquipmentModel.Armor(_config, 0.20f, 2), 0.0001f, "taban %20 + 2 seviye × %4");
            Assert.AreEqual(0.40f, EquipmentModel.Armor(_config, 0.30f, 5), 0.0001f, "üst sınır %40");
        }

        [Test]
        public void MaxedEquipment_CostsNothing()
        {
            Assert.IsTrue(EquipmentModel.IsMaxed(_config, EquipmentKind.Armor, 10));
            Assert.AreEqual(0, EquipmentModel.GoldCost(_config, EquipmentKind.Armor, 10));
            Assert.AreEqual(0, EquipmentModel.OreCost(_config, EquipmentKind.Armor, 10));
        }
    }
}
