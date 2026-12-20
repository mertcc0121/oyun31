using LastLantern.Events;
using UnityEngine;

namespace LastLantern.Progression
{
    /// <summary>RunWalletModel'i sahnede çalıştırır: düşman gold'u, Hırsız'ın çalması ve geri vermesi.</summary>
    public sealed class RunWallet : MonoBehaviour
    {
        private readonly RunWalletModel _model = new RunWalletModel();

        public int Gold => _model.Gold;

        private void OnEnable()
        {
            EventBus.Subscribe<EnemyKilled>(OnEnemyKilled);
            EventBus.Subscribe<GoldTheftRequested>(OnTheftRequested);
            EventBus.Subscribe<GoldReturnRequested>(OnReturnRequested);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<EnemyKilled>(OnEnemyKilled);
            EventBus.Unsubscribe<GoldTheftRequested>(OnTheftRequested);
            EventBus.Unsubscribe<GoldReturnRequested>(OnReturnRequested);
        }

        private void Start()
        {
            Publish();
        }

        private void OnEnemyKilled(EnemyKilled evt)
        {
            if (evt.Gold <= 0) return;
            _model.Add(evt.Gold);
            Publish();
        }

        private void OnTheftRequested(GoldTheftRequested evt)
        {
            var amount = _model.Steal(evt.Fraction);
            EventBus.Publish(new GoldStolen(evt.EnemyId, amount));
            if (amount > 0) Publish();
        }

        private void OnReturnRequested(GoldReturnRequested evt)
        {
            _model.Add(evt.Amount);
            Publish();
        }

        private void Publish()
        {
            EventBus.Publish(new GoldChanged(_model.Gold));
        }
    }
}
