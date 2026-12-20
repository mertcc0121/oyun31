using LastLantern.Events;
using UnityEngine;

namespace LastLantern.Core.Run
{
    /// <summary>Kahraman odanın giriş çizgisini geçince RoomEntered yayınlar.</summary>
    [RequireComponent(typeof(Collider))]
    public sealed class RoomTrigger : MonoBehaviour
    {
        private const string HeroTag = "Player";

        private int _index;
        private bool _fired;

        public void Init(int index)
        {
            _index = index;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_fired || !other.CompareTag(HeroTag)) return;

            _fired = true;
            EventBus.Publish(new RoomEntered(_index, other.attachedRigidbody != null
                ? other.attachedRigidbody.position.z
                : other.transform.position.z));
        }
    }
}
