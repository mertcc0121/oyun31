using System.Collections.Generic;
using LastLantern.Events;
using LastLantern.Progression.Meta;
using UnityEngine;

namespace LastLantern.Combat.Hero
{
    /// <summary>
    /// Kahramanın saldırıları: dokunulan düşmana tık hasarı (bekleme süreli, kuyruksuz), açıldıysa en yakın
    /// düşmana oto-atak (tık beklemesinden bağımsız), kaçınma.
    /// Düşmanları EnemySpawned / EnemyRemoved olaylarından tanır; hasarı olayla gönderir.
    /// Değerleri sefer için hazırlanan ayar kopyasından okur (kılıç ve Kandil Ağacı uygulanmış).
    /// </summary>
    public sealed class HeroCombat : MonoBehaviour
    {
        [SerializeField] private HeroCombatConfig config;

        private readonly Dictionary<int, Transform> _targets = new Dictionary<int, Transform>();
        private HeroCombatState _state;
        private HeroCombatConfig _run;
        private bool _disabled;
        private float _shownDodge = -1f;
        private float _shownTap = -1f;

        private void Awake()
        {
            _run = RunLoadout.Current?.Combat ?? config;
            _state = new HeroCombatState(_run);
        }

        private void OnEnable()
        {
            EventBus.Subscribe<EnemySpawned>(OnEnemySpawned);
            EventBus.Subscribe<EnemyRemoved>(OnEnemyRemoved);
            EventBus.Subscribe<TapAttackRequested>(OnTapAttackRequested);
            EventBus.Subscribe<DodgeRequested>(OnDodgeRequested);
            EventBus.Subscribe<HeroDied>(OnHeroDied);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<EnemySpawned>(OnEnemySpawned);
            EventBus.Unsubscribe<EnemyRemoved>(OnEnemyRemoved);
            EventBus.Unsubscribe<TapAttackRequested>(OnTapAttackRequested);
            EventBus.Unsubscribe<DodgeRequested>(OnDodgeRequested);
            EventBus.Unsubscribe<HeroDied>(OnHeroDied);
        }

        private void Update()
        {
            _state.Tick(Time.deltaTime);
            PublishCooldown();
            if (_disabled) return;

            var target = NearestTarget();
            if (_state.TryAutoAttack(target >= 0))
            {
                EventBus.Publish(new EnemyDamageRequested(target, TapDamage.Auto(_run), 0f));
            }
        }

        private void PublishCooldown()
        {
            var dodge = _state.DodgeCooldownRemaining;
            if (!Mathf.Approximately(dodge, _shownDodge))
            {
                _shownDodge = dodge;
                EventBus.Publish(new DodgeCooldownChanged(dodge, _run.dodgeCooldown));
            }

            var tap = _state.TapCooldownRemaining;
            if (Mathf.Approximately(tap, _shownTap)) return;
            _shownTap = tap;
            EventBus.Publish(new TapCooldownChanged(tap, _state.TapCooldown));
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

        private void OnTapAttackRequested(TapAttackRequested evt)
        {
            if (_disabled || !_targets.ContainsKey(evt.EnemyId)) return;
            if (!_state.TryTap())
            {
                // Bekleme sürüyor: hasar yok, kuyruk yok. Yalnızca boşa dokunuşun geri bildirimi.
                EventBus.Publish(new TapRejected());
                return;
            }
            var damage = TapDamage.Tap(_run, Random.value);
            EventBus.Publish(new EnemyDamageRequested(evt.EnemyId, damage, 0f));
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

        private void OnHeroDied(HeroDied evt)
        {
            _disabled = true;
        }
    }
}
