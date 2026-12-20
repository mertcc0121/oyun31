using LastLantern.Events;
using UnityEngine;

namespace LastLantern.Core.Oil
{
    /// <summary>
    /// Yağın saf mantığı. MonoBehaviour değildir; sahne olmadan test edilir.
    /// Her değişiklikte OilChanged, 0'a inince bir kez OilDepleted yayınlar.
    /// </summary>
    public sealed class OilModel
    {
        public float Max { get; }
        public float DrainPerSecond { get; }
        public float Current { get; private set; }
        public bool IsDepleted { get; private set; }

        public float Normalized => Max > 0f ? Current / Max : 0f;

        public OilModel(float max, float drainPerSecond)
        {
            Max = Mathf.Max(0f, max);
            DrainPerSecond = Mathf.Max(0f, drainPerSecond);
            Current = Max;
            IsDepleted = Max <= 0f;
        }

        public void Tick(float deltaTime)
        {
            if (deltaTime <= 0f) return;
            SetCurrent(Current - DrainPerSecond * deltaTime);
        }

        public void TakeDamage(float amount)
        {
            if (amount <= 0f) return;
            SetCurrent(Current - amount);
        }

        public void Add(float amount)
        {
            if (amount <= 0f) return;
            SetCurrent(Current + amount);
        }

        /// <summary>Dinleyicilerin başlangıç durumunu alması için mevcut değeri yayınlar.</summary>
        public void PublishState()
        {
            EventBus.Publish(new OilChanged(Current, Max, DrainPerSecond));
        }

        private void SetCurrent(float value)
        {
            if (IsDepleted) return;

            var clamped = Mathf.Clamp(value, 0f, Max);
            if (Mathf.Approximately(clamped, Current) && clamped > 0f) return;

            Current = clamped;
            PublishState();

            if (Current <= 0f)
            {
                IsDepleted = true;
                EventBus.Publish(new OilDepleted());
            }
        }
    }
}
