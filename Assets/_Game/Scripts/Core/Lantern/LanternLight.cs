using LastLantern.Events;
using UnityEngine;

namespace LastLantern.Core.Lantern
{
    /// <summary>Fener ışığının menzilini HP'ye göre daraltır (GDD bölüm 6). Yalnızca görseldir.</summary>
    [RequireComponent(typeof(Light))]
    public sealed class LanternLight : MonoBehaviour
    {
        [SerializeField] private LanternConfig lanternConfig;

        private Light _light;
        private float _targetRadius;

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
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<HeroHealthChanged>(OnHealthChanged);
        }

        private void Update()
        {
            _light.range = Mathf.MoveTowards(_light.range, _targetRadius,
                lanternConfig.radiusChangeSpeed * Time.deltaTime);
        }

        private void OnHealthChanged(HeroHealthChanged evt)
        {
            _targetRadius = lanternConfig.fullRadius * LanternRadius.Fraction(evt.Normalized, lanternConfig);
        }
    }
}
