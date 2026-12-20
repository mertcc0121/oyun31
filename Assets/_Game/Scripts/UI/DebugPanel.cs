using LastLantern.Events;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LastLantern.UI
{
    /// <summary>
    /// FPS, HP, HP akma hızı ve turu gösterir. Test butonları: hasar al, odayı atla,
    /// tüm düşmanları öldür, ölümsüzlük aç/kapa.
    /// </summary>
    public sealed class DebugPanel : MonoBehaviour
    {
        [SerializeField] private DebugConfig config;
        [SerializeField] private Core.Health.HealthConfig health;
        [SerializeField] private TMP_Text statsLabel;
        [SerializeField] private Button damageButton;
        [SerializeField] private TMP_Text damageButtonLabel;
        [SerializeField] private Button skipRoomButton;
        [SerializeField] private Button killAllButton;
        [SerializeField] private Button invulnerabilityButton;
        [SerializeField] private TMP_Text invulnerabilityLabel;

        private float _health;
        private int _turn;
        private float _fps;
        private int _frames;
        private float _elapsed;
        private bool _invulnerable;
        private bool _drainPaused;

        private void Awake()
        {
            gameObject.SetActive(config.showPanel);
            damageButtonLabel.SetText("{0} hasar al", config.debugDamage);
            damageButton.onClick.AddListener(OnDamageClicked);
            skipRoomButton.onClick.AddListener(OnSkipRoomClicked);
            killAllButton.onClick.AddListener(OnKillAllClicked);
            invulnerabilityButton.onClick.AddListener(OnInvulnerabilityClicked);
            ShowInvulnerability();
        }

        private void OnDestroy()
        {
            damageButton.onClick.RemoveListener(OnDamageClicked);
            skipRoomButton.onClick.RemoveListener(OnSkipRoomClicked);
            killAllButton.onClick.RemoveListener(OnKillAllClicked);
            invulnerabilityButton.onClick.RemoveListener(OnInvulnerabilityClicked);
        }

        private void OnEnable()
        {
            EventBus.Subscribe<HeroHealthChanged>(OnHealthChanged);
            EventBus.Subscribe<TurnStarted>(OnTurnStarted);
            EventBus.Subscribe<HpDrainPaused>(OnDrainPaused);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<HeroHealthChanged>(OnHealthChanged);
            EventBus.Unsubscribe<TurnStarted>(OnTurnStarted);
            EventBus.Unsubscribe<HpDrainPaused>(OnDrainPaused);
        }

        private void Update()
        {
            _frames++;
            _elapsed += Time.unscaledDeltaTime;
            if (_elapsed < config.fpsSampleInterval) return;

            _fps = _frames / _elapsed;
            _frames = 0;
            _elapsed = 0f;
            var drain = _drainPaused || _invulnerable ? 0f : health.hpDrainPerSecond;
            statsLabel.SetText("FPS {0:0}\nHP {1:1}  akma {2:1}/sn\nTur {3}", _fps, _health, drain, _turn);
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

        private void ShowInvulnerability()
        {
            invulnerabilityLabel.SetText(_invulnerable ? "Ölümsüzlük: Açık" : "Ölümsüzlük: Kapalı");
        }
    }
}
