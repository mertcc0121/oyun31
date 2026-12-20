using LastLantern.Events;
using LastLantern.UI;
using UnityEngine;

namespace LastLantern.Combat.Enemies
{
    /// <summary>
    /// Sahnedeki düşman: EnemyState ve EnemyBrain'i çalıştırır, küpü taşır, olayları yayınlar.
    /// Kahramanın z konumuna doğru (−Z yönünde) ilerler.
    /// </summary>
    [RequireComponent(typeof(EnemyFlash))]
    public sealed class Enemy : MonoBehaviour
    {
        private EnemyConfig _config;
        private EnemyStats _stats;
        private EnemyState _state;
        private EnemyBrain _brain;
        private EnemyFlash _flash;
        private float _heroZ;
        private bool _frozen;
        private bool _removed;

        public int Id => _state.Id;

        public void Init(int id, EnemyConfig config, EnemyStats stats, float heroZ, FeedbackConfig feedback)
        {
            _config = config;
            _stats = stats;
            _heroZ = heroZ;
            _state = new EnemyState(id, stats.MaxHealth, stats.Gold);
            _brain = new EnemyBrain(config, _state);
            _flash = GetComponent<EnemyFlash>();
            _flash.Init(config.color, config.telegraphColor, feedback);

            EventBus.Subscribe<EnemyDamageRequested>(OnDamageRequested);
            EventBus.Subscribe<HeroHitLanded>(OnHitLanded);
            EventBus.Subscribe<GoldStolen>(OnGoldStolen);
            EventBus.Subscribe<KillAllEnemiesRequested>(OnKillAll);
            EventBus.Subscribe<SkipRoomRequested>(OnSkipRoom);
            EventBus.Subscribe<HeroDied>(OnHeroDied);
            EventBus.Publish(new EnemySpawned(id, transform));
        }

        private void OnDestroy()
        {
            EventBus.Unsubscribe<EnemyDamageRequested>(OnDamageRequested);
            EventBus.Unsubscribe<HeroHitLanded>(OnHitLanded);
            EventBus.Unsubscribe<GoldStolen>(OnGoldStolen);
            EventBus.Unsubscribe<KillAllEnemiesRequested>(OnKillAll);
            EventBus.Unsubscribe<SkipRoomRequested>(OnSkipRoom);
            EventBus.Unsubscribe<HeroDied>(OnHeroDied);
        }

        private void Update()
        {
            if (_state == null || _removed || _frozen) return;

            var distance = transform.position.z - _heroZ;
            var intent = _brain.Tick(Time.deltaTime, distance);
            _flash.Telegraphing = _brain.IsTelegraphing;

            if (intent.Move != 0)
            {
                var speed = intent.Move > 0 ? _config.moveSpeed : _config.fleeSpeed;
                var position = transform.position;
                position.z -= intent.Move * speed * Time.deltaTime;
                if (intent.Move > 0) position.z = Mathf.Max(position.z, _heroZ + _config.attackRange);
                transform.position = position;
            }

            for (var i = 0; i < intent.Hits; i++)
            {
                EventBus.Publish(new HeroAttacked(_state.Id, _stats.DamagePerHit));
            }

            if (intent.Escaped) Remove();
        }

        private void OnDamageRequested(EnemyDamageRequested evt)
        {
            if (evt.Id != _state.Id || _removed) return;

            _state.Stun(evt.StunSeconds);
            if (_state.TakeDamage(evt.Amount) > 0f) _flash.FlashHit();
            if (_state.IsDead) OnDeath();
        }

        private void OnHitLanded(HeroHitLanded evt)
        {
            if (evt.SourceId != _state.Id || _removed) return;
            if (_brain.NotifyHitLanded()) EventBus.Publish(new GoldTheftRequested(_state.Id, _config.stealFraction));
        }

        private void OnGoldStolen(GoldStolen evt)
        {
            if (evt.EnemyId == _state.Id) _brain.SetStolenGold(evt.Amount);
        }

        private void OnKillAll(KillAllEnemiesRequested evt)
        {
            if (_removed) return;
            _state.Kill();
            OnDeath();
        }

        private void OnSkipRoom(SkipRoomRequested evt)
        {
            Remove();
        }

        private void OnHeroDied(HeroDied evt)
        {
            _frozen = true;
            _flash.Telegraphing = false;
        }

        private void OnDeath()
        {
            var back = _brain.GoldToReturnOnDeath();
            if (back > 0) EventBus.Publish(new GoldReturnRequested(back));
            Remove();
        }

        private void Remove()
        {
            if (_removed) return;
            _removed = true;
            EventBus.Publish(new EnemyRemoved(_state.Id));
            Destroy(gameObject);
        }
    }
}
