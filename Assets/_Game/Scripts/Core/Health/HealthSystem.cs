using LastLantern.Events;
using LastLantern.Progression.Meta;
using UnityEngine;

namespace LastLantern.Core.Health
{
    /// <summary>
    /// HealthModel'i sahnede çalıştırır: her kare HP akar (duraklatılmadıkça), hasar ve iyileştirme
    /// isteklerini uygular. Debug ölümsüzlüğü açıkken akma da durur.
    /// Maks HP, zırh, akma hızı ve başlangıç iksiri sefer için hazırlanan ayar kopyasından gelir.
    /// </summary>
    public sealed class HealthSystem : MonoBehaviour
    {
        [SerializeField] private HealthConfig config;

        private HealthConfig _run;
        private HealthModel _model;
        private bool _drainPaused;
        private bool _invulnerable;

        private void Awake()
        {
            _run = RunLoadout.Current?.Health ?? config;
            _model = new HealthModel(_run.maxHealth, _run.armor);
        }

        private void OnEnable()
        {
            EventBus.Subscribe<HeroDamageRequested>(OnDamageRequested);
            EventBus.Subscribe<HeroHealRequested>(OnHealRequested);
            EventBus.Subscribe<HpDrainPaused>(OnDrainPaused);
            EventBus.Subscribe<InvulnerabilityToggled>(OnInvulnerabilityToggled);
            EventBus.Subscribe<RunAbandonRequested>(OnAbandonRequested);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<HeroDamageRequested>(OnDamageRequested);
            EventBus.Unsubscribe<HeroHealRequested>(OnHealRequested);
            EventBus.Unsubscribe<HpDrainPaused>(OnDrainPaused);
            EventBus.Unsubscribe<InvulnerabilityToggled>(OnInvulnerabilityToggled);
            EventBus.Unsubscribe<RunAbandonRequested>(OnAbandonRequested);
        }

        private void Start()
        {
            _model.PublishState();
        }

        private void Update()
        {
            if (_drainPaused || _invulnerable) return;
            _model.Drain(Time.deltaTime, _run.hpDrainPerSecond);
        }

        private void OnDamageRequested(HeroDamageRequested evt)
        {
            var dealt = _model.TakeDamage(evt.Amount);
            if (dealt > 0f) EventBus.Publish(new HeroDamaged(dealt));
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

        private void OnAbandonRequested(RunAbandonRequested evt)
        {
            // "Seferi bitir" ölümle aynı yoldan gider: HeroDied (Abandoned) bütün sistemleri durdurur, TurnFlow seferi bitirir.
            _model.Abandon();
        }

        private void OnInvulnerabilityToggled(InvulnerabilityToggled evt)
        {
            _invulnerable = evt.Enabled;
        }
    }
}
