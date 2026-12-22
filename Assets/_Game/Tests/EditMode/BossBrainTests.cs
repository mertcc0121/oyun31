using System.Collections.Generic;
using LastLantern.Combat.Boss;
using LastLantern.Combat.Enemies;
using LastLantern.Combat.Hero;
using LastLantern.Events;
using NUnit.Framework;

namespace LastLantern.Tests.EditMode
{
    /// <summary>
    /// Bataklık Bekçisi'nin fazları: vuruş ritmi, telegraph'lı çamur dalgası, çağırma ve öfke.
    /// Beklenen değerler GDD bölüm 10'dan: 1,2 sn'de bir 6 hasar; dalga 6 sn (faz 1) / 4 sn (faz 2–3);
    /// %60'ın altında 2 Sis Sülüğü; %25'in altında saldırı hızı ×1,5.
    /// </summary>
    public class BossBrainTests
    {
        private const float Step = 0.01f;

        private sealed class Tally
        {
            public int Hits;
            public int WavesStarted;
            public int WavesLanded;
            public int Summons;
            public int PhaseEvents;
            public readonly List<float> HitTimes = new List<float>();
            public readonly List<float> WaveTimes = new List<float>();
        }

        private BossConfig _config;
        private EnemyState _state;
        private BossBrain _brain;
        private float _time;

        [SetUp]
        public void SetUp()
        {
            EventBus.Clear();
            _config = TestConfigs.Boss();
            _state = new EnemyState(BossEnemy.Id, _config.maxHealth, 0);
            _brain = new BossBrain(_config, _state);
            _time = 0f;   // NUnit fixture nesnesini testler arasında yeniden kullanır
        }

        [TearDown]
        public void TearDown()
        {
            EventBus.Clear();
            TestConfigs.DestroyAll();
        }

        /// <summary>Verilen süre boyunca çalıştırır; olayların zamanlarını kaydeder.</summary>
        private Tally Run(float seconds)
        {
            var tally = new Tally();
            for (var elapsed = 0f; elapsed < seconds - Step * 0.5f; elapsed += Step)
            {
                var intent = _brain.Tick(Step);
                _time += Step;
                tally.Hits += intent.Hits;
                tally.WavesStarted += intent.WaveStarted ? 1 : 0;
                tally.WavesLanded += intent.WaveLanded ? 1 : 0;
                tally.Summons += intent.Summon ? 1 : 0;
                tally.PhaseEvents += intent.Phase != 0 ? 1 : 0;
                for (var i = 0; i < intent.Hits; i++) tally.HitTimes.Add(_time);
                if (intent.WaveLanded) tally.WaveTimes.Add(_time);
            }
            return tally;
        }

        [Test]
        public void Phase1_NormalHitEvery_1_2_Seconds_FirstAfter_1_2()
        {
            var tally = Run(12.2f);
            Assert.AreEqual(10, tally.Hits, "12 saniyede 10 vuruş");
            Assert.AreEqual(1.2f, tally.HitTimes[0], 0.05f, "ilk vuruş 1,2 sn'de");
            Assert.AreEqual(2.4f, tally.HitTimes[1], 0.05f);
            Assert.AreEqual(1, _brain.Phase);
        }

        [Test]
        public void Phase1_WaveLandsAt_6_And_12_Seconds_WithTelegraphBefore()
        {
            var tally = Run(12.2f);
            Assert.AreEqual(2, tally.WavesStarted);
            Assert.AreEqual(2, tally.WavesLanded);
            Assert.AreEqual(6f, tally.WaveTimes[0], 0.05f, "ilk dalga 6 sn'de vurur");
            Assert.AreEqual(12f, tally.WaveTimes[1], 0.05f, "ikinci dalga 6 saniye sonra");
        }

        [Test]
        public void WaveTelegraph_Lasts_0_8_Seconds_AndEndsWhenTheWaveLands()
        {
            Run(4f);
            Assert.IsFalse(_brain.IsWaveTelegraphing, "4. sn'de telegraph yok");

            Run(1.5f);
            Assert.IsTrue(_brain.IsWaveTelegraphing, "dalga vurmadan 0,8 sn önce telegraph başlar (5,2–6,0 sn)");
            Assert.AreEqual(0.5f, _brain.WaveTelegraphRemaining, 0.03f, "0,8 sn'lik telegraph'ın 0,3 saniyesi geçti");

            var landed = 0;
            while (_brain.IsWaveTelegraphing && landed == 0)
            {
                landed += _brain.Tick(Step).WaveLanded ? 1 : 0;
            }
            Assert.AreEqual(1, landed, "telegraph bitince dalga vurur");
        }

        [Test]
        public void Phase2_BelowSixtyPercent_SummonsOnce_AndWaveEveryFourSeconds()
        {
            _state.TakeDamage(_config.maxHealth * 0.4f);   // %60'a düşüyor: faz sınırının altı

            var tally = Run(12.2f);
            Assert.AreEqual(2, _brain.Phase);
            Assert.AreEqual(1, tally.PhaseEvents, "faz bir kez değişir");
            Assert.AreEqual(1, tally.Summons, "faz 2'de bir kez çağırır");
            Assert.IsTrue(_brain.Summoned);
            Assert.AreEqual(2, tally.WavesLanded, "6 ve 10 sn'de dalga; sonraki 14'te");
            Assert.AreEqual(6f, tally.WaveTimes[0], 0.05f);
            Assert.AreEqual(10f, tally.WaveTimes[1], 0.05f, "faz 2'de dalga aralığı 4 sn");
        }

