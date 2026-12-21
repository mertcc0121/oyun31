using LastLantern.Core.Run;
using LastLantern.Events;
using LastLantern.Progression.Meta;
using UnityEngine;

namespace LastLantern.Progression
{
    /// <summary>
    /// RunWalletModel'i sahnede çalıştırır: düşman ve sandık gold'u (Altın Avcısı çarpanıyla), ore,
    /// Hırsız'ın çalması ve geri vermesi.
    /// Sefer bitince tur ödülünü ekler, sonucu bankaya işler (yükseltme garantisi dahil), kaydeder
    /// ve RunSummary yayınlar. Ölünce de gold ve ore bankaya geçer.
    /// </summary>
    public sealed class RunWallet : MonoBehaviour
    {
        [SerializeField] private RunConfig config;

        private readonly RunWalletModel _model = new RunWalletModel();
        private RunLoadout _loadout;
        private bool _ended;

        public int Gold => _model.Gold;
        public int Ore => _model.Ore;

        private void Awake()
        {
            _loadout = RunLoadout.Current;
        }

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
            AddGold(evt.Gold, true);
        }

        private void OnGoldGained(GoldGained evt)
        {
            AddGold(evt.Amount, true);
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
            // Geri verilen gold zaten çarpan uygulanmıştı; ikinci kez çarpılmaz.
            AddGold(evt.Amount, false);
        }

        private void OnRunEnded(RunEnded evt)
        {
            if (_ended) return;
            _ended = true;

            var runGold = _model.Gold;
            var bonus = RunWalletModel.TurnBonus(config.runBonusPerTurn, evt.Turn);
            var kandil = 0;
            if (_loadout != null)
            {
                // Banka: seferde toplanan + tur ödülü, sonra yükseltme garantisi. Kayıt hemen yazılır.
                var settlement = RunReward.Settle(_loadout.Meta, runGold, bonus, _model.Ore);
                kandil = settlement.KandilBonus;
                SaveService.Save(SaveService.ActivePath, _loadout.Save);
            }

            _model.Add(bonus + kandil);
            PublishGold();
            EventBus.Publish(new RunSummary(evt.Victory, evt.Turn, runGold, bonus, kandil, _model.Ore));
        }

        /// <param name="multiplied">Altın Avcısı çarpanı uygulansın mı (düşman ve sandık gold'u için).</param>
        private void AddGold(int amount, bool multiplied)
        {
            if (_ended || amount <= 0) return;
            var value = multiplied && _loadout != null
                ? Mathf.RoundToInt(amount * _loadout.Stats.GoldMultiplier)
                : amount;
            _model.Add(value);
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
