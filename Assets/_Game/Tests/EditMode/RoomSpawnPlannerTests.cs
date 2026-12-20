using System.Linq;
using LastLantern.Combat.Enemies;
using LastLantern.Core.Run;
using NUnit.Framework;

namespace LastLantern.Tests.EditMode
{
    public class RoomSpawnPlannerTests
    {
        private EnemyConfig _leech;
        private EnemyConfig _wolf;
        private EnemyConfig _golem;
        private RoomConfig _room;

        [SetUp]
        public void SetUp()
        {
            _leech = TestConfigs.Leech();
            _wolf = TestConfigs.Wolf();
            _golem = TestConfigs.Golem();
            _room = TestConfigs.CombatRoom(4, 5, new[] { _golem },
                new WeightedEnemy { enemy = _leech, weight = 2f },
                new WeightedEnemy { enemy = _wolf, weight = 2f });
        }

        [TearDown]
        public void TearDown()
        {
            TestConfigs.DestroyAll();
        }

        private static string Describe(System.Collections.Generic.List<SpawnEntry> plan)
        {
            return string.Join("|", plan.Select(e => $"{e.Enemy.name}@{e.Time:0.00}/{e.Lane:0.000}"));
        }

        [Test]
        public void SameSeedAndRoom_GivesSamePlan()
        {
            var a = RoomSpawnPlanner.Plan(_room, 42, 5);
            var b = RoomSpawnPlanner.Plan(_room, 42, 5);
            Assert.AreEqual(Describe(a), Describe(b));
        }

        [Test]
        public void DifferentSeeds_GiveDifferentPlans()
        {
            var distinct = Enumerable.Range(0, 20)
                .Select(seed => Describe(RoomSpawnPlanner.Plan(_room, seed, 5)))
                .Distinct()
                .Count();
            Assert.Greater(distinct, 1);
        }

        [Test]
        public void SameSeedDifferentRooms_AreIndependent()
        {
            Assert.AreNotEqual(Describe(RoomSpawnPlanner.Plan(_room, 42, 1)),
                Describe(RoomSpawnPlanner.Plan(_room, 42, 5)));
        }

        [Test]
        public void Count_StaysWithinRange_AndRequiredAlwaysPresent()
        {
            for (var seed = 0; seed < 200; seed++)
            {
                var plan = RoomSpawnPlanner.Plan(_room, seed, 5);
                Assert.That(plan.Count, Is.InRange(4, 5));
                Assert.That(plan.Count(e => e.Enemy == _golem), Is.GreaterThanOrEqualTo(1));
                Assert.That(plan.All(e => e.Lane >= -0.8f && e.Lane <= 0.8f));
            }
        }

        [Test]
        public void SpawnTimes_AreStaggered()
        {
            var plan = RoomSpawnPlanner.Plan(_room, 7, 5);
            for (var i = 0; i < plan.Count; i++) Assert.AreEqual(i * 1.5f, plan[i].Time, 0.0001f);
        }

        [Test]
        public void TransitRoom_HasNoEnemies()
        {
            _room.type = RoomType.Transit;
            Assert.AreEqual(0, RoomSpawnPlanner.Plan(_room, 1, 3).Count);
        }
    }
}
