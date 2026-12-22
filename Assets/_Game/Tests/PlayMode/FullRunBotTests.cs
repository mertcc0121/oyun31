using System.Collections;
using System.Collections.Generic;
using LastLantern.Core.Boot;
using LastLantern.Core.Run;
using LastLantern.Events;
using LastLantern.Progression.Meta;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using static LastLantern.Tests.PlayMode.PlayModeHelpers;

namespace LastLantern.Tests.PlayMode
{
    /// <summary>
    /// Kabul testi (Görev 1.3d): bot ölümsüz modda, yükseltilmiş geçici kayıtla bir seferi baştan sonuna
    /// oynar (Köz → 28 oda → kamp → boss → zafer paneli). Gerçek sahnede Golem telegraph'ında kaçınma,
    /// Hırsız kovalamacası, kamp (iyileştirme ve duran akma) ve boss (fazlar, dalga, çağırma, fener)
    /// çalışır; sayılar Logs/full-run-bot.txt'e yazılır. Gerçek save.json'a dokunulmaz.
    ///
    /// Ölümsüzlük altında hiçbir vuruş isabet etmez. Bu yüzden test iki yerde kısa süreliğine ölümsüzlüğü
    /// kapatır: Hırsız'ın vuruş anında (çalma ve kovalamacı yaşansın) ve kampta (iyileştirme ve duran akma
    /// HP'den görülsün). Golem kaçınması hasardan değil, vuruşun kaçınma penceresine denk gelmesinden ölçülür;
    /// pencerenin hasarı gerçekten engellemesi EditMode'da (HeroDefenseTests, BossBrainTests) sınanır.
    /// </summary>
    [Explicit("Bir seferin tamamını oynar, on dakika sürebilir: test run --mode playmode --async-tests true --include-explicit true --filter FullRun")]
    public class FullRunBotTests
    {
        private const float TimeoutSeconds = 1500f;

        /// <summary>Sabit sefer seed'i: oda içerikleri her koşuda aynı, Golem ve Hırsız kesin görülür.</summary>
        private const int RunSeed = 7;
        private const string RunConfigPath = "Assets/_Game/Data/Run/RunConfig.asset";
        private const string ReportFile = "full-run-bot.txt";

        /// <summary>Kampta HP'nin değişmesini sağlayan hasarlar: girişte (iyileştirme görülsün) ve beklerken (akma durmuş mu).</summary>
        private const float CampEntryDamage = 30f;
        private const float CampWaitDamage = 40f;

        /// <summary>Kayıttaki zırh (Demirci 5 × %4): HeroDamageRequested zırhtan sonra HP'ye işler.</summary>
        private const float ArmorFraction = 0.20f;

        private string _path;
        private string _oldOverride;
        private RunConfig _runConfig;
        private int _oldSeed;
        private bool _oldRandom;
        private readonly HashSet<int> _thieves = new HashSet<int>();
        private bool _thiefVulnerable;
        private bool _campDamaged;
        private int _turn;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            BotInput.RouteInputToGameWhileUnfocused();
            _oldOverride = SaveService.OverridePath;
            _path = NewTempSavePath("full_run_bot");
            SaveService.OverridePath = _path;

            // Yükseltilmiş kayıt: sefer savaşlarda uzamasın. Mekanikler yine gerçek sahnede yaşanır.
            var save = SaveData.Fresh();
            save.swordLevel = 8;
            save.armorLevel = 5;
            save.SetTreeLevel("keskin", 4);
            save.SetTreeLevel("cabuk", 4);
            save.SetTreeLevel("beden", 4);
            save.SetTreeLevel("ruh", 2);
            save.SetTreeLevel("nefes", 2);
            save.SetTreeLevel("altin", 2);
            save.SetTreeLevel("kazma", 1);
            save.SetTreeLevel("fitil", 2);
            save.SetTreeLevel("cevik", 1);
            save.SetTreeLevel("erzak", 1);
            SaveService.Save(_path, save);

            _runConfig = LoadConfig<RunConfig>(RunConfigPath);
            Assert.IsNotNull(_runConfig, "RunConfig.asset testte yüklenemedi");
            _oldSeed = _runConfig.seed;
            _oldRandom = _runConfig.randomizeSeed;
            _runConfig.seed = RunSeed;
            _runConfig.randomizeSeed = false;

