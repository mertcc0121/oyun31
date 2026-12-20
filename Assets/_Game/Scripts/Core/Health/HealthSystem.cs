using LastLantern.Events;
using UnityEngine;

namespace LastLantern.Core.Health
{
    /// <summary>
    /// HealthModel'i sahnede çalıştırır: her kare HP akar (duraklatılmadıkça), hasar ve iyileşme
    /// isteklerini uygular. Debug ölümsüzlüğü açıkken akma da durur.
    /// </summary>
    public sealed class HealthSystem : MonoBehaviour
    {
        [SerializeField] private HealthConfig config;

        private HealthModel _model;
        private bool _drainPaused;
        private bool _invulnerable;

        private void Awake()
        {
            _model = new HealthModel(config.maxHealth, config.armor);
        }

        private void OnEnable()
        {
            EventBus.Subscribe<HeroDamageRequested>(OnDamageRequested);
            EventBus.Subscribe<HeroHealRequested>(OnHealRequested);
            EventBus.Subscribe<HpDrainPaused>(OnDrainPaused);
            EventBus.Subscribe<InvulnerabilityToggled>(OnInvulnerabilityToggled);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<HeroDamageRequested>(OnDamageRequested);
            EventBus.Unsubscribe<HeroHealRequested>(OnHealRequested);
            EventBus.Unsubscribe<HpDrainPaused>(OnDrainPaused);
            EventBus.Unsubscribe<InvulnerabilityToggled>(OnInvulnerabilityToggled);
        }

        private void Start()
        {
            _model.PublishState();
        }

        private void Update()
        {
            if (_drainPaused || _invulnerable) return;
            _model.Drain(Time.deltaTime, config.hpDrainPerSecond);
        }

        private void OnDamageRequested(HeroDamageRequested evt)
        {
            _model.TakeDamage(evt.Amount);
        }

        private void OnHealRequested(HeroHealRequested evt)
        {
            if (evt.Full) _model.HealFull();
            else _model.Heal(evt.Amount);
        }

        private void OnDrainPaused(HpDrainPaused evt)
        {
            _drainPaused = evt.Paused;
        }

        private void OnInvulnerabilityToggled(InvulnerabilityToggled evt)
        {
            _invulnerable = evt.Enabled;
        }
    }
}
