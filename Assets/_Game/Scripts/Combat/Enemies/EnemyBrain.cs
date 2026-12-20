using UnityEngine;

namespace LastLantern.Combat.Enemies
{
    /// <summary>Düşmanın bu karedeki kararı.</summary>
    public struct EnemyIntent
    {
        /// <summary>+1 kahramana doğru, -1 kahramandan uzağa, 0 dur.</summary>
        public int Move;

        /// <summary>Bu karede atılan vuruş sayısı.</summary>
        public int Hits;

        /// <summary>Kaçış süresi doldu; düşman sahneden çıkar.</summary>
        public bool Escaped;
    }

    /// <summary>
    /// Düşmanın davranışı: yaklaş, (telegraph'la) vur, Fener Hırsızı ise gold çalıp kaç. Saf C#.
    /// </summary>
    public sealed class EnemyBrain
    {
        private readonly EnemyConfig _config;
        private readonly EnemyState _state;

        private float _attackTimer;
        private bool _inRange;
        private float _telegraphRemaining;
        private int _pendingHits;
        private float _hitTimer;
        private bool _fleeing;
        private float _fleeElapsed;

        public bool IsTelegraphing => _telegraphRemaining > 0f;
        public bool IsFleeing => _fleeing;
        public float TelegraphRemaining => _telegraphRemaining;
        public int StolenGold { get; private set; }

        public EnemyBrain(EnemyConfig config, EnemyState state)
        {
            _config = config;
            _state = state;
        }

        /// <param name="distanceToHero">Kahramanla aradaki ileri mesafe (metre).</param>
        public EnemyIntent Tick(float deltaTime, float distanceToHero)
        {
            var intent = new EnemyIntent();
            if (_state.IsDead || deltaTime <= 0f) return intent;

            if (_fleeing)
            {
                _fleeElapsed += deltaTime;
                intent.Move = -1;
                intent.Escaped = _fleeElapsed >= _config.fleeSeconds;
                return intent;
            }

            if (_state.IsStunned)
            {
                _state.TickStun(deltaTime);
                CancelAttack();
                return intent;
            }

            // Saldırı aralığı telegraph ve vuruşları da kapsar: Golem 0,5/sn = 2 sn'de bir vuruş.
            if (_inRange) _attackTimer -= deltaTime;

            if (_pendingHits > 0)
            {
                _hitTimer -= deltaTime;
                while (_pendingHits > 0 && _hitTimer <= 0f)
                {
                    intent.Hits++;
                    _pendingHits--;
                    _hitTimer += _config.secondsBetweenHits;
                }
                return intent;
            }

            if (_telegraphRemaining > 0f)
            {
                _telegraphRemaining = CombatTime.CountDown(_telegraphRemaining, deltaTime);
                if (_telegraphRemaining <= 0f)
                {
                    _telegraphRemaining = 0f;
                    StartHits(ref intent);
                }
                return intent;
            }

            if (distanceToHero > _config.attackRange + CombatTime.RangeTolerance)
            {
                _inRange = false;
                intent.Move = 1;
                return intent;
            }

            if (!_inRange)
            {
                _inRange = true;
                _attackTimer = _config.firstAttackDelay;
            }

            if (_attackTimer > CombatTime.Epsilon) return intent;

            _attackTimer += _config.AttackInterval;
            if (_config.telegraphSeconds > 0f) _telegraphRemaining = _config.telegraphSeconds;
            else StartHits(ref intent);

            return intent;
        }

        /// <summary>Bu düşmanın vuruşu isabet etti.</summary>
        /// <returns>Fener Hırsızı'nın ilk isabetiyse true: gold çalınmalı ve kaçış başlar.</returns>
        public bool NotifyHitLanded()
        {
            if (!_config.stealsGold || _fleeing || _state.IsDead) return false;

            _fleeing = true;
            _fleeElapsed = 0f;
            CancelAttack();
            return true;
        }

        /// <summary>Cüzdan çalınan gerçek miktarı bildirdi (sefer gold'u azsa 0 olabilir).</summary>
        public void SetStolenGold(int amount)
        {
            if (_fleeing && amount > 0) StolenGold = amount;
        }

        /// <summary>Düşman öldüğünde geri verilecek gold (kaçış süresi dolmadan öldüyse).</summary>
        public int GoldToReturnOnDeath()
        {
            return _fleeing && _fleeElapsed < _config.fleeSeconds ? StolenGold : 0;
        }

        private void StartHits(ref EnemyIntent intent)
        {
            intent.Hits++;
            _pendingHits = _config.hitsPerAttack - 1;
            _hitTimer = _config.secondsBetweenHits;
        }

        private void CancelAttack()
        {
            _telegraphRemaining = 0f;
            _pendingHits = 0;
            _inRange = false;
        }
    }
}
