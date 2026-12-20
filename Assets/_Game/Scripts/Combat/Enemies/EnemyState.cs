using LastLantern.Events;
using UnityEngine;

namespace LastLantern.Combat.Enemies
{
    /// <summary>
    /// Bir düşmanın canı ve sersemleme durumu. Saf C#.
    /// Hasar alınca EnemyDamaged, ölünce bir kez EnemyKilled yayınlar.
    /// </summary>
    public sealed class EnemyState
    {
        public int Id { get; }
        public float MaxHealth { get; }
        public float Health { get; private set; }
        public float StunRemaining { get; private set; }
        public bool IsDead { get; private set; }
        public bool IsStunned => StunRemaining > 0f;

        private readonly int _sparks;

        public EnemyState(int id, float maxHealth, int sparks)
        {
            Id = id;
            MaxHealth = Mathf.Max(1f, maxHealth);
            Health = MaxHealth;
            _sparks = sparks;
        }

        /// <returns>Gerçekte düşülen hasar.</returns>
        public float TakeDamage(float amount)
        {
            if (IsDead || amount <= 0f) return 0f;

            var dealt = Mathf.Min(amount, Health);
            Health -= dealt;
            EventBus.Publish(new EnemyDamaged(Id, dealt));

            if (Health <= 0f) Die();
            return dealt;
        }

        /// <summary>Sersemletir. Var olan sersemlemeden uzunsa süreyi uzatır.</summary>
        public void Stun(float seconds)
        {
            if (IsDead || seconds <= 0f) return;
            StunRemaining = Mathf.Max(StunRemaining, seconds);
        }

        public void TickStun(float deltaTime)
        {
            if (StunRemaining > 0f) StunRemaining = CombatTime.CountDown(StunRemaining, deltaTime);
        }

        /// <summary>Kalan canı ne olursa olsun öldürür (debug: tüm düşmanları öldür).</summary>
        public void Kill()
        {
            if (IsDead) return;
            Health = 0f;
            Die();
        }

        private void Die()
        {
            IsDead = true;
            StunRemaining = 0f;
            EventBus.Publish(new EnemyKilled(Id, _sparks));
        }
    }
}
