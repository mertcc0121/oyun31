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
            _state = new HeroCombatState(TestConfigs.Hero(autoAttackFraction: 0.4f));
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
        public void AutoAttack_LockedWithoutSkillNode()
        {
            var locked = new HeroCombatState(TestConfigs.Hero());
            Assert.IsFalse(locked.AutoAttackUnlocked);
            for (var i = 0; i < 300; i++)
            {
                Assert.IsFalse(locked.TryAutoAttack(true));
                locked.Tick(0.01f);
            }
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

        [Test]
        public void Tap_HasOnePointFiveSecondCooldown()
        {
            Assert.IsTrue(_state.TryTap());
            Assert.AreEqual(1.5f, _state.TapCooldownRemaining, 0.0001f);
            _state.Tick(1.49f);
            Assert.IsFalse(_state.TryTap());
            _state.Tick(0.01f);
            Assert.IsTrue(_state.TryTap());
        }

        [Test]
        public void Tap_DuringCooldown_IsNotQueued()
        {
            _state.TryTap();
            _state.Tick(0.5f);
            Assert.IsFalse(_state.TryTap());
            Assert.IsFalse(_state.TryTap());
            _state.Tick(1f);
            // Bekleme bitti: önceki dokunuşlar birikmedi, yalnızca yeni dokunuş vurur ve beklemeyi baştan başlatır.
            Assert.IsTrue(_state.TapReady);
            Assert.IsTrue(_state.TryTap());
            Assert.IsFalse(_state.TryTap());
        }

        [Test]
        public void TapCooldown_NeverBelowMinimum()
        {
            var config = TestConfigs.Hero();
            config.tapCooldown = 0.2f;
            var state = new HeroCombatState(config);
            Assert.AreEqual(0.5f, state.TapCooldown, 0.0001f);
        }

        [Test]
        public void AutoAttack_IndependentOfTapCooldown()
        {
            Assert.IsTrue(_state.TryTap());
            Assert.IsTrue(_state.TryAutoAttack(true));
            _state.Tick(1f);
            Assert.IsFalse(_state.TapReady);
            Assert.IsTrue(_state.TryAutoAttack(true));
        }
    }
}
