using LastLantern.Core.Health;
using LastLantern.Core.Rooms;
using LastLantern.Events;
using LastLantern.Progression;
using LastLantern.UI;
using NUnit.Framework;

namespace LastLantern.Tests.EditMode
{
    public class PotionAndRewardTests
    {
        [Test]
        public void Potions_CappedAtMax_AndUsedOneByOne()
        {
            var belt = new PotionInventory(3, 0);
            Assert.IsFalse(belt.TryUse());
            Assert.AreEqual(2, belt.Add(2));
            Assert.AreEqual(1, belt.Add(2), "üçüncüden fazlası eklenmez");
            Assert.AreEqual(3, belt.Count);
            Assert.IsTrue(belt.TryUse());
            Assert.AreEqual(2, belt.Count);
        }

        [Test]
        public void Potion_HealsThirtyPercentOfMax()
        {
            Assert.AreEqual(12f, PotionInventory.HealAmount(40f, 0.3f), 0.0001f);
        }

        [TestCase(6, 1, 6)]
        [TestCase(6, 13, 78)]
        [TestCase(6, 0, 0)]
        public void TurnBonus_IsBonusPerTurnTimesTurn(int perTurn, int turn, int bonus)
        {
            Assert.AreEqual(bonus, RunWalletModel.TurnBonus(perTurn, turn));
        }

        [Test]
        public void RunEndText_ShowsKandilBonusOnlyWhenGiven()
        {
            var plain = RunEndPanel.Describe(new RunSummary(false, 4, 20, 24, 0, 1));
            StringAssert.DoesNotContain("Kandil bonusu", plain);
            StringAssert.Contains("Toplam gold  44", plain);
            var boosted = RunEndPanel.Describe(new RunSummary(false, 2, 3, 12, 5, 0));
            StringAssert.Contains("Kandil bonusu  +5", boosted);
        }

        [Test]
        public void ChestText_DescribesResult()
        {
            StringAssert.Contains("+26 gold", ChestMinigameUi.Describe(new ChestResolved(ChestResult.Hit, ChestRewardKind.Gold, 26)));
            StringAssert.Contains("ödül yok", ChestMinigameUi.Describe(new ChestResolved(ChestResult.Miss, ChestRewardKind.Potion, 0)));
        }
    }
}
