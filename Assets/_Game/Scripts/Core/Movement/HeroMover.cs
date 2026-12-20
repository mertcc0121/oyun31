using LastLantern.Core.Run;
using LastLantern.Events;
using UnityEngine;

namespace LastLantern.Core.Movement
{
    /// <summary>
    /// Kahramanı koridorda sabit hızla ileri (+Z) yürütür.
    /// Koridorun sonunda ya da yağ bitince durur.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class HeroMover : MonoBehaviour
    {
        [SerializeField] private MovementConfig movementConfig;
        [SerializeField] private CorridorConfig corridorConfig;
        [SerializeField] private Camera eyeCamera;

        private Rigidbody _body;
        private float _stopZ;
        private bool _stopped;

        private void Awake()
        {
            _body = GetComponent<Rigidbody>();
            _body.isKinematic = true;

            transform.position = new Vector3(0f, 0f, movementConfig.startOffset);
            _stopZ = corridorConfig.TotalLength - movementConfig.endStopMargin;

            if (eyeCamera != null)
            {
                eyeCamera.transform.localPosition = new Vector3(0f, movementConfig.eyeHeight, 0f);
                eyeCamera.fieldOfView = movementConfig.verticalFieldOfView;
            }
        }

        private void OnEnable()
        {
            EventBus.Subscribe<OilDepleted>(OnOilDepleted);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<OilDepleted>(OnOilDepleted);
        }

        private void FixedUpdate()
        {
            if (_stopped) return;

            var position = _body.position;
            position.z = Mathf.Min(position.z + movementConfig.walkSpeed * Time.fixedDeltaTime, _stopZ);
            _body.MovePosition(position);

            if (position.z >= _stopZ) _stopped = true;
        }

        private void OnOilDepleted(OilDepleted evt)
        {
            _stopped = true;
        }
    }
}
