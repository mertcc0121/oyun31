using LastLantern.Events;
using UnityEngine;

namespace LastLantern.Core.Lantern
{
    /// <summary>
    /// Fener ışığının menzilini HP'ye göre daraltır (GDD bölüm 6) ve boss'un 3. fazında geçici olarak
    /// kısar (LanternScaleChanged). Yalnızca görseldir.
    /// </summary>
    [RequireComponent(typeof(Light))]
    public sealed class LanternLight : MonoBehaviour
    {
        [SerializeField] private LanternConfig lanternConfig;

        private Light _light;
        private float _targetRadius;
        private float _healthFraction = 1f;
        private float _scale = 1f;

        private void Awake()
        {
            _light = GetComponent<Light>();
            _light.color = lanternConfig.color;
            _light.range = lanternConfig.fullRadius;
            _targetRadius = lanternConfig.fullRadius;
        }

        private void OnEnable()
        {
            EventBus.Subscribe<HeroHealthChanged>(OnHealthChanged);
            EventBus.Subscribe<LanternScaleChanged>(OnScaleChanged);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<HeroHealthChanged>(OnHealthChanged);
            EventBus.Unsubscribe<LanternScaleChanged>(OnScaleChanged);
        }

        private void Update()
        {
            _light.range = Mathf.MoveTowards(_light.range, _targetRadius,
                lanternConfig.radiusChangeSpeed * Time.deltaTime);
        }

        private void OnHealthChanged(HeroHealthChanged evt)
        {
            _healthFraction = LanternRadius.Fraction(evt.Normalized, lanternConfig);
            UpdateTarget();
        }

        private void OnScaleChanged(LanternScaleChanged evt)
        {
            _scale = Mathf.Clamp(evt.Scale, 0.05f, 1f);
            UpdateTarget();
        }

        private void UpdateTarget()
        {
            _targetRadius = lanternConfig.fullRadius * _healthFraction * _scale;
        }
    }
}
