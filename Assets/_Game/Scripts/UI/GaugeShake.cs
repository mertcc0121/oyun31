using UnityEngine;

namespace LastLantern.UI
{
    /// <summary>
    /// Kısa yatay titreme: boşa giden dokunuş gibi anlık bildirimler için. Saf C#: süre ve genlik
    /// verilir, o andaki yatay konum üretilir. Süre dolunca konum tam olarak 0'a döner.
    /// </summary>
    public sealed class GaugeShake
    {
        private const float Cycles = 2f;

        private readonly float _seconds;
        private readonly float _amplitude;
        private float _remaining;

        public bool Shaking => _remaining > 0f;

        public GaugeShake(float seconds, float amplitude)
        {
            _seconds = Mathf.Max(0f, seconds);
            _amplitude = Mathf.Max(0f, amplitude);
        }

        public void Trigger()
        {
            _remaining = _seconds;
        }

        public void Tick(float deltaTime)
        {
            if (deltaTime <= 0f || _remaining <= 0f) return;
            // Savaş sayaçlarıyla aynı kural: sıfıra çok yakınsa tam sıfır, kayan nokta artığı sürümsün değil.
            _remaining = Combat.CombatTime.CountDown(_remaining, deltaTime);
        }

        /// <summary>
        /// O andaki yatay konum (piksel). Sağa sola gider ve sona doğru sönümlenir;
        /// başladığı karede en dıştadır ki dokunuş hemen fark edilsin.
        /// </summary>
        public float Offset
        {
            get
            {
                if (_remaining <= 0f || _seconds <= 0f) return 0f;
                var t = 1f - _remaining / _seconds;
                return Mathf.Cos(t * Cycles * Mathf.PI * 2f) * _amplitude * (1f - t);
            }
        }
    }
}
