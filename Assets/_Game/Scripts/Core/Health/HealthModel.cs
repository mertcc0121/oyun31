using LastLantern.Events;
using UnityEngine;

namespace LastLantern.Core.Health
{
    /// <summary>
    /// Kahramanın HP'si. Hasar zırh oranında azalır; akma zırhtan etkilenmez. Saf C#.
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
            return raw <= 0f ? 0f : Lose(raw * (1f - Armor));
        }

        /// <summary>Zamanla akma: saniye × hız kadar HP düşer, zırh etkilemez.</summary>
        /// <returns>Gerçekte düşülen HP.</returns>
        public float Drain(float seconds, float perSecond)
        {
            if (seconds <= 0f || perSecond <= 0f) return 0f;
            return Lose(seconds * perSecond);
        }

        /// <summary>HP'yi doğrudan 0'a indirir (oyuncu seferi bitirdi).</summary>
        public void Abandon()
        {
            Lose(Current, true);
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

        private float Lose(float amount, bool abandoned = false)
        {
            if (IsDead || amount <= 0f) return 0f;

            var dealt = Mathf.Min(amount, Current);
            Current -= dealt;
            if (Current <= 0f) Current = 0f;
            PublishState();

            if (Current <= 0f)
            {
                IsDead = true;
                EventBus.Publish(new HeroDied(abandoned));
            }
            return dealt;
        }
    }
}
