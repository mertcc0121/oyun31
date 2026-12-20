using LastLantern.Events;
using UnityEngine;

namespace LastLantern.Core.Run
{
    /// <summary>Kahraman üstünden geçince OilBottleCollected yayınlar ve kaybolur.</summary>
    [RequireComponent(typeof(Collider))]
    public sealed class OilBottle : MonoBehaviour
    {
        private const string HeroTag = "Player";

        private bool _collected;

        private void OnTriggerEnter(Collider other)
        {
            if (_collected || !other.CompareTag(HeroTag)) return;

            _collected = true;
            EventBus.Publish(new OilBottleCollected());
            Destroy(gameObject);
        }
    }
}
