using LastLantern.Combat.Hero;
using LastLantern.Core.Health;
using LastLantern.Core.Rooms;
using LastLantern.Core.Run;
using LastLantern.Events;
using LastLantern.Progression.Meta;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LastLantern.UI
{
    /// <summary>
    /// Geliştirme sırasında kullanılan debug paneli. Run sahnesinde: hasar al, odayı atla, tüm düşmanları
    /// öldür, ölümsüzlük aç/kapa. Köz sahnesinde: kaydı sıfırla, + gold, + ore.
    /// Düğmeler yalnızca sahnede varsa bağlanır; olmayan düğme hata vermez.
    /// Run sahnesinde panel oyun alanının üstüne biner (madendeki damarlar, boss'un sol yanı): dokunuşlar
    /// oraya gitsin diye maden ve boss savaşında, kamp ekranında ise başlığın arkasında kalmamak için
    /// gizlenir; oda bitince geri gelir.
    /// </summary>
    public sealed class DebugPanel : MonoBehaviour
    {
        [SerializeField] private DebugConfig config;
        [SerializeField] private HealthConfig health;
        [SerializeField] private TMP_Text statsLabel;
        [SerializeField] private Button damageButton;
        [SerializeField] private TMP_Text damageButtonLabel;
        [SerializeField] private Button skipRoomButton;
        [SerializeField] private Button killAllButton;
        [SerializeField] private Button invulnerabilityButton;
        [SerializeField] private TMP_Text invulnerabilityLabel;
        [SerializeField] private Button resetSaveButton;
        [SerializeField] private Button addGoldButton;
        [SerializeField] private TMP_Text addGoldButtonLabel;
        [SerializeField] private Button addOreButton;
        [SerializeField] private TMP_Text addOreButtonLabel;

        private float _health;
        private int _turn;
        private float _fps;
        private int _frames;
        private float _elapsed;
        private bool _invulnerable;
        private bool _drainPaused;

        private const int HiddenForMine = 1;
        private const int HiddenForBoss = 2;
        private const int HiddenForCamp = 4;
        private int _hiddenFor;
        private bool _shown = true;

        private void Awake()
        {
            gameObject.SetActive(config.showPanel);

            if (damageButton != null)
            {
                damageButtonLabel.SetText("{0} hasar al", config.debugDamage);
                damageButton.onClick.AddListener(OnDamageClicked);
            }
            if (skipRoomButton != null) skipRoomButton.onClick.AddListener(OnSkipRoomClicked);
            if (killAllButton != null) killAllButton.onClick.AddListener(OnKillAllClicked);
            if (invulnerabilityButton != null)
            {
                invulnerabilityButton.onClick.AddListener(OnInvulnerabilityClicked);
                ShowInvulnerability();
            }
            if (resetSaveButton != null) resetSaveButton.onClick.AddListener(OnResetSaveClicked);
            if (addGoldButton != null)
            {
                addGoldButtonLabel.SetText("+{0} gold", config.debugGold);
                addGoldButton.onClick.AddListener(OnAddGoldClicked);
            }
            if (addOreButton != null)
            {
                addOreButtonLabel.SetText("+{0} ore", config.debugOre);
                addOreButton.onClick.AddListener(OnAddOreClicked);
            }
        }

        private void OnDestroy()
        {
            if (damageButton != null) damageButton.onClick.RemoveListener(OnDamageClicked);
            if (skipRoomButton != null) skipRoomButton.onClick.RemoveListener(OnSkipRoomClicked);
            if (killAllButton != null) killAllButton.onClick.RemoveListener(OnKillAllClicked);
            if (invulnerabilityButton != null) invulnerabilityButton.onClick.RemoveListener(OnInvulnerabilityClicked);
            if (resetSaveButton != null) resetSaveButton.onClick.RemoveListener(OnResetSaveClicked);
            if (addGoldButton != null) addGoldButton.onClick.RemoveListener(OnAddGoldClicked);
            if (addOreButton != null) addOreButton.onClick.RemoveListener(OnAddOreClicked);
        }

        private void OnEnable()
        {
            EventBus.Subscribe<HeroHealthChanged>(OnHealthChanged);
            EventBus.Subscribe<TurnStarted>(OnTurnStarted);
            EventBus.Subscribe<HpDrainPaused>(OnDrainPaused);
            EventBus.Subscribe<RoomTimerChanged>(OnTimerChanged);
            EventBus.Subscribe<RoomEntered>(OnRoomEntered);
            EventBus.Subscribe<BossStarted>(OnBossStarted);
            EventBus.Subscribe<RoomCompleted>(OnRoomCompleted);
            EventBus.Subscribe<RunEnded>(OnRunEnded);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<HeroHealthChanged>(OnHealthChanged);
            EventBus.Unsubscribe<TurnStarted>(OnTurnStarted);
            EventBus.Unsubscribe<HpDrainPaused>(OnDrainPaused);
            EventBus.Unsubscribe<RoomTimerChanged>(OnTimerChanged);
            EventBus.Unsubscribe<RoomEntered>(OnRoomEntered);
            EventBus.Unsubscribe<BossStarted>(OnBossStarted);
            EventBus.Unsubscribe<RoomCompleted>(OnRoomCompleted);
            EventBus.Unsubscribe<RunEnded>(OnRunEnded);
        }

        private void OnTimerChanged(RoomTimerChanged evt)
        {
            SetHidden(HiddenForMine, evt.Remaining > 0f);
        }

        private void OnRoomEntered(RoomEntered evt)
        {
            if (evt.Kind == RoomKind.Camp) SetHidden(HiddenForCamp, true);
        }

        private void OnBossStarted(BossStarted evt)
        {
            SetHidden(HiddenForBoss, true);
        }

        private void OnRoomCompleted(RoomCompleted evt)
        {
            _hiddenFor &= ~(HiddenForBoss | HiddenForCamp);
            ApplyVisibility();
        }

        private void OnRunEnded(RunEnded evt)
        {
            _hiddenFor &= ~(HiddenForBoss | HiddenForCamp);
            ApplyVisibility();
        }

        /// <summary>
        /// Panel nesnesi kapatılmaz (kapalı nesne geri geliş olayını duyamaz); çizimler ve düğmeler kapatılır,
        /// dokunuşlar altındaki oyuna geçer. Birden fazla sebep varken hepsi kalkınca geri gelir.
        /// </summary>
        private void SetHidden(int reason, bool hidden)
        {
            _hiddenFor = hidden ? _hiddenFor | reason : _hiddenFor & ~reason;
            ApplyVisibility();
        }

        private void ApplyVisibility()
        {
            var show = _hiddenFor == 0;
            if (show == _shown) return;

            _shown = show;
            foreach (var graphic in GetComponentsInChildren<Graphic>(true)) graphic.enabled = show;
            foreach (var button in GetComponentsInChildren<Button>(true)) button.enabled = show;
        }

        private void Update()
        {
            _frames++;
            _elapsed += Time.unscaledDeltaTime;
            if (_elapsed < config.fpsSampleInterval) return;

            _fps = _frames / _elapsed;
            _frames = 0;
            _elapsed = 0f;
            if (health == null)
            {
                // Köz gibi savaş sistemlerinin olmadığı sahnede HP ve tur anlamı taşımaz.
                statsLabel.SetText("FPS {0:0}", _fps);
                return;
            }
            var drain = !_drainPaused && !_invulnerable ? DrainPerSecond() : 0f;
            statsLabel.SetText("FPS {0:0}\nHP {1:1}  akma {2:1}/sn\nTur {3}", _fps, _health, drain, _turn);
        }

        private float DrainPerSecond()
        {
            // Sefer için hazırlanmışsa (Fitil uygulanmış) o değer gösterilir.
            var run = RunLoadout.Current?.Health;
            return run != null ? run.hpDrainPerSecond : health.hpDrainPerSecond;
        }

        private void OnHealthChanged(HeroHealthChanged evt)
        {
            _health = evt.Current;
        }

        private void OnDrainPaused(HpDrainPaused evt)
        {
            _drainPaused = evt.Paused;
        }

        private void OnTurnStarted(TurnStarted evt)
        {
            _turn = evt.Turn;
        }

        private void OnDamageClicked()
        {
            EventBus.Publish(new HeroDamageRequested(config.debugDamage));
        }

        private static void OnSkipRoomClicked()
        {
            EventBus.Publish(new SkipRoomRequested());
        }

        private static void OnKillAllClicked()
        {
            EventBus.Publish(new KillAllEnemiesRequested());
        }

        private void OnInvulnerabilityClicked()
        {
            _invulnerable = !_invulnerable;
            EventBus.Publish(new InvulnerabilityToggled(_invulnerable));
            ShowInvulnerability();
        }

        private static void OnResetSaveClicked()
        {
            EventBus.Publish(new SaveResetRequested());
        }

        private void OnAddGoldClicked()
        {
            EventBus.Publish(new DebugGoldRequested(config.debugGold));
        }

        private void OnAddOreClicked()
        {
            EventBus.Publish(new DebugOreRequested(config.debugOre));
        }

        private void ShowInvulnerability()
        {
            invulnerabilityLabel.SetText(_invulnerable ? "Ölümsüzlük: Açık" : "Ölümsüzlük: Kapalı");
        }
    }
}
