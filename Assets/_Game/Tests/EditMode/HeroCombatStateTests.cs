using LastLantern.Combat.Hero;
using NUnit.Framework;

namespace LastLantern.Tests.EditMode
{
    public class HeroCombatStateTests
    {
        private HeroCombatState _state;

        [SetUp]
        public void SetUp()
        {
            _state = new HeroCombatState(TestConfigs.Hero());
        }

        [TearDown]
        public void TearDown()
        {
            TestConfigs.DestroyAll();
        }

        [Test]
        public void AutoAttack_OncePerSecond()
        {
            var attacks = 0;
            for (var i = 0; i < 500; i++)
            {
                if (_state.TryAutoAttack(true)) attacks++;
                _state.Tick(0.01f);
            }
            Assert.AreEqual(5, attacks);
        }

        [Test]
        public void AutoAttack_NeedsTarget()
        {
            Assert.IsFalse(_state.TryAutoAttack(false));
            Assert.IsTrue(_state.TryAutoAttack(true));
        }

        [Test]
        public void Flare_HasEightSecondCooldown()
        {
            Assert.IsTrue(_state.TryFlare());
            _state.Tick(7.99f);
            Assert.IsFalse(_state.TryFlare());
            _state.Tick(0.01f);
            Assert.IsTrue(_state.TryFlare());
        }

        [Test]
        public void Dodge_HasOnePointFiveSecondCooldown()
        {
            Assert.IsTrue(_state.TryDodge());
            _state.Tick(1.49f);
            Assert.IsFalse(_state.TryDodge());
            _state.Tick(0.01f);
            Assert.IsTrue(_state.TryDodge());
        }

        [Test]
        public void Dodge_WindowIsPointFourSeconds()
        {
            _state.TryDodge();
            _state.Tick(0.39f);
            Assert.IsTrue(_state.IsDodging);
            _state.Tick(0.01f);
            Assert.IsFalse(_state.IsDodging);
        }

        [Test]
        public void FailedDodge_DoesNotRestartWindow()
        {
            _state.TryDodge();
            _state.Tick(0.3f);
            Assert.IsFalse(_state.TryDodge());
            _state.Tick(0.1f);
            Assert.IsFalse(_state.IsDodging);
        }
    }
}
