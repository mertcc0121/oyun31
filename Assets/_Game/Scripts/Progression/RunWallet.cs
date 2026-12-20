using LastLantern.Core.Run;
using LastLantern.Events;
using UnityEngine;

namespace LastLantern.Progression
{
    /// <summary>
    /// RunWalletModel'i sahnede çalıştırır: düşman ve sandık gold'u, ore, Hırsız'ın çalması ve geri vermesi.
    /// Sefer bitince sefer sonu ödülünü ekler ve RunSummary yayınlar.
    /// </summary>
    public sealed class RunWallet : MonoBehaviour
    {
        [SerializeField] private RunConfig config;

        private readonly RunWalletModel _model = new RunWalletModel();
        private bool _ended;

        public int Gold => _model.Gold;
        public int Ore => _model.Ore;

        private void OnEnable()
        {
            EventBus.Subscribe<EnemyKilled>(OnEnemyKilled);
            EventBus.Subscribe<GoldGained>(OnGoldGained);
            EventBus.Subscribe<OreGained>(OnOreGained);
            EventBus.Subscribe<GoldTheftRequested>(OnTheftRequested);
            EventBus.Subscribe<GoldReturnRequested>(OnReturnRequested);
            EventBus.Subscribe<RunEnded>(OnRunEnded);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<EnemyKilled>(OnEnemyKilled);
            EventBus.Unsubscribe<GoldGained>(OnGoldGained);
            EventBus.Unsubscribe<OreGained>(OnOreGained);
            EventBus.Unsubscribe<GoldTheftRequested>(OnTheftRequested);
            EventBus.Unsubscribe<GoldReturnRequested>(OnReturnRequested);
            EventBus.Unsubscribe<RunEnded>(OnRunEnded);
        }

        private void Start()
        {
            PublishGold();
            PublishOre();
        }

        private void OnEnemyKilled(EnemyKilled evt)
        {
            AddGold(evt.Gold);
        }

        private void OnGoldGained(GoldGained evt)
        {
            AddGold(evt.Amount);
        }

        private void OnOreGained(OreGained evt)
        {
            if (_ended || evt.Amount <= 0) return;
            _model.AddOre(evt.Amount);
            PublishOre();
        }

        private void OnTheftRequested(GoldTheftRequested evt)
        {
            var amount = _model.Steal(evt.Fraction);
            EventBus.Publish(new GoldStolen(evt.EnemyId, amount));
            if (amount > 0) PublishGold();
        }

        private void OnReturnRequested(GoldReturnRequested evt)
        {
            AddGold(evt.Amount);
        }

        private void OnRunEnded(RunEnded evt)
        {
            if (_ended) return;
            _ended = true;

            var runGold = _model.Gold;
            var bonus = RunWalletModel.TurnBonus(config.runBonusPerTurn, evt.Turn);
            _model.Add(bonus);
            PublishGold();
            // Kandil bonusu (yükseltme garantisi) Kandil Ağacı fiyatlarına bağlı; 1.3c'de eklenecek.
            EventBus.Publish(new RunSummary(evt.Victory, evt.Turn, runGold, bonus, 0, _model.Ore));
        }

        private void AddGold(int amount)
        {
            if (_ended || amount <= 0) return;
            _model.Add(amount);
            PublishGold();
        }

        private void PublishGold()
        {
            EventBus.Publish(new GoldChanged(_model.Gold));
        }

        private void PublishOre()
        {
            EventBus.Publish(new OreChanged(_model.Ore));
        }
    }
}