            // Test, bottan ve sahneden önce abone olur: Hırsız vuruşunu HeroDefense işlemeden önce müdahale edebilir.
            _thieves.Clear();
            _thiefVulnerable = false;
            _campDamaged = false;
            _turn = 0;
            EventBus.Subscribe<TurnStarted>(OnTurnStarted);
            EventBus.Subscribe<EnemySpawned>(OnEnemySpawned);
            EventBus.Subscribe<HeroAttacked>(OnHeroAttacked);
            EventBus.Subscribe<RoomEntered>(OnRoomEntered);

            SceneManager.LoadScene(SceneNames.Hub);
            yield return WaitUntil(() => SceneManager.GetActiveScene().name == SceneNames.Hub, 10f, "Köz sahnesi açılmadı");
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            BotInput.RestoreInputSettings();
            EventBus.Unsubscribe<EnemySpawned>(OnEnemySpawned);
            EventBus.Unsubscribe<HeroAttacked>(OnHeroAttacked);
            EventBus.Unsubscribe<RoomEntered>(OnRoomEntered);
            EventBus.Unsubscribe<TurnStarted>(OnTurnStarted);
            if (_runConfig != null)
            {
                _runConfig.seed = _oldSeed;
                _runConfig.randomizeSeed = _oldRandom;
            }
            SaveService.Delete(_path);
            SaveService.OverridePath = _oldOverride;
            yield return null;
        }

        private void OnTurnStarted(TurnStarted evt)
        {
            _turn = evt.Turn;
        }

        private void OnEnemySpawned(EnemySpawned evt)
        {
            if (evt.Transform != null && evt.Transform.name.StartsWith("enm_lantern_thief")) _thieves.Add(evt.Id);
        }

        private void OnHeroAttacked(HeroAttacked evt)
        {
            // Hırsız'ın vuruşu bu olay zincirinde işlenir: ölümsüzlüğü kapat, vuruş isabet edebilsin.
            if (!_thieves.Contains(evt.SourceId)) return;
            _thiefVulnerable = true;
            EventBus.Publish(new InvulnerabilityToggled(false));
        }

        private void OnRoomEntered(RoomEntered evt)
        {
            // Kamp: kahraman kampa yaralı girer (CampRoom'un iyileştirmesinden önce çalışır), iyileştirme görülsün.
            if (evt.Kind != RoomKind.Camp) return;
            EventBus.Publish(new InvulnerabilityToggled(false));
            EventBus.Publish(new HeroDamageRequested(CampEntryDamage));
        }

