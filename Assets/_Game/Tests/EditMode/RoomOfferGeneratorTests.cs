using System.Linq;
using LastLantern.Core.Run;
using NUnit.Framework;

namespace LastLantern.Tests.EditMode
{
    public class RoomOfferGeneratorTests
    {
        private RunConfig _run;
        private CombatScalingConfig _scaling;

        [SetUp]
        public void SetUp()
        {
            _run = TestConfigs.Run();
            _scaling = TestConfigs.Scaling();
        }

        [TearDown]
        public void TearDown()
        {
            TestConfigs.DestroyAll();
        }

        [Test]
        public void EveryOffer_HasThreeCards_AtLeastOneCombat_AtMostOneMine()
        {
            for (var seed = 1; seed <= 200; seed++)
            {
                for (var turn = 1; turn <= 28; turn++)
                {
                    var kinds = RoomOfferGenerator.Kinds(_run, seed, turn);
                    Assert.AreEqual(3, kinds.Count);
                    Assert.GreaterOrEqual(kinds.Count(k => k == RoomKind.Combat), 1, $"seed {seed} tur {turn}");
                    Assert.LessOrEqual(kinds.Count(k => k == RoomKind.Mine), 1, $"seed {seed} tur {turn}");
                }
            }
        }

        [Test]
        public void SameSeedAndTurn_GivesSameOffer()
        {
            var a = RoomOfferGenerator.Generate(_run, _scaling, 42, 7);
            var b = RoomOfferGenerator.Generate(_run, _scaling, 42, 7);
            CollectionAssert.AreEqual(a, b);
        }

        [Test]
        public void Offers_VaryAcrossSeeds()
        {
            var distinct = Enumerable.Range(1, 50)
                .Select(seed => string.Join(",", RoomOfferGenerator.Kinds(_run, seed, 3)))
                .Distinct().Count();
            Assert.Greater(distinct, 3);
        }

        [Test]
        public void AllKindsAppear_OverManyOffers()
        {
            var all = Enumerable.Range(1, 100).SelectMany(seed => RoomOfferGenerator.Kinds(_run, seed, 5)).ToList();
            Assert.That(all, Has.Member(RoomKind.Combat));
            Assert.That(all, Has.Member(RoomKind.Mine));
            Assert.That(all, Has.Member(RoomKind.Chest));
        }

        [Test]
        public void CombatCardSummary_MatchesRoomPlan()
        {
            for (var seed = 1; seed <= 50; seed++)
            {
                var offers = RoomOfferGenerator.Generate(_run, _scaling, seed, 12);
                for (var slot = 0; slot < offers.Length; slot++)
                {
                    if (offers[slot].Kind != RoomKind.Combat) continue;
                    var plan = RoomSpawnPlanner.Plan(_scaling, seed, 12, slot);
                    Assert.AreEqual(plan.Spawns.Count, offers[slot].EnemyCount);
                    Assert.AreEqual(plan.HasElite, offers[slot].HasElite);
                }
            }
        }

        [Test]
        public void UnlockSchedule_OnlyCombatOnTurnsOneAndTwo_MineFromThree_ChestFromFive()
        {
            for (var seed = 1; seed <= 200; seed++)
            {
                Assert.That(RoomOfferGenerator.Kinds(_run, seed, 1), Is.All.EqualTo(RoomKind.Combat));
                Assert.That(RoomOfferGenerator.Kinds(_run, seed, 2), Is.All.EqualTo(RoomKind.Combat));
                Assert.That(RoomOfferGenerator.Kinds(_run, seed, 4), Has.No.Member(RoomKind.Chest));
            }
            Assert.IsTrue(Enumerable.Range(1, 200).Any(seed => RoomOfferGenerator.Kinds(_run, seed, 3).Contains(RoomKind.Mine)));
            Assert.IsTrue(Enumerable.Range(1, 200).Any(seed => RoomOfferGenerator.Kinds(_run, seed, 5).Contains(RoomKind.Chest)));
        }
    }
}
