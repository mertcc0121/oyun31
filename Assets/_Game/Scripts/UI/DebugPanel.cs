using LastLantern.Events;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LastLantern.UI
{
    /// <summary>
    /// FPS, mevcut yağ ve akma hızını gösterir. Test butonları: hasar al, odayı atla,
    /// tüm düşmanları öldür, ölümsüzlük aç/kapa.
    /// </summary>
    public sealed class DebugPanel : MonoBehaviour
    {
        [SerializeField] private DebugConfig config;
        [SerializeField] private TMP_Text statsLabel;
        [SerializeField] private Button damageButton;
        [SerializeField] private TMP_Text damageButtonLabel;
        [SerializeField] private Button skipRoomButton;
        [SerializeField] private Button killAllButton;
        [SerializeField] private Button invulnerabilityButton;
        [SerializeField] private TMP_Text invulnerabilityLabel;

        private float _oil;
        private float _drain;
        private float _fps;
        private int _frames;
        private float _elapsed;
        private bool _invulnerable;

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
            EventBus.Subscribe<OilChanged>(OnOilChanged);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<OilChanged>(OnOilChanged);
        }

        private void Update()
        {
            _frames++;
            _elapsed += Time.unscaledDeltaTime;
            if (_elapsed < config.fpsSampleInterval) return;

            _fps = _frames / _elapsed;
            _frames = 0;
            _elapsed = 0f;
            statsLabel.SetText("FPS {0:0}\nYağ {1:1}\nAkma {2:2}/sn", _fps, _oil, _drain);
        }

        private void OnOilChanged(OilChanged evt)
        {
            _oil = evt.Current;
            _drain = evt.DrainPerSecond;
        }

        private void OnDamageClicked()
        {
            EventBus.Publish(new DamageRequested(config.debugDamage));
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
