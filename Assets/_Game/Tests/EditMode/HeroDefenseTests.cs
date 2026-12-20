using LastLantern.Combat.Enemies;
using LastLantern.Combat.Hero;
using LastLantern.Events;
using NUnit.Framework;

namespace LastLantern.Tests.EditMode
{
    public class HeroDefenseTests
    {
        [TearDown]
        public void TearDown()
        {
            EventBus.Clear();
            TestConfigs.DestroyAll();
        }

        [Test]
        public void NoDodge_HitLands()
        {
            var defense = new DefenseModel();
            Assert.AreEqual(12f, defense.Resolve(12f));
        }

        [Test]
        public void DuringDodge_HitIsFullyBlocked()
        {
            var defense = new DefenseModel();
            defense.StartDodge(0.4f);
            defense.Tick(0.39f);
            Assert.AreEqual(0f, defense.Resolve(12f));
        }

        [Test]
        public void AfterDodgeWindow_HitLands()
        {
            var defense = new DefenseModel();
            defense.StartDodge(0.4f);
            defense.Tick(0.4f);
            Assert.AreEqual(12f, defense.Resolve(12f));
        }

        [Test]
        public void Invulnerable_IgnoresHits()
        {
            var defense = new DefenseModel { Invulnerable = true };
            Assert.AreEqual(0f, defense.Resolve(12f));
        }

        [Test]
        public void GolemTelegraph_DodgeTimedOnTelegraph_BlocksWholeHit()
        {
            // Telegraph görülünce kaçınılır; vuruş 0,4 sn'lik pencereye denk gelirse tamamen engellenir.
            EventBus.Clear();
            var golem = TestConfigs.Golem();
            var state = new EnemyState(1, golem.maxHealth, golem.sparks);
            var brain = new EnemyBrain(golem, state);
            var defense = new DefenseModel();
            var landed = 0f;
            const float step = 0.01f;

            for (var t = 0f; t < 10f; t += step)
            {
                defense.Tick(step);
                var intent = brain.Tick(step, 1f);
                if (brain.IsTelegraphing && brain.TelegraphRemaining <= 0.3f && !defense.IsDodging)
                {
                    defense.StartDodge(0.4f);
                }
                for (var i = 0; i < intent.Hits; i++) landed += defense.Resolve(golem.DamagePerHit);
            }

            Assert.AreEqual(0f, landed);
        }
    }
}
