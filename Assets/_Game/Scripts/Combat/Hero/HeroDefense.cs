using LastLantern.Events;
using UnityEngine;

namespace LastLantern.Combat.Hero
{
    /// <summary>Düşman vuruşlarını kaçınma ve ölümsüzlüğe göre süzer, isabet edenleri HP hasarı olarak iletir.</summary>
    public sealed class HeroDefense : MonoBehaviour
    {
        private readonly DefenseModel _model = new DefenseModel();

        private void OnEnable()
        {
            EventBus.Subscribe<HeroAttacked>(OnHeroAttacked);
            EventBus.Subscribe<DodgeStarted>(OnDodgeStarted);
            EventBus.Subscribe<InvulnerabilityToggled>(OnInvulnerabilityToggled);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<HeroAttacked>(OnHeroAttacked);
            EventBus.Unsubscribe<DodgeStarted>(OnDodgeStarted);
            EventBus.Unsubscribe<InvulnerabilityToggled>(OnInvulnerabilityToggled);
        }

        private void Update()
        {
            _model.Tick(Time.deltaTime);
        }

        private void OnHeroAttacked(HeroAttacked evt)
        {
            var damage = _model.Resolve(evt.Damage);
            if (damage <= 0f) return;

            EventBus.Publish(new HeroDamageRequested(damage));
            EventBus.Publish(new HeroHitLanded(evt.SourceId, damage));
        }

        private void OnDodgeStarted(DodgeStarted evt)
        {
            _model.StartDodge(evt.Duration);
        }

        private void OnInvulnerabilityToggled(InvulnerabilityToggled evt)
        {
            _model.Invulnerable = evt.Enabled;
        }
    }
}
