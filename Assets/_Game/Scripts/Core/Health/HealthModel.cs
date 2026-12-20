using LastLantern.Events;
using UnityEngine;

namespace LastLantern.Core.Health
{
    /// <summary>
    /// Kahramanın HP'si. Zamanla azalmaz; hasar zırh oranında azalır. Saf C#.
    /// Her değişimde HeroHealthChanged, 0'a inince bir kez HeroDied yayınlar.
    /// </summary>
    public sealed class HealthModel
    {
        public float Max { get; }
        public float Current { get; private set; }
        public float Armor { get; }
        public bool IsDead { get; private set; }

        public HealthModel(float max, float armor)
        {
            Max = Mathf.Max(1f, max);
            Armor = Mathf.Clamp(armor, 0f, 0.95f);
            Current = Max;
        }

        /// <returns>Zırhtan sonra gerçekte düşülen HP.</returns>
        public float TakeDamage(float raw)
        {
            if (IsDead || raw <= 0f) return 0f;

            var dealt = Mathf.Min(raw * (1f - Armor), Current);
            Current -= dealt;
            if (Current <= 0f) Current = 0f;
            PublishState();

            if (Current <= 0f)
            {
                IsDead = true;
                EventBus.Publish(new HeroDied());
            }
            return dealt;
        }

        /// <returns>Gerçekte eklenen HP (maksimum aşılmaz, ölüyken 0).</returns>
        public float Heal(float amount)
        {
            if (IsDead || amount <= 0f) return 0f;
            var added = Mathf.Min(amount, Max - Current);
            if (added <= 0f) return 0f;
            Current += added;
            PublishState();
            return added;
        }

        public float HealFull()
        {
            return Heal(Max - Current);
        }

        public void PublishState()
        {
            EventBus.Publish(new HeroHealthChanged(Current, Max));
        }
    }
}
