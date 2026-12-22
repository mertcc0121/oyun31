using System.Collections.Generic;
using LastLantern.Combat.Boss;
using LastLantern.Combat.Enemies;
using LastLantern.Core.Rooms;
using LastLantern.Events;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace LastLantern.Combat.Hero
{
    /// <summary>
    /// Her basış → ScreenTapped (sandık ibresi). Düşmana ya da boss'a dokunma → TapAttackRequested, maden
    /// damarına dokunma → VeinTapRequested (basıldığı an, gecikmesiz). Yatay kaydırma → DodgeRequested.
    /// Boş yere dokunmak saldırmaz. Input System'in Pointer'ını okur:
    /// dokunmatik ekran ve fare aynı yoldan gelir. Arayüzün üstündeki basışlar yok sayılır.
    /// </summary>
    public sealed class CombatInput : MonoBehaviour
    {
        [SerializeField] private InputConfig config;
        [SerializeField] private Camera eyeCamera;

        private readonly List<RaycastResult> _uiHits = new List<RaycastResult>();
        private PointerEventData _pointerData;
        private bool _tracking;
        private Vector2 _startPosition;
        private float _startTime;
        private bool _disabled;
        private bool _paused;

        private void OnEnable()
        {
            EventBus.Subscribe<HeroDied>(OnHeroDied);
            EventBus.Subscribe<RunPauseChanged>(OnPauseChanged);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<HeroDied>(OnHeroDied);
            EventBus.Unsubscribe<RunPauseChanged>(OnPauseChanged);
        }

        private void Update()
        {
            var pointer = Pointer.current;
            if (_disabled || _paused || pointer == null) return;

            var press = pointer.press;
            if (press.wasPressedThisFrame)
            {
                _startPosition = pointer.position.ReadValue();
                _tracking = !IsOverUi(_startPosition);
                _startTime = Time.unscaledTime;
                if (_tracking) TryTap(_startPosition);
            }

            if (!_tracking || !press.wasReleasedThisFrame) return;
            _tracking = false;

            var delta = pointer.position.ReadValue() - _startPosition;
            var duration = Time.unscaledTime - _startTime;
            var gesture = GestureClassifier.Classify(delta, duration, new Vector2(Screen.width, Screen.height), config);

            switch (gesture)
            {
                case Gesture.SwipeLeft:
                    EventBus.Publish(new DodgeRequested(-1));
                    break;
                case Gesture.SwipeRight:
                    EventBus.Publish(new DodgeRequested(1));
                    break;
            }
        }

        private void TryTap(Vector2 screenPosition)
        {
            EventBus.Publish(new ScreenTapped(screenPosition));
            if (eyeCamera == null) return;
            var ray = eyeCamera.ScreenPointToRay(screenPosition);
            if (!Physics.Raycast(ray, out var hit, config.tapRayDistance, ~0, QueryTriggerInteraction.Collide)) return;

            var enemy = hit.collider.GetComponentInParent<Enemy>();
            if (enemy != null)
            {
                EventBus.Publish(new TapAttackRequested(enemy.Id));
                return;
            }

            if (hit.collider.GetComponentInParent<BossEnemy>() != null)
            {
                EventBus.Publish(new TapAttackRequested(BossEnemy.Id));
                return;
            }

            var vein = hit.collider.GetComponent<MineVein>();
            if (vein != null) EventBus.Publish(new VeinTapRequested(vein.Index));
        }

        private bool IsOverUi(Vector2 screenPosition)
        {
            var eventSystem = EventSystem.current;
            if (eventSystem == null) return false;

            _pointerData ??= new PointerEventData(eventSystem);
            _pointerData.position = screenPosition;
            _uiHits.Clear();
            eventSystem.RaycastAll(_pointerData, _uiHits);
            return _uiHits.Count > 0;
        }

        private void OnPauseChanged(RunPauseChanged evt)
        {
            _paused = evt.Paused;
            _tracking = false;   // Duraklamadan önce başlayan kaydırma yarım kalır.
        }

        private void OnHeroDied(HeroDied evt)
        {
            _disabled = true;
            _tracking = false;
        }
    }
}
