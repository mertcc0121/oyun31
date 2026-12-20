using LastLantern.Events;
using UnityEngine;

namespace LastLantern.Core.Movement
{
    /// <summary>
    /// Kahraman odanın ortasında (z=0) durur. Her oda seçiminde biraz geriden başlayıp
    /// içeri yürür ve varınca WalkFinished yayınlar.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class HeroMover : MonoBehaviour
    {
        [SerializeField] private MovementConfig movementConfig;
        [SerializeField] private Camera eyeCamera;

        private Rigidbody _body;
        private bool _walking;
        private bool _stopped;

        private void Awake()
        {
            _body = GetComponent<Rigidbody>();
            _body.isKinematic = true;
            transform.position = Vector3.zero;

            if (eyeCamera != null)
            {
                eyeCamera.transform.localPosition = new Vector3(0f, movementConfig.eyeHeight, 0f);
                eyeCamera.transform.localRotation = Quaternion.Euler(movementConfig.cameraPitch, 0f, 0f);
                eyeCamera.fieldOfView = movementConfig.verticalFieldOfView;
            }
        }

        private void OnEnable()
        {
            EventBus.Subscribe<WalkRequested>(OnWalkRequested);
            EventBus.Subscribe<HeroDied>(OnHeroDied);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<WalkRequested>(OnWalkRequested);
            EventBus.Unsubscribe<HeroDied>(OnHeroDied);
        }

        private void FixedUpdate()
        {
            if (!_walking || _stopped) return;

            var position = _body.position;
            position.z = Mathf.Min(position.z + movementConfig.walkSpeed * Time.fixedDeltaTime, 0f);
            _body.MovePosition(position);

            if (position.z < 0f) return;
            _walking = false;
            EventBus.Publish(new WalkFinished());
        }

        private void OnWalkRequested(WalkRequested evt)
        {
            if (_stopped) return;

            var start = new Vector3(0f, 0f, -movementConfig.walkInDistance);
            _body.position = start;
            transform.position = start;
            _walking = true;
        }

        private void OnHeroDied(HeroDied evt)
        {
            _stopped = true;
            _walking = false;
        }
    }
}
