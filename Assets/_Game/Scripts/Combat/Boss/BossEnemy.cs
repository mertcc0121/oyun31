using LastLantern.Combat.Enemies;
using LastLantern.Events;
using LastLantern.UI;
using LastLantern.Visual;
using UnityEngine;

namespace LastLantern.Combat.Boss
{
    /// <summary>
    /// Sahnedeki boss: BossBrain'i ve canını çalıştırır, küpü gösterir, saldırıları olay olarak yayınlar.
    /// Dokunma ışını bu bileşeni bulur; kahramanın hasarı EnemyDamageRequested ile gelir.
    /// Normal vuruş ve çamur dalgası HeroAttacked olarak gider; HeroDefense kaçınmaya karar verir.
    /// Faz 3'te, dalga telegraph'ı boyunca fener ışığını daraltır (yalnızca görsel).
    /// </summary>
    [RequireComponent(typeof(EnemyVisual))]
    public sealed class BossEnemy : MonoBehaviour
    {
        /// <summary>Oda düşmanlarının kimlikleri 0'dan yukarı sayılır; boss'unki onlarla çakışmaz.</summary>
        public const int Id = int.MaxValue;

        private BossConfig _config;
        private EnemyState _state;
        private BossBrain _brain;
        private EnemyVisual _visual;
        private int _turn;
        private bool _lightNarrowed;
        private bool _frozen;
        private bool _dead;

        public void Init(BossConfig config, int turn, SpriteMotionConfig motion, FeedbackConfig feedback)
        {
            _config = config;
            _turn = turn;
            // Gold burada 0: ödül BossDefeated ile gider (ore ile birlikte, Altın Avcısı RunWallet'te uygulanır).
            _state = new EnemyState(Id, config.maxHealth, 0);
            _brain = new BossBrain(config, _state);
            _visual = GetComponent<EnemyVisual>();
            _visual.Init(config.sprite, config.telegraphSprite, config.color, config.spriteHeight, config.size.y, motion, feedback);

            EventBus.Subscribe<EnemyDamageRequested>(OnDamageRequested);
            EventBus.Subscribe<KillAllEnemiesRequested>(OnKillAll);
            EventBus.Subscribe<SkipRoomRequested>(OnSkipRoom);
            EventBus.Subscribe<HeroDied>(OnHeroDied);
            EventBus.Publish(new EnemySpawned(Id, transform));
            EventBus.Publish(new BossStarted(config.displayName, _state.MaxHealth));
        }

        private void OnDestroy()
        {
            EventBus.Unsubscribe<EnemyDamageRequested>(OnDamageRequested);
            EventBus.Unsubscribe<KillAllEnemiesRequested>(OnKillAll);
            EventBus.Unsubscribe<SkipRoomRequested>(OnSkipRoom);
            EventBus.Unsubscribe<HeroDied>(OnHeroDied);
        }

        private void Update()
        {
            if (_state == null || _dead || _frozen) return;

            var intent = _brain.Tick(Time.deltaTime);
            _visual.Telegraphing = _brain.IsWaveTelegraphing;

            if (intent.Phase != 0) EventBus.Publish(new BossPhaseChanged(intent.Phase));
            if (intent.Summon)
            {
                EventBus.Publish(new BossSummonRequested(_config.summon, _config.summonCount, _config.summonSpacing, _turn));
            }

            for (var i = 0; i < intent.Hits; i++) EventBus.Publish(new HeroAttacked(Id, _config.hitDamage));
            if (intent.WaveStarted) EventBus.Publish(new BossWaveTelegraphStarted(_config.waveTelegraphSeconds));
            if (intent.WaveLanded)
            {
                EventBus.Publish(new BossWaveReleased());
                EventBus.Publish(new HeroAttacked(Id, _config.waveDamage));
            }

            SetLightNarrowed(_brain.Phase == 3 && _brain.IsWaveTelegraphing);
        }

        private void OnDamageRequested(EnemyDamageRequested evt)
        {
            if (evt.Id != Id || _dead || _frozen) return;

            if (_state.TakeDamage(evt.Amount) > 0f) _visual.FlashHit();
            if (_state.IsDead) OnDeath();
        }

        private void OnKillAll(KillAllEnemiesRequested evt)
        {
            if (_dead || _frozen) return;
            _state.Kill();
            OnDeath();
        }

        private void OnSkipRoom(SkipRoomRequested evt)
        {
            // Oda ödülsüz bitirildi: boss da sahneden çıkar.
            Remove();
        }

        private void OnHeroDied(HeroDied evt)
        {
            _frozen = true;
            _visual.Telegraphing = false;
            SetLightNarrowed(false);
        }

        private void OnDeath()
        {
            _dead = true;
            SetLightNarrowed(false);
            EventBus.Publish(new BossDefeated(_config.gold, _config.ore));
            EventBus.Publish(new EnemyRemoved(Id));
            _visual.Release(true);
            Destroy(gameObject);
        }

        private void Remove()
        {
            if (_dead) return;
            _dead = true;
            SetLightNarrowed(false);
            EventBus.Publish(new EnemyRemoved(Id));
            _visual.Release(false);
            Destroy(gameObject);
        }

        private void SetLightNarrowed(bool narrowed)
        {
            if (narrowed == _lightNarrowed) return;
            _lightNarrowed = narrowed;
            EventBus.Publish(new LanternScaleChanged(narrowed ? _config.enrageLightScale : 1f));
        }
    }
}