        [Test]
        public void Phase2_EnteredMidFight_SummonsThen_AndKeepsFourSecondWaves()
        {
            Run(3f);
            _state.TakeDamage(_config.maxHealth * 0.5f);   // %50: faz 2

            var tally = Run(12f);
            Assert.AreEqual(1, tally.Summons, "savaş sırasında faz 2'ye girince çağırır");
            Assert.AreEqual(1, tally.PhaseEvents);
            Assert.AreEqual(6f, tally.WaveTimes[0], 0.05f, "başlangıçtaki dalga ritmi bozulmaz");
            Assert.AreEqual(10f, tally.WaveTimes[1], 0.05f, "sonraki dalga 4 saniye sonra");
            Assert.AreEqual(14f, tally.WaveTimes[2], 0.05f);
        }

        [Test]
        public void Phase3_BelowTwentyFivePercent_HitsFiftyPercentFaster_WaveUnchanged()
        {
            _state.TakeDamage(_config.maxHealth * 0.8f);   // %20: faz 3

            var tally = Run(12.2f);
            Assert.AreEqual(3, _brain.Phase);
            Assert.AreEqual(15, tally.Hits, "1,2 / 1,5 = 0,8 sn'de bir vuruş: 12 saniyede 15");
            Assert.AreEqual(0.8f, tally.HitTimes[0], 0.05f, "ilk vuruş da hızlanır");
            Assert.AreEqual(1.6f, tally.HitTimes[1], 0.05f);
            Assert.AreEqual(6f, tally.WaveTimes[0], 0.05f, "dalga ritmi öfkeden etkilenmez");
            Assert.AreEqual(10f, tally.WaveTimes[1], 0.05f);
            Assert.AreEqual(1, tally.Summons, "faz 3'e doğrudan girilirse de faz 2'nin çağırması yapılır");
        }

        [Test]
        public void PhaseChangesAreAnnouncedOncePerThreshold()
        {
            var intent = _brain.Tick(Step);
            Assert.AreEqual(0, intent.Phase, "sağlıklı boss faz 1'de başlar, olay yok");

            _state.TakeDamage(_config.maxHealth * 0.45f);   // %55
            intent = _brain.Tick(Step);
            Assert.AreEqual(2, intent.Phase);
            Assert.IsTrue(intent.Summon);

            intent = _brain.Tick(Step);
            Assert.AreEqual(0, intent.Phase, "aynı fazda olay yinelenmez");
            Assert.IsFalse(intent.Summon);

            _state.TakeDamage(_config.maxHealth * 0.31f);   // %24
            intent = _brain.Tick(Step);
            Assert.AreEqual(3, intent.Phase);
            Assert.IsFalse(intent.Summon, "çağırma yalnızca faz 2'ye girerken");
        }

        [Test]
        public void DeadBoss_DoesNothing()
        {
            _state.Kill();
            var tally = Run(20f);
            Assert.AreEqual(0, tally.Hits + tally.WavesStarted + tally.WavesLanded);
        }

        [Test]
        public void Wave_DodgeTimedOnTelegraph_BlocksTheWholeWave()
        {
            // Golem'deki gibi: telegraph görülünce kaydırılır; dalga 0,4 sn'lik pencere içinde vurursa engellenir.
            var defense = new DefenseModel();
            var landed = 0f;
            var dodged = 0;
            for (var elapsed = 0f; elapsed < 31f; elapsed += Step)
            {
                defense.Tick(Step);
                if (_brain.IsWaveTelegraphing && _brain.WaveTelegraphRemaining <= 0.3f && !defense.IsDodging)
                {
                    defense.StartDodge(_config.waveTelegraphSeconds * 0.5f);
                    dodged++;
                }

                var intent = _brain.Tick(Step);
                for (var i = 0; i < intent.Hits; i++) landed += defense.Resolve(_config.hitDamage);
                if (intent.WaveLanded)
                {
                    Assert.AreEqual(0f, defense.Resolve(_config.waveDamage), "dalga pencere içinde: hasar yok");
                }
            }

            Assert.AreEqual(5, dodged, "31 saniyede 5 dalga (6, 12, 18, 24, 30 sn)");
            Assert.Greater(landed, 0f, "normal vuruşlar kaydırma dışında isabet eder");
        }

        [Test]
        public void Assets_CarryTheGddValues()
        {
            var asset = UnityEditor.AssetDatabase.LoadAssetAtPath<BossConfig>("Assets/_Game/Data/Run/BossConfig.asset");
            Assert.IsNotNull(asset, "BossConfig asset'i yok");
            Assert.AreEqual("Bataklık Bekçisi", asset.displayName);
            Assert.AreEqual(2500f, asset.maxHealth);
            Assert.AreEqual(6f, asset.hitDamage);
            Assert.AreEqual(1.2f, asset.hitInterval);
            Assert.AreEqual(15f, asset.waveDamage);
            Assert.AreEqual(6f, asset.waveIntervalPhase1);
            Assert.AreEqual(4f, asset.waveIntervalPhase2);
            Assert.AreEqual(0.6f, asset.phase2Threshold);
            Assert.AreEqual(0.25f, asset.phase3Threshold);
            Assert.AreEqual(1.5f, asset.enrageMultiplier);
            Assert.AreEqual(2, asset.summonCount);
            Assert.IsNotNull(asset.summon, "çağırılan düşman (Sis Sülüğü)");
            Assert.AreEqual("Sis Sülüğü", asset.summon.displayName);
            Assert.AreEqual(150, asset.gold);
            Assert.AreEqual(10, asset.ore);
        }
    }
}
