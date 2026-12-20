using System.Collections.Generic;
using LastLantern.Events;
using UnityEngine;

namespace LastLantern.Combat.Hero
{
    /// <summary>
    /// Kahramanın saldırıları: en yakın düşmana otomatik saldırı, Fener Parlaması, kaçınma.
    /// Düşmanları EnemySpawned / EnemyRemoved olaylarından tanır; hasarı olayla gönderir.
    /// </summary>
    public sealed class HeroCombat : MonoBehaviour
    {
        [SerializeField] private HeroCombatConfig config;

        private readonly Dictionary<int, Transform> _targets = new Dictionary<int, Transform>();
        private readonly List<int> _hitBuffer = new List<int>();
        private HeroCombatState _state;
        private bool _disabled;

        private void Awake()
        {
            _state = new HeroCombatState(config);
        }

        private void OnEnable()
        {
            EventBus.Subscribe<EnemySpawned>(OnEnemySpawned);
            EventBus.Subscribe<EnemyRemoved>(OnEnemyRemoved);
            EventBus.Subscribe<FlareRequested>(OnFlareRequested);
            EventBus.Subscribe<DodgeRequested>(OnDodgeRequested);
            EventBus.Subscribe<OilDepleted>(OnOilDepleted);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<EnemySpawned>(OnEnemySpawned);
            EventBus.Unsubscribe<EnemyRemoved>(OnEnemyRemoved);
            EventBus.Unsubscribe<FlareRequested>(OnFlareRequested);
            EventBus.Unsubscribe<DodgeRequested>(OnDodgeRequested);
            EventBus.Unsubscribe<OilDepleted>(OnOilDepleted);
        }

        private void Update()
        {
            _state.Tick(Time.deltaTime);
            EventBus.Publish(new CooldownsChanged(_state.FlareCooldownRemaining, config.flareCooldown,
                _state.DodgeCooldownRemaining, config.dodgeCooldown));

            if (_disabled) return;

            var target = NearestTarget();
            if (_state.TryAutoAttack(target >= 0))
            {
                EventBus.Publish(new EnemyDamageRequested(target, config.autoAttackDamage, 0f));
            }
        }

        private int NearestTarget()
        {
            var origin = transform.position;
            var best = -1;
            var bestDistance = config.autoAttackRange;
            foreach (var pair in _targets)
            {
                if (pair.Value == null) continue;
                var distance = Vector3.Distance(origin, pair.Value.position);
                if (distance > bestDistance) continue;
                bestDistance = distance;
                best = pair.Key;
            }
            return best;
        }

        private void OnFlareRequested(FlareRequested evt)
        {
            if (_disabled || !_state.TryFlare()) return;

            var origin = transform.position;
            var forward = transform.forward;
            _hitBuffer.Clear();
            foreach (var pair in _targets)
            {
                if (pair.Value == null) continue;
                if (FlareCone.Contains(origin, forward, pair.Value.position, config.flareConeAngle, config.flareRange))
                {
                    _hitBuffer.Add(pair.Key);
                }
            }

            EventBus.Publish(new FlareFired());
            // Hasar düşmanı öldürüp _targets'ı değiştirebilir; bu yüzden önce liste çıkarıldı.
            foreach (var id in _hitBuffer)
            {
                EventBus.Publish(new EnemyDamageRequested(id, config.flareDamage, config.flareStunSeconds));
            }
        }

        private void OnDodgeRequested(DodgeRequested evt)
        {
            if (_disabled || !_state.TryDodge()) return;
            EventBus.Publish(new DodgeStarted(evt.Direction, config.dodgeDuration));
        }

        private void OnEnemySpawned(EnemySpawned evt)
        {
            _targets[evt.Id] = evt.Transform;
        }

        private void OnEnemyRemoved(EnemyRemoved evt)
        {
            _targets.Remove(evt.Id);
        }

        private void OnOilDepleted(OilDepleted evt)
        {
            _disabled = true;
        }
    }
}
