using LastLantern.Core.Oil;
using LastLantern.Events;
using UnityEngine;

namespace LastLantern.Core.Lantern
{
    /// <summary>Fener ışığının menzilini yağa göre daraltır (GDD bölüm 6).</summary>
    [RequireComponent(typeof(Light))]
    public sealed class LanternLight : MonoBehaviour
    {
        [SerializeField] private LanternConfig lanternConfig;
        [SerializeField] private OilConfig oilConfig;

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
            EventBus.Subscribe<OilChanged>(OnOilChanged);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<OilChanged>(OnOilChanged);
        }

        private void Update()
        {
            _light.range = Mathf.MoveTowards(_light.range, _targetRadius,
                lanternConfig.radiusChangeSpeed * Time.deltaTime);
        }

        private void OnOilChanged(OilChanged evt)
        {
            _targetRadius = lanternConfig.fullRadius * LanternRadius.Fraction(evt.Normalized, oilConfig);
        }
    }
}
