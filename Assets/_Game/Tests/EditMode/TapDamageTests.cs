using LastLantern.Combat.Hero;
using NUnit.Framework;

namespace LastLantern.Tests.EditMode
{
    public class TapDamageTests
    {
        [TearDown]
        public void TearDown()
        {
            TestConfigs.DestroyAll();
        }

        [Test]
        public void TapDamage_CritDoublesOnlyBelowChance()
        {
            var hero = TestConfigs.Hero();
            hero.critChance = 0.25f;
            Assert.AreEqual(12f, TapDamage.Tap(hero, 0.1f), 0.0001f);
            Assert.AreEqual(6f, TapDamage.Tap(hero, 0.25f), 0.0001f);
            Assert.AreEqual(0f, TapDamage.Auto(hero), 0.0001f, "oto-atak kapalıyken hasar yok");
        }
    }
}
