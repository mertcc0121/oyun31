using System.Linq;
using LastLantern.Core.Run;
using NUnit.Framework;

namespace LastLantern.Tests.EditMode
{
    public class CombatScalingTests
    {
        private const float Tolerance = 0.0001f;
        private CombatScalingConfig _scaling;

        [SetUp]
        public void SetUp()
        {
            _scaling = TestConfigs.Scaling();
        }

        [TearDown]
        public void TearDown()
        {
            TestConfigs.DestroyAll();
        }

        [TestCase(1, 0f)]
        [TestCase(2, 0.5f)]
        [TestCase(8, 3.5f)]
        [TestCase(9, 4.5f)]
        [TestCase(28, 23.5f)]
        public void Level_IsHalfSpeedForFirstEightTurns(int turn, float level)
        {
            Assert.AreEqual(level, CombatScaling.Level(_scaling, turn), Tolerance);
        }

        [Test]
        public void Multipliers_StartAtOneAndGrow()
        {
            Assert.AreEqual(1f, CombatScaling.HealthMultiplier(_scaling, 1), Tolerance);
            Assert.AreEqual(1f, CombatScaling.DamageMultiplier(_scaling, 1), Tolerance);
            Assert.AreEqual(1f + 0.14f * 23.5f, CombatScaling.HealthMultiplier(_scaling, 28), Tolerance);
            Assert.AreEqual(1f + 0.11f * 23.5f, CombatScaling.DamageMultiplier(_scaling, 28), Tolerance);
        }

        [Test]
        public void Gold_GrowsFivePercentPerTurn()
        {
            Assert.AreEqual(3, CombatScaling.Gold(_scaling, 3, 1));
            Assert.AreEqual(18, CombatScaling.Gold(_scaling, 12, 11)); // 12 × 1,5
        }

        [TestCase(1, 0)]
        [TestCase(2, 1)]
        [TestCase(4, 1)]
        [TestCase(5, 2)]
        [TestCase(10, 2)]
        [TestCase(11, 3)]
        [TestCase(22, 4)]
        [TestCase(28, 5)]
        [TestCase(40, 5)]
        public void Bracket_CoversTurn(int turn, int bracket)
        {
            Assert.AreEqual(bracket, CombatScaling.BracketIndex(_scaling, turn));
        }

        [Test]
        public void Plan_EnemyCountWithinBracket_AndSpawnsAreStaggered()
        {
            for (var seed = 1; seed <= 100; seed++)
            {
                var plan = RoomSpawnPlanner.Plan(_scaling, seed, 12, 0);
                Assert.That(plan.Spawns.Count, Is.InRange(3, 4));
                for (var i = 0; i < plan.Spawns.Count; i++)
                {
                    Assert.AreEqual(i * 2f, plan.Spawns[i].Time, Tolerance);
                    Assert.That(plan.Spawns[i].Lane, Is.InRange(-0.8f, 0.8f));
                }
            }
        }

        [Test]
        public void Plan_IsRepeatableForSameSeed()
        {
            var a = RoomSpawnPlanner.Plan(_scaling, 42, 15, 1);
            var b = RoomSpawnPlanner.Plan(_scaling, 42, 15, 1);
            CollectionAssert.AreEqual(a.Spawns.Select(s => s.Enemy.name + s.Lane),
                b.Spawns.Select(s => s.Enemy.name + s.Lane));
        }

        [Test]
        public void Thief_NeverBeforeTurnFifteen_AndSometimesAfter()
        {
            for (var seed = 1; seed <= 200; seed++)
            {
                Assert.IsFalse(RoomSpawnPlanner.Plan(_scaling, seed, 14, 0).HasElite);
            }
            var withThief = Enumerable.Range(1, 200).Count(seed => RoomSpawnPlanner.Plan(_scaling, seed, 20, 0).HasElite);
            Assert.That(withThief, Is.InRange(20, 60), "~%20 bekleniyor");
        }

        [Test]
        public void FirstTurn_HasExactlyOneLeech()
        {
            for (var seed = 1; seed <= 100; seed++)
            {
                var plan = RoomSpawnPlanner.Plan(_scaling, seed, 1, 0);
                Assert.AreEqual(1, plan.Spawns.Count);
                Assert.AreEqual("Sis Sülüğü", plan.Spawns[0].Enemy.name);
            }
        }

        [TestCase("Bataklık Kurdu", 8)]
        [TestCase("Çamur Golemi", 14)]
        public void Enemy_NeverBeforeUnlockTurn_AndAppearsFromIt(string enemy, int unlockTurn)
        {
            for (var seed = 1; seed <= 300; seed++)
            {
                var early = RoomSpawnPlanner.Plan(_scaling, seed, unlockTurn - 1, 0);
                Assert.IsFalse(early.Spawns.Any(s => s.Enemy.name == enemy), $"seed {seed}");
            }
            var seen = Enumerable.Range(1, 300)
                .Any(seed => RoomSpawnPlanner.Plan(_scaling, seed, unlockTurn, 0).Spawns.Any(s => s.Enemy.name == enemy));
            Assert.IsTrue(seen);
        }
    }
}
