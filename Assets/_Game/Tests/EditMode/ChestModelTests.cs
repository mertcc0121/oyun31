using System.Linq;
using LastLantern.Core.Rooms;
using NUnit.Framework;

namespace LastLantern.Tests.EditMode
{
    public class ChestModelTests
    {
        private const float Tolerance = 0.0001f;
        private ChestConfig _config;

        [SetUp]
        public void SetUp()
        {
            _config = TestConfigs.Chest();
        }

        [TearDown]
        public void TearDown()
        {
            TestConfigs.DestroyAll();
        }

        [TestCase(0f, 0f)]
        [TestCase(0.3f, 0.5f)]
        [TestCase(0.6f, 1f)]
        [TestCase(0.9f, 0.5f)]
        [TestCase(1.2f, 0f)]
        public void Needle_GoesAndComesBackInOnePeriod(float elapsed, float position)
        {
            Assert.AreEqual(position, ChestModel.Needle(elapsed, 1.2f), Tolerance);
        }

        [TestCase(0.50f, ChestResult.Perfect)]
        [TestCase(0.52f, ChestResult.Perfect)]
        [TestCase(0.55f, ChestResult.Hit)]
        [TestCase(0.62f, ChestResult.Hit)]
        [TestCase(0.64f, ChestResult.Miss)]
        [TestCase(0.10f, ChestResult.Miss)]
        public void Judge_ByDistanceToZoneCenter(float needle, ChestResult expected)
        {
            Assert.AreEqual(expected, ChestModel.Judge(needle, 0.5f, 0.25f, 0.06f));
        }

        [Test]
        public void GoldReward_HitPerfectMiss()
        {
            Assert.AreEqual(28, ChestModel.Reward(_config, ChestRewardKind.Gold, ChestResult.Hit, 11));
            Assert.AreEqual(56, ChestModel.Reward(_config, ChestRewardKind.Gold, ChestResult.Perfect, 11));
            Assert.AreEqual(7, ChestModel.Reward(_config, ChestRewardKind.Gold, ChestResult.Miss, 11)); // 28 × 0,25
        }

        [Test]
        public void OreReward_GrowsEverySevenTurns_AndMissIsFloored()
        {
            Assert.AreEqual(2, ChestModel.Reward(_config, ChestRewardKind.Ore, ChestResult.Hit, 6));
            Assert.AreEqual(4, ChestModel.Reward(_config, ChestRewardKind.Ore, ChestResult.Hit, 14));
            Assert.AreEqual(1, ChestModel.Reward(_config, ChestRewardKind.Ore, ChestResult.Miss, 14));
        }

        [Test]
        public void Potion_NotGivenOnMiss()
        {
            Assert.AreEqual(1, ChestModel.Reward(_config, ChestRewardKind.Potion, ChestResult.Hit, 5));
            Assert.AreEqual(2, ChestModel.Reward(_config, ChestRewardKind.Potion, ChestResult.Perfect, 5));
            Assert.AreEqual(0, ChestModel.Reward(_config, ChestRewardKind.Potion, ChestResult.Miss, 5));
        }

        [Test]
        public void Plan_ZoneInsideArc_AllKindsAppear_AndRepeatable()
        {
            var plans = Enumerable.Range(1, 300).Select(seed => ChestModel.Plan(_config, seed, 7, 2)).ToList();
            Assert.That(plans.Select(p => p.ZoneCenter), Is.All.InRange(0.125f, 0.875f));
            Assert.That(plans.Select(p => p.Kind).Distinct().Count(), Is.EqualTo(3));
            var again = ChestModel.Plan(_config, 17, 7, 2);
            Assert.AreEqual(plans[16].ZoneCenter, again.ZoneCenter, Tolerance);
            Assert.AreEqual(plans[16].Kind, again.Kind);
        }
    }
}
