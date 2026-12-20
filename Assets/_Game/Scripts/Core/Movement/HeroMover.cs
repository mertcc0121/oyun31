using LastLantern.Core.Run;
using LastLantern.Events;
using UnityEngine;

namespace LastLantern.Core.Movement
{
    /// <summary>
    /// Kahramanı koridorda sabit hızla ileri (+Z) yürütür.
    /// Savaş odasında durur, oda temizlenince devam eder.
    /// Koridorun sonunda ya da yağ bitince tamamen durur.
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
        private bool _inCombat;

        private void Awake()
        {
            _body = GetComponent<Rigidbody>();
            _body.isKinematic = true;

            transform.position = new Vector3(0f, 0f, movementConfig.startOffset);
            _stopZ = corridorConfig.TotalLength - movementConfig.endStopMargin;

            if (eyeCamera != null)
            {
                eyeCamera.transform.localPosition = new Vector3(0f, movementConfig.eyeHeight, 0f);
                eyeCamera.transform.localRotation = Quaternion.Euler(movementConfig.cameraPitch, 0f, 0f);
                eyeCamera.fieldOfView = movementConfig.verticalFieldOfView;
            }
        }

        private void OnEnable()
        {
            EventBus.Subscribe<OilDepleted>(OnOilDepleted);
            EventBus.Subscribe<CombatStarted>(OnCombatStarted);
            EventBus.Subscribe<RoomCleared>(OnRoomCleared);
            EventBus.Subscribe<SkipRoomRequested>(OnSkipRoom);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<OilDepleted>(OnOilDepleted);
            EventBus.Unsubscribe<CombatStarted>(OnCombatStarted);
            EventBus.Unsubscribe<RoomCleared>(OnRoomCleared);
            EventBus.Unsubscribe<SkipRoomRequested>(OnSkipRoom);
        }

        private void FixedUpdate()
        {
            if (_stopped || _inCombat) return;

            var position = _body.position;
            position.z = Mathf.Min(position.z + movementConfig.walkSpeed * Time.fixedDeltaTime, _stopZ);
            _body.MovePosition(position);

            if (position.z >= _stopZ) _stopped = true;
        }

        private void OnOilDepleted(OilDepleted evt)
        {
            _stopped = true;
        }

        private void OnCombatStarted(CombatStarted evt)
        {
            _inCombat = true;
        }

        private void OnRoomCleared(RoomCleared evt)
        {
            _inCombat = false;
        }

        private void OnSkipRoom(SkipRoomRequested evt)
        {
            if (_stopped) return;

            // Sonraki odanın başına ışınlan; oradaki giriş trigger'ı normal şekilde çalışır.
            var roomLength = corridorConfig.roomLength;
            var position = _body.position;
            position.z = Mathf.Min((Mathf.Floor(position.z / roomLength) + 1f) * roomLength, _stopZ);
            _body.position = position;
            transform.position = position;
        }
    }
}