        // Unity Test Framework'ün varsayılan süresi 180 saniye; tam sefer bunu aşıyor.
        [Timeout(1500000)]
        [UnityTest]
        public IEnumerator InvulnerableBot_PlaysAFullRun_ToVictory()
        {
            var bot = new CareerBot(CareerBotProfile.FullRun, new System.Random(1234));
            bot.Subscribe();
            yield return ClickUntil("Canvas/HubPanel/DepartButton", () => SceneManager.GetActiveScene().name == SceneNames.Run);
            yield return new WaitForSeconds(0.5f);
            EventBus.Publish(new InvulnerabilityToggled(true));   // HealthSystem ve HeroDefense sahnede

            var started = Time.time;
            while (!bot.RunEnded)
            {
                if (Time.time - started > TimeoutSeconds) Assert.Fail($"Sefer {TimeoutSeconds:0} saniyede bitmedi (tur {_turn}, faz {bot.Phase}).");

                if (_thiefVulnerable)
                {
                    // Hırsız'ın vuruşu işlendi (isabet etti ya da kaydırma engelledi): ölümsüzlük hemen geri açılır.
                    _thiefVulnerable = false;
                    EventBus.Publish(new InvulnerabilityToggled(true));
                }

                if (bot.Phase == BotPhase.Camp)
                {
                    // Kampta beklerken HP düşmemeli (akma durur): HP'yi görünür biçimde düşürüp izlenir.
                    if (_campDamaged) { yield return bot.Tick(); continue; }   // hasar verildi: HP'nin sabit kaldığı botun sayaçlarında
                    _campDamaged = true;
                    EventBus.Publish(new HeroDamageRequested(CampWaitDamage));
                }
                else if (_campDamaged)
                {
                    _campDamaged = false;
                    EventBus.Publish(new InvulnerabilityToggled(true));
                }

                yield return bot.Tick();
            }
            bot.Unsubscribe();
            yield return new WaitForSeconds(0.4f);

            var summary = bot.Summary;
            var panel = Label("Canvas/RunEndPanel/Summary");
            var report = "Tam sefer botu (ölümsüz mod, yükseltilmiş geçici kayıt, sefer seed'i " + RunSeed + ") · "
                         + System.DateTime.Now.ToString("yyyy-MM-dd HH:mm") + "\n"
                         + $"Sefer: zafer {summary.Victory}, tur {summary.Turn}, {Time.time - started:0} sn; "
                         + $"bot: {bot.Taps} dokunuş, {bot.Hits} isabet, {bot.Kills} düşman öldü, {bot.Dodges} kaçınma\n"
                         + bot.FullRunReport() + "\n"
                         + $"Sefer sonu: gold {summary.RunGold} + tur ödülü {summary.TurnBonus} = {summary.TotalGold}; ore {summary.Ore}; "
                         + $"boss ödülü {summary.BossGold} gold + {summary.BossOre} ore\n"
                         + "Panel: " + panel.Replace("\n", " | ");
            WriteReport(report, ReportFile);
            Debug.Log("Last Lantern tam sefer botu:\n" + report);

            // Zafer ve ödül
            Assert.IsTrue(summary.Victory, report);
            Assert.AreEqual(_runConfig.bossTurn, summary.Turn, report);
            var bossGold = Mathf.RoundToInt(150f * 1.2f);   // BossConfig.gold × Altın Avcısı 2
            Assert.AreEqual(bossGold, summary.BossGold, "boss ödülü Altın Avcısı ile: " + report);
            Assert.AreEqual(10, summary.BossOre, report);
            StringAssert.Contains($"Boss ödülü  +{bossGold} gold, +10 ore", panel);

            // Kamp: yaralı girip dolu çıktı; beklerken HP değişmedi (hasar zırhtan sonra HP'ye işler)
            Assert.AreEqual(bot.CampHealthFull - CampEntryDamage * (1f - ArmorFraction), bot.CampHealthBefore, 0.5f, "kampa yaralı girildi: " + report);
            Assert.AreEqual(bot.CampHealthFull, bot.CampHealthHigh, 0.01f, "kamp HP'yi doldurdu: " + report);
            Assert.AreEqual(bot.CampHealthFull - CampWaitDamage * (1f - ArmorFraction), bot.CampHealthLow, 0.05f, "kampta beklerken akma durdu: " + report);
            Assert.GreaterOrEqual(bot.CampWaitSeconds, 1f, "bot kamp ekranında bekledi: " + report);

            // Golem telegraph'ında kaçınma
            Assert.GreaterOrEqual(bot.GolemTelegraphs, 2, "Golem telegraph'ı görüldü: " + report);
            Assert.GreaterOrEqual(bot.GolemHitsInDodgeWindow, 2, "Golem vuruşları kaydırma penceresine denk geldi: " + report);

            // Hırsız kovalamacası
            Assert.GreaterOrEqual(bot.Thieves, 1, "Hırsız doğdu: " + report);
            Assert.GreaterOrEqual(bot.Thefts, 1, "Hırsız gold çaldı: " + report);
            Assert.GreaterOrEqual(bot.Chases, 1, "bot Hırsız'ı kovaladı: " + report);

            // Boss
            Assert.AreEqual(3, bot.BossPhase, "boss üç faza da girdi: " + report);
            Assert.GreaterOrEqual(bot.BossWaves, 4, report);
            Assert.GreaterOrEqual(bot.BossWavesInDodgeWindow, 3, "çamur dalgaları kaydırma penceresine denk geldi: " + report);
            Assert.AreEqual(2, bot.BossSummons, "faz 2'de iki Sülük çağrıldı: " + report);
            Assert.IsTrue(bot.LightNarrowed, "faz 3'te fener daraldı: " + report);
        }
    }
}
