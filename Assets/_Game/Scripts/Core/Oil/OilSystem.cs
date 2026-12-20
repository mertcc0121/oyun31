using LastLantern.Events;
using UnityEngine;

namespace LastLantern.Core.Oil
{
    /// <summary>OilModel'i sahnede çalıştırır: zamanla akıtır, hasar, şişe ve geri verme olaylarını uygular.</summary>
    public sealed class OilSystem : MonoBehaviour
    {
        [SerializeField] private OilConfig config;

        private OilModel _model;

        private void Awake()
        {
            _model = new OilModel(config.maxOil, config.drainPerSecond);
        }

        private void OnEnable()
        {
            EventBus.Subscribe<DamageRequested>(OnDamageRequested);
            EventBus.Subscribe<OilBottleCollected>(OnBottleCollected);
            EventBus.Subscribe<OilRestoreRequested>(OnRestoreRequested);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<DamageRequested>(OnDamageRequested);
            EventBus.Unsubscribe<OilBottleCollected>(OnBottleCollected);
            EventBus.Unsubscribe<OilRestoreRequested>(OnRestoreRequested);
        }

        private void Start()
        {
            _model.PublishState();
        }

        private void Update()
        {
            _model.Tick(Time.deltaTime);
        }

        private void OnDamageRequested(DamageRequested evt)
        {
            _model.TakeDamage(evt.Amount);
        }

        private void OnBottleCollected(OilBottleCollected evt)
        {
            _model.Add(config.bottleAmount);
        }

        private void OnRestoreRequested(OilRestoreRequested evt)
        {
            _model.Add(evt.Amount);
        }
    }
}
