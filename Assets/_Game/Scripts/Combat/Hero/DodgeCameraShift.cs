using LastLantern.Events;
using UnityEngine;

namespace LastLantern.Combat.Hero
{
    /// <summary>Kaçınma sırasında kamerayı yana kaydırıp geri getirir (yarım sinüs).</summary>
    public sealed class DodgeCameraShift : MonoBehaviour
    {
        [SerializeField] private HeroCombatConfig config;

        private float _elapsed;
        private float _duration;
        private int _direction;

        private void OnEnable()
        {
            EventBus.Subscribe<DodgeStarted>(OnDodgeStarted);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<DodgeStarted>(OnDodgeStarted);
        }

        private void LateUpdate()
        {
            if (_direction == 0) return;

            _elapsed += Time.deltaTime;
            var t = _duration > 0f ? Mathf.Clamp01(_elapsed / _duration) : 1f;
            var position = transform.localPosition;
            position.x = _direction * config.dodgeCameraShift * Mathf.Sin(t * Mathf.PI);
            transform.localPosition = position;

            if (t >= 1f) _direction = 0;
        }

        private void OnDodgeStarted(DodgeStarted evt)
        {
            _direction = evt.Direction;
            _duration = evt.Duration;
            _elapsed = 0f;
        }
    }
}
