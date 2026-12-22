using System.Collections.Generic;
using System.IO;
using System.Linq;
using LastLantern.Combat.Boss;
using LastLantern.Combat.Enemies;
using LastLantern.Combat.Hero;
using LastLantern.Core.Boot;
using LastLantern.Core.Health;
using LastLantern.Core.Run;
using LastLantern.Events;
using NUnit.Framework;
using UnityEngine;

namespace LastLantern.Tests.EditMode
{
    /// <summary>
    /// Duraklatma: Time.timeScale 0 olur ve Time.deltaTime ile işleyen her şey durur. EditMode'da kare
    /// işlemediği için geçen süre burada Unity'nin yaptığı gibi hesaplanır (gerçek süre × timeScale);
    /// gerçek sahnedeki duruş PlayMode'daki PauseTests'te denetlenir.
    /// </summary>
    public class RunPauseTests
    {
        private GameObject _object;
        private RunPause _pause;
        private readonly List<bool> _changes = new List<bool>();
        private int _checkpoints;

        [SetUp]
        public void SetUp()
        {
            EventBus.Clear();
            _changes.Clear();
            _checkpoints = 0;
            Time.timeScale = 1f;
            _object = new GameObject("RunPause");
            _pause = _object.AddComponent<RunPause>();
            EventBus.Subscribe<RunPauseChanged>(e => _changes.Add(e.Paused));
            EventBus.Subscribe<RunCheckpointRequested>(e => _checkpoints++);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_object);
            Time.timeScale = 1f;
            EventBus.Clear();
            TestConfigs.DestroyAll();
        }

        private static float Elapsed(float realSeconds) => realSeconds * Time.timeScale;

        private void Pause(bool paused) => _pause.OnPauseRequested(new RunPauseRequested(paused));

        [Test]
        public void Paused_HpDoesNotDrain_AndResumesAfterwards()
        {
            var health = new HealthModel(40f, 0f);

            Pause(true);
            health.Drain(Elapsed(10f), 1f);
            Assert.AreEqual(40f, health.Current, "duraklamada HP akmaz");

            Pause(false);
            health.Drain(Elapsed(10f), 1f);
            Assert.AreEqual(30f, health.Current, 0.001f, "devam edince akar");
        }

        [Test]
        public void Paused_EnemiesBossAndCooldowns_StandStill()
        {
            var golem = TestConfigs.Golem();
            var enemy = new EnemyBrain(golem, new EnemyState(1, golem.maxHealth, golem.gold));
            var bossConfig = TestConfigs.Boss();
            var boss = new BossBrain(bossConfig, new EnemyState(BossEnemy.Id, bossConfig.maxHealth, 0));
            var hero = new HeroCombatState(TestConfigs.Hero());
            hero.TryTap();
            hero.TryDodge();
            var tap = hero.TapCooldownRemaining;
            var dodge = hero.DodgeCooldownRemaining;

            Pause(true);
            for (var i = 0; i < 100; i++)
            {
                var hit = enemy.Tick(Elapsed(0.1f), 1f);
                var bossHit = boss.Tick(Elapsed(0.1f));
                hero.Tick(Elapsed(0.1f));
                Assert.AreEqual(0, hit.Hits, "düşman vurmaz");
                Assert.AreEqual(0, bossHit.Hits, "boss vurmaz");
                Assert.IsFalse(bossHit.WaveStarted || bossHit.WaveLanded, "dalga gelmez");
            }

            Assert.AreEqual(tap, hero.TapCooldownRemaining, "tık beklemesi durur");
            Assert.AreEqual(dodge, hero.DodgeCooldownRemaining, "kaçınma beklemesi durur");
            Assert.IsFalse(enemy.IsTelegraphing);
            Assert.IsFalse(boss.IsWaveTelegraphing);
        }

        /// <summary>Gerçek saatle işleyen yeni bir sayaç duraklamada akmaya devam ederdi.</summary>
        [Test]
        public void OnlyKnownScripts_UseRealTime()
        {
            // Kaydırma süresi, açılış beklemesi, gösterge titremesi (görsel) ve FPS ölçümü.
            var allowed = new[] { "BootFlow.cs", "CombatInput.cs", "CooldownGauge.cs", "DebugPanel.cs" };
            var users = Directory.GetFiles(Path.Combine(Application.dataPath, "_Game/Scripts"), "*.cs", SearchOption.AllDirectories)
                .Where(path =>
                {
                    var code = File.ReadAllText(path);
                    return code.Contains("Time.unscaled") || code.Contains("Time.realtime") || code.Contains("WaitForSecondsRealtime");
                })
                .Select(Path.GetFileName)
                .ToArray();

            CollectionAssert.IsSubsetOf(users, allowed);
        }

        [Test]
        public void Background_PausesAndSavesOnce_AndStaysPausedOnReturn()
        {
            // Android sırası: odak kaybı, sonra duraklatma; dönüşte tersi.
            _pause.SetInBackground(true);
            _pause.SetInBackground(true);

            Assert.IsTrue(_pause.IsPaused);
            Assert.AreEqual(0f, Time.timeScale);
            Assert.AreEqual(1, _checkpoints, "bir kez kaydedilir");

            _pause.SetInBackground(false);
            Assert.IsTrue(_pause.IsPaused, "oyuncu 'Devam'a basana kadar bekler");

            Pause(false);
            Assert.AreEqual(1f, Time.timeScale);
            _pause.SetInBackground(true);
            Assert.AreEqual(2, _checkpoints, "her arka plana gidişte yeniden kaydedilir");
        }

        [Test]
        public void Background_WhileAlreadyPaused_StillSaves()
        {
            Pause(true);
            _pause.SetInBackground(true);
            Assert.AreEqual(1, _checkpoints);
            CollectionAssert.AreEqual(new[] { true }, _changes);
        }

        [Test]
        public void RunEnded_Unpauses_AndPauseNoLongerWorks()
        {
            Pause(true);
            _pause.OnRunEnded(new RunEnded(false, 3));
            Assert.AreEqual(1f, Time.timeScale);

            Pause(true);
            _pause.SetInBackground(true);
            Assert.IsFalse(_pause.IsPaused);
            Assert.AreEqual(0, _checkpoints, "sefer sonu kaydı zaten yazıldı");
            CollectionAssert.AreEqual(new[] { true, false }, _changes);
        }

        [Test]
        public void Abandon_EndsTheHeroOnce_EvenWithArmor()
        {
            var deaths = 0;
            EventBus.Subscribe<HeroDied>(e => { deaths++; Assert.IsTrue(e.Abandoned); });
            var health = new HealthModel(80f, 0.4f);

            health.Abandon();
            health.Abandon();

            Assert.AreEqual(0f, health.Current);
            Assert.AreEqual(1, deaths);
        }

        [Test]
        public void Boot_SetsSixtyFps_WithoutVSync()
        {
            var oldRate = Application.targetFrameRate;
            var oldSync = QualitySettings.vSyncCount;
            try
            {
                BootFlow.ApplyFrameRate(Resources.Load<BootConfig>(BootConfig.ResourcePath));
                Assert.AreEqual(60, Application.targetFrameRate);
                Assert.AreEqual(0, QualitySettings.vSyncCount);
            }
            finally
            {
                Application.targetFrameRate = oldRate;
                QualitySettings.vSyncCount = oldSync;
            }
        }
    }
}
