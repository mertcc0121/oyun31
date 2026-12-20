using LastLantern.Core.Health;
using LastLantern.Events;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace LastLantern.Core.Lantern
{
    /// <summary>HP uyarı eşiğinin altındayken vinyeti nabız gibi attırır ve fener ışığını titretir.</summary>
    public sealed class LowHpWarning : MonoBehaviour
    {
        [SerializeField] private LanternConfig lanternConfig;
        [SerializeField] private HealthConfig healthConfig;
        [SerializeField] private Light lanternLight;
        [SerializeField] private Volume volume;

        private Vignette _vignette;
        private bool _active;

        private void Awake()
        {
            // volume.profile, profilin bu sahneye özel bir kopyasını döndürür; asset değişmez.
            if (volume != null && volume.profile.TryGet(out _vignette))
            {
                _vignette.intensity.overrideState = true;
            }

            ApplyIdle();
        }

        private void OnEnable()
        {
            EventBus.Subscribe<HeroHealthChanged>(OnHealthChanged);
            EventBus.Subscribe<HeroDied>(OnHeroDied);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<HeroHealthChanged>(OnHealthChanged);
            EventBus.Unsubscribe<HeroDied>(OnHeroDied);
        }

        private void Update()
        {
            if (!_active) return;

            var time = Time.time;
            var pulse = Mathf.Sin(time * lanternConfig.vignettePulsesPerSecond * 2f * Mathf.PI) * 0.5f + 0.5f;
            if (_vignette != null)
            {
                _vignette.intensity.value = Mathf.Lerp(lanternConfig.vignetteMinIntensity,
                    lanternConfig.vignetteMaxIntensity, pulse);
            }

            var noise = Mathf.PerlinNoise(time * lanternConfig.flickerSpeed, 0f);
            lanternLight.intensity = lanternConfig.intensity * (1f - lanternConfig.flickerAmplitude * noise);
        }

        private void OnHealthChanged(HeroHealthChanged evt)
        {
            var shouldWarn = evt.Current > 0f && evt.Normalized < healthConfig.lowHealthThreshold;
            if (shouldWarn == _active) return;

            _active = shouldWarn;
            if (!_active) ApplyIdle();
        }

        private void OnHeroDied(HeroDied evt)
        {
            _active = false;
            lanternLight.intensity = 0f;
            if (_vignette != null) _vignette.intensity.value = lanternConfig.vignetteMaxIntensity;
        }

        private void ApplyIdle()
        {
            lanternLight.intensity = lanternConfig.intensity;
            if (_vignette != null) _vignette.intensity.value = 0f;
        }
    }
}
