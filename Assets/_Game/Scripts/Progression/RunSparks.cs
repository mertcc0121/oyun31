using LastLantern.Events;
using UnityEngine;

namespace LastLantern.Progression
{
    /// <summary>Sefer içinde toplanan Kıvılcım. Kalıcı kayıt sonraki görevlerde.</summary>
    public sealed class RunSparks : MonoBehaviour
    {
        public int Total { get; private set; }

        private void OnEnable()
        {
            EventBus.Subscribe<EnemyKilled>(OnEnemyKilled);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<EnemyKilled>(OnEnemyKilled);
        }

        private void Start()
        {
            EventBus.Publish(new SparksChanged(Total));
        }

        private void OnEnemyKilled(EnemyKilled evt)
        {
            if (evt.Sparks <= 0) return;
            Total += evt.Sparks;
            EventBus.Publish(new SparksChanged(Total));
        }
    }
}
