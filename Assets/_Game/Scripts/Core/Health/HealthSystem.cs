using LastLantern.Events;
using UnityEngine;

namespace LastLantern.Core.Health
{
    /// <summary>HealthModel'i sahnede çalıştırır: hasar ve iyileşme isteklerini uygular.</summary>
    public sealed class HealthSystem : MonoBehaviour
    {
        [SerializeField] private HealthConfig config;

        private HealthModel _model;

        private void Awake()
        {
            _model = new HealthModel(config.maxHealth, config.armor);
        }

        private void OnEnable()
        {
            EventBus.Subscribe<HeroDamageRequested>(OnDamageRequested);
            EventBus.Subscribe<HeroHealRequested>(OnHealRequested);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<HeroDamageRequested>(OnDamageRequested);
            EventBus.Unsubscribe<HeroHealRequested>(OnHealRequested);
        }

        private void Start()
        {
            _model.PublishState();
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
    }
}
