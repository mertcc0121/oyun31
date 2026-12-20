using LastLantern.Events;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LastLantern.UI
{
    /// <summary>FPS, mevcut yağ ve akma hızını gösterir; test için hasar butonu sunar.</summary>
    public sealed class DebugPanel : MonoBehaviour
    {
        [SerializeField] private DebugConfig config;
        [SerializeField] private TMP_Text statsLabel;
        [SerializeField] private Button damageButton;
        [SerializeField] private TMP_Text damageButtonLabel;

        private float _oil;
        private float _drain;
        private float _fps;
        private int _frames;
        private float _elapsed;

        private void Awake()
        {
            gameObject.SetActive(config.showPanel);
            damageButtonLabel.SetText("{0} hasar al", config.debugDamage);
            damageButton.onClick.AddListener(OnDamageClicked);
        }

        private void OnDestroy()
        {
            damageButton.onClick.RemoveListener(OnDamageClicked);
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
    }
}
