using System.Linq;
using LastLantern.Core.Rooms;
using NUnit.Framework;

namespace LastLantern.Tests.EditMode
{
    public class MineModelTests
    {
        private MineConfig _config;

        [SetUp]
        public void SetUp()
        {
            _config = TestConfigs.Mine();
        }

        [TearDown]
        public void TearDown()
        {
            TestConfigs.DestroyAll();
        }

        [Test]
        public void Vein_BreaksOnFourthTap_AndGivesOre()
        {
            Assert.AreEqual(4, MineModel.TapsPerVein(_config));
            var mine = new MineModel(3, 12f, 3f, 1);
            Assert.AreEqual(0, mine.Hit(0));
            Assert.AreEqual(0, mine.Hit(0));
            Assert.AreEqual(0, mine.Hit(0));
            Assert.AreEqual(1, mine.Hit(0));
            Assert.IsTrue(mine.IsBroken(0));
            Assert.AreEqual(0, mine.Hit(0), "kırık damar tekrar ore vermez");
            Assert.AreEqual(1, mine.OreMined);
        }

        [Test]
        public void AllBroken_AfterEveryVein()
        {
            var mine = new MineModel(2, 12f, 3f, 2);
            for (var i = 0; i < 4; i++) { mine.Hit(0); mine.Hit(1); }
            Assert.IsTrue(mine.AllBroken);
            Assert.AreEqual(4, mine.OreMined);
        }

        [Test]
        public void InvalidVein_DoesNothing()
        {
            var mine = new MineModel(3, 12f, 3f, 1);
            Assert.AreEqual(0, mine.Hit(-1));
            Assert.AreEqual(0, mine.Hit(3));
            Assert.AreEqual(0, mine.Broken);
        }

        [TestCase(1, 1)]
        [TestCase(9, 1)]
        [TestCase(10, 2)]
        [TestCase(25, 3)]
        public void OrePerVein_GrowsEveryTenTurns(int turn, int ore)
        {
            Assert.AreEqual(ore, MineModel.OreFor(_config, turn));
        }

        [Test]
        public void Plan_VeinCountInRange_DistinctCells_AndRepeatable()
        {
            for (var seed = 1; seed <= 200; seed++)
            {
                var plan = MineModel.Plan(_config, seed, 6, 1);
                Assert.That(plan.Cells.Count, Is.InRange(3, 5));
                Assert.AreEqual(plan.Cells.Count, plan.Cells.Distinct().Count());
                CollectionAssert.AreEqual(plan.Cells, MineModel.Plan(_config, seed, 6, 1).Cells);
            }
        }
    }
}
