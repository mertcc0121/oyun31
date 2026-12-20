using LastLantern.Core.Run;
using NUnit.Framework;

namespace LastLantern.Tests.EditMode
{
    public class RunProgressTests
    {
        [TearDown]
        public void TearDown()
        {
            TestConfigs.DestroyAll();
        }

        [Test]
        public void TurnsOneToTwentyEight_HaveOffers_TwentyNineCamp_ThirtyBoss()
        {
            var progress = new RunProgress(TestConfigs.Run());
            for (var turn = 1; turn <= 28; turn++)
            {
                Assert.AreEqual(turn, progress.Turn);
                Assert.IsTrue(progress.HasOffer, $"tur {turn}");
                Assert.IsFalse(progress.CompleteTurn());
            }
            Assert.IsTrue(progress.IsCampTurn);
            Assert.IsFalse(progress.HasOffer);
            Assert.IsFalse(progress.CompleteTurn());
            Assert.IsTrue(progress.IsBossTurn);
            Assert.IsTrue(progress.CompleteTurn(), "30. tur bitince sefer biter");
            Assert.IsTrue(progress.Finished);
        }

        [Test]
        public void Fail_FinishesRun()
        {
            var progress = new RunProgress(TestConfigs.Run());
            progress.Fail();
            Assert.IsTrue(progress.Finished);
            Assert.IsTrue(progress.CompleteTurn());
        }
    }
}
