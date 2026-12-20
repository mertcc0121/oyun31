using LastLantern.Core.Oil;
using LastLantern.Events;
using UnityEngine;

namespace LastLantern.Core.Lantern
{
    /// <summary>Fener ışığının menzilini yağa göre daraltır (GDD bölüm 6); Parlama anında kısa süre genişletir.</summary>
    [RequireComponent(typeof(Light))]
    public sealed class LanternLight : MonoBehaviour
    {
        [SerializeField] private LanternConfig lanternConfig;
        [SerializeField] private OilConfig oilConfig;

        private Light _light;
        private float _targetRadius;
        private float _baseRange;
        private float _flareRemaining;

        private void Awake()
        {
            _light = GetComponent<Light>();
            _light.color = lanternConfig.color;
            _light.range = lanternConfig.fullRadius;
            _targetRadius = lanternConfig.fullRadius;
            _baseRange = lanternConfig.fullRadius;
        }

        private void OnEnable()
        {
            EventBus.Subscribe<OilChanged>(OnOilChanged);
            EventBus.Subscribe<FlareFired>(OnFlareFired);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<OilChanged>(OnOilChanged);
            EventBus.Unsubscribe<FlareFired>(OnFlareFired);
        }

        private void Update()
        {
            _baseRange = Mathf.MoveTowards(_baseRange, _targetRadius,
                lanternConfig.radiusChangeSpeed * Time.deltaTime);

            var boost = 0f;
            if (_flareRemaining > 0f)
            {
                _flareRemaining = Mathf.Max(0f, _flareRemaining - Time.deltaTime);
                boost = lanternConfig.flareRangeBoost * (_flareRemaining / lanternConfig.flareFadeSeconds);
            }

            _light.range = _baseRange + boost;
        }

        private void OnFlareFired(FlareFired evt)
        {
            _flareRemaining = lanternConfig.flareFadeSeconds;
        }

        private void OnOilChanged(OilChanged evt)
        {
            _targetRadius = lanternConfig.fullRadius * LanternRadius.Fraction(evt.Normalized, oilConfig);
        }
    }
}
