using System.Collections;
using LastLantern.Core.Boot;
using LastLantern.Events;
using LastLantern.Progression.Meta;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using static LastLantern.Tests.PlayMode.PlayModeHelpers;

namespace LastLantern.Tests.PlayMode
{
    /// <summary>
    /// Köz ekranları uçtan uca: kaynak dolu geçici bir kayıtla, düğmelere gerçek dokunuşlarla Kandil Ağacı'ndan
    /// iki düğüm, Demirci'den kılıç ve zırh alınır. Ekranda yapılan her alışverişin kayda işlediği doğrulanır.
    /// Kayıt geçici bir dosyadır; geliştiricinin kendi kaydına dokunulmaz.
    /// </summary>
    public class ShopScreensTests
    {
        private const string TreePath = "Assets/_Game/Data/Meta/SkillTreeConfig.asset";
        private const string EquipmentPath = "Assets/_Game/Data/Meta/EquipmentConfig.asset";
        private const string Tree = "Canvas/TreePanel";
        private const string Smith = "Canvas/SmithPanel";
        private const string Hub = "Canvas/HubPanel";

        private string _path;
        private string _oldOverride;
        private SaveData _state;
        private int _metaChanges;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            BotInput.RouteInputToGameWhileUnfocused();
            Assert.IsNotNull(LoadConfig<SkillTreeConfig>(TreePath), "SkillTreeConfig.asset testte yüklenemedi");
            Assert.IsNotNull(LoadConfig<EquipmentConfig>(EquipmentPath), "EquipmentConfig.asset testte yüklenemedi");

            _oldOverride = SaveService.OverridePath;
            _path = NewTempSavePath("shop");
            SaveService.OverridePath = _path;
            SaveService.Delete(_path);

            _state = null;
            _metaChanges = 0;
            EventBus.Subscribe<MetaChanged>(OnMetaChanged);
            SceneManager.LoadScene(SceneNames.Hub);
            yield return WaitUntil(() => _state != null, 5f, "Köz kaydı yüklemedi");
            Assert.AreEqual(0, _state.gold, "yeni kayıt boş başlar");
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            EventBus.Unsubscribe<MetaChanged>(OnMetaChanged);
            SaveService.Delete(_path);
            SaveService.OverridePath = _oldOverride;
            BotInput.RestoreInputSettings();
            yield return null;
        }

        [UnityTest]
        public IEnumerator Hub_BuysNodesSwordAndArmor_ThroughRealButtons()
        {
            // Bankaya kaynak: Köz'deki "+ gold" ve "+ ore" düğmelerinin yayınladığı olaylar.
            yield return AddToBank(() => EventBus.Publish(new DebugGoldRequested(100)));
            yield return AddToBank(() => EventBus.Publish(new DebugOreRequested(30)));

            // ---- Kandil Ağacı ----
            yield return ClickUntil(Hub + "/TreeButton", () => IsActive(Tree));
            Assert.IsNull(BotInput.FindDeep(Tree, "Node_kritik"), "Keskin Bilek 2 yokken Kritik Göz kilitli, basılamaz");
            StringAssert.EndsWith("Kilitli: Keskin Bilek 2", TextOf(Tree, "Node_kritik"));
            StringAssert.Contains("Seviye 0/74", Label(Tree + "/Summary"));

            yield return Buy(Tree, "Node_beden", () => _metaChanges);     // 4 gold
            yield return Buy(Tree, "Node_keskin", () => _metaChanges);    // 5 gold
            yield return Buy(Tree, "Node_keskin", () => _metaChanges);    // 9 gold

            StringAssert.Contains("Seviye 1/10", TextOf(Tree, "Node_beden"));
            StringAssert.Contains("Seviye 2/10", TextOf(Tree, "Node_keskin"));
            StringAssert.EndsWith("17 gold", TextOf(Tree, "Node_keskin"), "üçüncü seviyenin fiyatı");
            Assert.IsNotNull(BotInput.FindDeep(Tree, "Node_kritik"), "Keskin Bilek 2 olunca Kritik Göz açılır");
            StringAssert.Contains("Seviye 3/74", Label(Tree + "/Summary"));

            // ---- Köz ekranı üzerinden Demirci'ye ----
            yield return ClickUntil(Tree + "/BackButton", () => IsActive(Hub));
            yield return ClickUntil(Hub + "/SmithButton", () => IsActive(Smith));
            yield return Buy(Smith, "SwordRow", () => _metaChanges);      // 10 gold + 2 ore
            yield return Buy(Smith, "ArmorRow", () => _metaChanges);      // 10 gold + 2 ore

            StringAssert.Contains("Tık hasarı 9", TextOf(Smith, "SwordRow"));
            StringAssert.Contains("Seviye 1/20", TextOf(Smith, "SwordRow"));
            StringAssert.EndsWith("18 gold + 3 ore", TextOf(Smith, "SwordRow"), "kılıcın ikinci seviyesinin fiyatı");
            StringAssert.Contains("Alınan hasar −%4", TextOf(Smith, "ArmorRow"));
            StringAssert.Contains("Seviye 1/10", TextOf(Smith, "ArmorRow"));
            StringAssert.Contains("Gold 62", Label(Smith + "/Summary"));

            yield return ClickUntil(Smith + "/BackButton", () => IsActive(Hub));

            // ---- Kayıt: ekranda yapılan her alışveriş diske işledi mi? ----
            var onDisk = SaveService.Load(_path);
            Assert.AreEqual(1, onDisk.TreeLevel("beden"));
            Assert.AreEqual(2, onDisk.TreeLevel("keskin"));
            Assert.AreEqual(1, onDisk.swordLevel);
            Assert.AreEqual(1, onDisk.armorLevel);
            Assert.AreEqual(100 - 4 - 5 - 9 - 10 - 10, onDisk.gold, "Sağlam Beden 4, Keskin Bilek 5 ve 9, kılıç 10, zırh 10");
            Assert.AreEqual(30 - 2 - 2, onDisk.ore, "kılıç 2 ore, zırh 2 ore");

            // ---- Cüzdan ----
            StringAssert.AreEqualIgnoringCase("Gold 62", Label("Canvas/GoldLabel"));
            StringAssert.AreEqualIgnoringCase("Ore 26", Label("Canvas/OreLabel"));
        }

        /// <summary>Debug düğmelerinin olayını yayınlar ve bankanın değişmesini bekler.</summary>
        private IEnumerator AddToBank(System.Action publish)
        {
            var before = _metaChanges;
            publish();
            yield return WaitUntil(() => _metaChanges > before, 2f, "banka değişmedi");
        }

        private void OnMetaChanged(MetaChanged evt)
        {
            _state = evt.State;
            _metaChanges++;
        }
    }
}
