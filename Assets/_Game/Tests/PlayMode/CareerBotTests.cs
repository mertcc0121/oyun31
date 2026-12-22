using System.Collections;
using System.Collections.Generic;
using LastLantern.Core.Boot;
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
    /// Kabul testi: yeni kayıtla beş sefer art arda oynanır, her seferden sonra parası yeten en ucuz
    /// yükseltme alınır. Gerçek sahneler (Köz → Run → Köz) ve gerçek dokunmalar kullanılır.
    /// Kayıt geçici bir dosyaya yazılır; geliştiricinin kendi kaydına dokunulmaz.
    /// </summary>
    [Explicit("Beş sefer oynar, birkaç dakika sürer. İstenince çalıştırılır: test run --mode playmode --async-tests true --include-explicit true --filter CareerBot")]
    public class CareerBotTests
    {
        private const int RunCount = 5;
        private const float RunTimeoutSeconds = 240f;
        private const string TreePath = "Assets/_Game/Data/Meta/SkillTreeConfig.asset";
        private const string EquipmentPath = "Assets/_Game/Data/Meta/EquipmentConfig.asset";

        private string _path;
        private string _oldOverride;
        private SaveData _state;
        private int _metaChanges;
        private SkillTreeConfig _tree;
        private EquipmentConfig _equipment;

        private sealed class Pick
        {
            public string Name;
            public string NodeId;
            public EquipmentKind? Kind;
            public int Cost;
            public string Key;
        }

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            BotInput.RouteInputToGameWhileUnfocused();
            _oldOverride = SaveService.OverridePath;
            _path = NewTempSavePath("career_bot");
            SaveService.OverridePath = _path;
            SaveService.Delete(_path);

            _tree = LoadConfig<SkillTreeConfig>(TreePath);
            _equipment = LoadConfig<EquipmentConfig>(EquipmentPath);
            Assert.IsNotNull(_tree, "SkillTreeConfig.asset testte yüklenemedi");
            Assert.IsNotNull(_equipment, "EquipmentConfig.asset testte yüklenemedi");

            _state = null;
            _metaChanges = 0;
            EventBus.Subscribe<MetaChanged>(OnMetaChanged);

            SceneManager.LoadScene(SceneNames.Hub);
            yield return WaitUntil(() => SceneManager.GetActiveScene().name == SceneNames.Hub, 10f, "Köz sahnesi açılmadı");
            yield return WaitUntil(() => _state != null, 5f, "Köz kaydı yüklemedi");
            Assert.AreEqual(0, _state.gold, "yeni kayıt boş başlar");
            Assert.AreEqual(0, _state.ore);
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            BotInput.RestoreInputSettings();
            EventBus.Unsubscribe<MetaChanged>(OnMetaChanged);
            SaveService.Delete(_path);
            SaveService.OverridePath = _oldOverride;
            yield return null;
        }

        // Unity Test Framework'ün varsayılan süresi 180 saniye; beş sefer artı alışveriş bunu aşıyor.
        [Timeout(1500000)]
        [UnityTest]
        public IEnumerator FreshSave_FiveRuns_BuysCheapestUpgradeAfterEach()
        {
            yield return PlayCareer(CareerBotProfile.NewPlayer, DefaultReportFile);
        }

        /// <summary>
        /// Ore ekonomisi kontrolü: bot her maden fırsatına girer. Tablo career-bot-mine.txt'e yazılır.
        /// İstenince çalıştırılır: test run --mode playmode --async-tests true --include-explicit true --filter MineEveryTime
        /// </summary>
        [Timeout(1500000)]
        [UnityTest]
        public IEnumerator MineEveryTime_FiveRuns_ReportsOreAndSmith()
        {
            yield return PlayCareer(CareerBotProfile.NewPlayerMineEveryTime, "career-bot-mine.txt");
        }

        private IEnumerator PlayCareer(CareerBotProfile profile, string reportFile)
        {
            var rng = new System.Random(System.Environment.TickCount);
            var logs = new List<RunLog>();

            for (var run = 1; run <= RunCount; run++)
            {
                var log = new RunLog { Index = run };
                var bankGoldBefore = _state.gold;   // Köz'de görünen banka: bu seferden önceki birikim.
                var bankOreBefore = _state.ore;
                var started = Time.time;

                // Bot, sefer başlamadan abone olur: Run sahnesi açılır açılmaz ilk kart teklifi yayınlanır.
                var bot = new CareerBot(profile, rng);
                bot.Subscribe();
                yield return ClickUntil("Canvas/HubPanel/DepartButton", () => SceneManager.GetActiveScene().name == SceneNames.Run);

                var deadline = started + RunTimeoutSeconds;
                while (!bot.RunEnded)
                {
                    if (Time.time > deadline) Assert.Fail($"{run}. sefer {RunTimeoutSeconds:0} saniyede bitmedi.");
                    yield return bot.Tick();
                }
                bot.Unsubscribe();

                var summary = bot.Summary;
                Assert.IsNotNull(summary, "sefer RunSummary yayınlandı");
                log.Victory = summary.Victory;
                log.Turn = summary.Turn;
                log.Seconds = Time.time - started;
                log.RunGold = summary.RunGold;
                log.TurnBonus = summary.TurnBonus;
                log.KandilBonus = summary.KandilBonus;
                log.Ore = summary.Ore;
                log.Taps = bot.Taps;
                log.Dodges = bot.Dodges;
                log.MineOffers = bot.MineOffers;
                log.MinesEntered = bot.MinesEntered;
                log.OreMined = bot.OreMined;

                // Banka Run sahnesindeyken diske yazılmış olmalı.
                var settled = SaveService.Load(_path);
                var details = $"{run}. sefer: tur {summary.Turn}, zafer {summary.Victory}, süre {log.Seconds:0.0} sn, sefer gold {summary.RunGold}, "
                              + $"tur ödülü {summary.TurnBonus}, Kandil bonusu {summary.KandilBonus}, ore {summary.Ore}; önce banka {bankGoldBefore} gold / {bankOreBefore} ore, "
                              + $"sonra kayıtta {settled.gold} gold / {settled.ore} ore; bot: {bot.CardsChosen} kart, {bot.Taps} dokunuş, {bot.Hits} isabet, "
                              + $"{bot.Rejected} boşa (beklemede), {bot.Kills} düşman öldü, {bot.Dodges} kaçınma; maden: {bot.MineOffers} turda teklif, {bot.MinesEntered} girilen, {bot.OreMined} ore";
                Debug.Log(details);
                Assert.Greater(bot.CardsChosen, 0, "bot en az bir kart seçebildi (dokunuşlar oyuna ulaşıyor). " + details);
                Assert.That(settled.gold, Is.EqualTo(bankGoldBefore + summary.TotalGold), "sefer gold'u (ödül ve Kandil bonusu dahil) bankaya eklendi. " + details);
                Assert.That(settled.ore, Is.EqualTo(bankOreBefore + summary.Ore), "sefer ore'u bankaya eklendi. " + details);

                yield return new WaitForSeconds(0.3f);
                var changesBefore = _metaChanges;
                yield return ClickUntil("Canvas/RunEndPanel/HomeButton", () => SceneManager.GetActiveScene().name == SceneNames.Hub);
                // Köz kaydı diskten okur: aynı değerler görünüyor mu (sahne değişince kayıt duruyor)?
                yield return WaitUntil(() => _metaChanges > changesBefore && _state != null, 5f, "Köz kaydı yüklemedi");
                Assert.AreEqual(settled.gold, _state.gold, "Köz'e dönünce bankadaki gold aynı");
                Assert.AreEqual(settled.ore, _state.ore, "Köz'e dönünce bankadaki ore aynı");

                yield return Shop(log);
                logs.Add(log);
            }

            var table = CareerReport.Format(logs);
            Debug.Log($"Last Lantern kariyer botu ({RunCount} sefer, {(profile.AlwaysTakeMine ? "yeni oyuncu, maden her zaman" : "yeni oyuncu")}):\n" + table);
            WriteReport(table, reportFile);

            Assert.AreEqual(RunCount, logs.Count);
            // Garanti yalnızca en iyi turun en fazla 1 gerisinde işler; daha geride biten sefer yükseltmesiz kalabilir.
            var best = 0;
            foreach (var log in logs)
            {
                if (best == 0 || log.Turn >= best - 1)
                {
                    Assert.IsNotEmpty(log.Bought, $"{log.Index}. seferden sonra en az bir yükseltme alınmalı (garanti)");
                }
                else
                {
                    Assert.AreEqual(0, log.KandilBonus, $"{log.Index}. sefer en iyi turun 2+ gerisinde: garanti işlemez");
                }
                best = Mathf.Max(best, log.Turn);
            }

            var last = logs[logs.Count - 1];
            Assert.Greater(last.TreeLevels + last.SwordLevel + last.ArmorLevel, 0, "beş sefer sonunda kalıcı ilerleme var");
            Assert.GreaterOrEqual(last.Turn, 1);
        }

        /// <summary>Python modelindeki shop(): parası yeten en ucuz yükseltme, bitene kadar.</summary>
        private IEnumerator Shop(RunLog log)
        {
            for (var guard = 0; guard < 100; guard++)
            {
                var pick = Cheapest(new MetaProgress(_tree, _equipment, _state));
                if (pick == null) break;

                string panel, button;
                if (pick.Kind.HasValue)
                {
                    panel = "Canvas/SmithPanel";
                    button = pick.Kind.Value + "Row";
                    yield return OpenPanel(panel, "Canvas/HubPanel/SmithButton");
                }
                else
                {
                    panel = "Canvas/TreePanel";
                    button = "Node_" + pick.NodeId;
                    yield return OpenPanel(panel, "Canvas/HubPanel/TreeButton");
                }
                yield return Buy(panel, button, () => _metaChanges);
                log.Bought.Add(pick.Name);
            }

            yield return ClosePanel("Canvas/TreePanel");
            yield return ClosePanel("Canvas/SmithPanel");

            var after = new MetaProgress(_tree, _equipment, _state);
            log.BankGold = after.Gold;
            log.BankOre = after.Ore;
            log.TreeLevels = after.TotalTreeLevels;
            log.SwordLevel = after.Level(EquipmentKind.Sword);
            log.ArmorLevel = after.Level(EquipmentKind.Armor);
        }

        /// <returns>Altın tutan en ucuz alınabilir yükseltme; eşitlikte ada göre (Python: (fiyat, ad)).</returns>
        private Pick Cheapest(MetaProgress meta)
        {
            Pick best = null;
            foreach (var node in _tree.nodes)
            {
                if (meta.CanBuy(node.id)) Consider(ref best, new Pick { Name = node.displayName, NodeId = node.id, Cost = meta.Cost(node.id), Key = node.id });
            }
            if (meta.CanBuy(EquipmentKind.Sword)) Consider(ref best, new Pick { Name = "Kılıç", Kind = EquipmentKind.Sword, Cost = meta.GoldCost(EquipmentKind.Sword), Key = "sword" });
            if (meta.CanBuy(EquipmentKind.Armor)) Consider(ref best, new Pick { Name = "Zırh", Kind = EquipmentKind.Armor, Cost = meta.GoldCost(EquipmentKind.Armor), Key = "armor" });
            return best;
        }

        private static void Consider(ref Pick best, Pick candidate)
        {
            if (best == null) { best = candidate; return; }
            if (candidate.Cost < best.Cost || (candidate.Cost == best.Cost && string.CompareOrdinal(candidate.Key, best.Key) < 0)) best = candidate;
        }

        // ---- yardımcılar ----

        private IEnumerator OpenPanel(string panelPath, string openButtonPath)
        {
            if (IsActive(panelPath)) yield break;

            // Aç düğmeleri Köz ekranında: başka bir ekran açıksa (ör. ağaçtan Demirci'ye geçiş) önce kapat.
            yield return ClosePanel("Canvas/TreePanel");
            yield return ClosePanel("Canvas/SmithPanel");
            yield return ClickUntil(openButtonPath, () => IsActive(panelPath));
        }

        private IEnumerator ClosePanel(string panelPath)
        {
            if (!IsActive(panelPath)) yield break;
            yield return ClickUntil(panelPath + "/BackButton", () => !IsActive(panelPath));
        }

        private void OnMetaChanged(MetaChanged evt)
        {
            _state = evt.State;
            _metaChanges++;
        }

        private const string DefaultReportFile = "career-bot.txt";
    }
}
