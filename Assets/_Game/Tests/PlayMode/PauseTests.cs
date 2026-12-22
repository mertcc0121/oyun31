using System.Collections;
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
    /// Duraklatma gerçek Run sahnesinde, gerçek düğmelerle: savaş durur ve sürer; arka plan kaydı ve
    /// "Seferi bitir" kazancı bankaya yazar. Kayıt geçici bir dosyadır.
    /// </summary>
    public class PauseTests
    {
        private const string PauseButton = "Canvas/PauseButton";
        private const string Panel = "Canvas/PausePanel";

        private string _path;
        private string _oldOverride;
        private float _hp;
        private Transform _enemy;
        private int _taps;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            BotInput.RouteInputToGameWhileUnfocused();
            _oldOverride = SaveService.OverridePath;
            _path = NewTempSavePath("pause");
            SaveService.OverridePath = _path;
            var save = SaveData.Fresh();
            // En ucuz yükseltme 47 gold: garanti işleseydi 26 gold'luk kazanç 47'ye tamamlanırdı.
            foreach (var id in new[] { "beden", "keskin", "cabuk", "altin" }) save.SetTreeLevel(id, 4);
            save.SetTreeLevel("fitil", 3);
            foreach (var id in new[] { "kritik", "cevik", "sandik" }) save.SetTreeLevel(id, 1);
            save.SetTreeLevel("kazma", 2);
            save.swordLevel = 3;
            save.armorLevel = 3;
            SaveService.Save(_path, save);

            _hp = 0f;
            _enemy = null;
            _taps = 0;
            EventBus.Subscribe<HeroHealthChanged>(OnHealth);
            EventBus.Subscribe<EnemySpawned>(OnSpawned);
            EventBus.Subscribe<ScreenTapped>(OnTapped);
            SceneManager.LoadScene(SceneNames.Run);
            yield return WaitUntil(() => _hp > 0f, 10f, "Run sahnesi açılmadı");

            yield return null;
            EventBus.Publish(new RoomChosen(1, 0));
            yield return WaitUntil(() => _enemy != null, 10f, "düşman doğmadı");
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            EventBus.Unsubscribe<HeroHealthChanged>(OnHealth);
            EventBus.Unsubscribe<EnemySpawned>(OnSpawned);
            EventBus.Unsubscribe<ScreenTapped>(OnTapped);
            BotInput.RestoreInputSettings();
            // Sahne kapanır ki Play Mode'dan çıkarken yarım sefer yeniden kaydedilmesin.
            SceneManager.LoadScene(SceneNames.Hub);
            yield return null;
            yield return null;
            SaveService.Delete(_path);
            SaveService.OverridePath = _oldOverride;
        }

        private void OnHealth(HeroHealthChanged evt) => _hp = evt.Current;
        private void OnSpawned(EnemySpawned evt) => _enemy = evt.Transform;
        private void OnTapped(ScreenTapped evt) => _taps++;

        [UnityTest]
        public IEnumerator PauseButton_FreezesTheFight_AndResumeContinues()
        {
            yield return ClickUntil(PauseButton, () => IsActive(Panel));
            var hp = _hp;
            var z = _enemy.position.z;
            var taps = _taps;
            yield return new WaitForSecondsRealtime(1f);
            yield return BotInput.Tap(new Vector2(Screen.width * 0.5f, Screen.height * 0.95f));

            Assert.AreEqual(hp, _hp, "HP akmaz");
            Assert.AreEqual(z, _enemy.position.z, "düşman yürümez");
            Assert.AreEqual(taps, _taps, "duraklamada dokunuş oyuna gitmez");

            yield return ClickUntil(Panel + "/ResumeButton", () => !IsActive(Panel));
            yield return new WaitForSecondsRealtime(0.5f);
            Assert.Less(_hp, hp, "HP yine akar");
            Assert.Less(_enemy.position.z, z, "düşman yine yürür");
        }

        [UnityTest]
        public IEnumerator Background_SavesAndPauses_ThenEndRunBanksOnce_AndReturnsToHub()
        {
            EventBus.Publish(new EnemyKilled(-1, 20));
            EventBus.Publish(new OreGained(3));

            // Unity'nin telefonda çağıracağı yöntem.
            Object.FindAnyObjectByType<RunPause>().SendMessage("OnApplicationPause", true);
            Assert.AreEqual(0f, Time.timeScale);
            Assert.IsTrue(IsActive(Panel));
            var disk = SaveService.Load(_path);
            Assert.AreEqual(20 + 6, disk.gold, "uygulama şimdi öldürülse kazanç kayıtta");
            Assert.AreEqual(3, disk.ore);

            Object.FindAnyObjectByType<RunPause>().SendMessage("OnApplicationPause", false);
            Assert.IsTrue(IsActive(Panel), "dönünce duraklamış kalır");

            yield return ClickUntil(Panel + "/EndRunButton", () => IsActive("Canvas/RunEndPanel"));
            Assert.IsFalse(IsActive(Panel));
            Assert.IsFalse(IsActive(PauseButton));
            Assert.AreEqual(1f, Time.timeScale);
            disk = SaveService.Load(_path);
            Assert.AreEqual(26, disk.gold, "kazanç bir kez sayıldı, garanti işlemedi");
            Assert.AreEqual(1, disk.bestTurn);
            Assert.AreEqual(3, disk.ore);

            yield return ClickUntil("Canvas/RunEndPanel/HomeButton",
                () => SceneManager.GetActiveScene().name == SceneNames.Hub);
        }
    }
}
