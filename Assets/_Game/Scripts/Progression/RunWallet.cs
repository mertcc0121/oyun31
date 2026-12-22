using LastLantern.Core.Run;
using LastLantern.Events;
using LastLantern.Progression.Meta;
using UnityEngine;

namespace LastLantern.Progression
{
    /// <summary>
    /// RunWalletModel'i sahnede çalıştırır: düşman gold'u (çarpanı doğarken almış), sandık ve
    /// boss gold'u (Altın Avcısı burada), ore, Hırsız'ın çalması ve geri vermesi.
    /// Sefer bitince tur ödülünü ekler, sonucu bankaya işler (yükseltme garantisi dahil), kaydeder
    /// ve RunSummary yayınlar. Ölünce de gold ve ore bankaya geçer.
    /// Uygulama arka plana alınınca ya da kapanınca o anki kazancı, sefer o an bırakılmış gibi kaydeder.
    /// </summary>
    public sealed class RunWallet : MonoBehaviour
    {
        [SerializeField] private RunConfig config;

        private readonly RunWalletModel _model = new RunWalletModel();
        private RunLoadout _loadout;
        private string _savePath;
        private int _turn;
        private int _bossGold;
        private int _bossOre;
        private bool _ended;

        public int Gold => _model.Gold;
        public int Ore => _model.Ore;

        /// <summary>
        /// Seferin hazırlığı (kayıt, kahraman değerleri). RunPreparation'dan sonra ilk kullanımda alınır;
        /// EditMode testlerinde bileşen ekleme sırasında hazır olabilir.
        /// </summary>
        private RunLoadout Loadout
        {
            get
            {
                if (_loadout == null && RunLoadout.Current != null)
                {
                    _loadout = RunLoadout.Current;
                    // Yol sefer başında alınır: sonradan değişse de sefer okunduğu kayda yazılır.
                    _savePath = SaveService.ActivePath;
                }
                return _loadout;
            }
        }

        private void OnEnable()
        {
            EventBus.Subscribe<EnemyKilled>(OnEnemyKilled);
            EventBus.Subscribe<GoldGained>(OnGoldGained);
            EventBus.Subscribe<BossDefeated>(OnBossDefeated);
            EventBus.Subscribe<OreGained>(OnOreGained);
            EventBus.Subscribe<GoldTheftRequested>(OnTheftRequested);
            EventBus.Subscribe<GoldReturnRequested>(OnReturnRequested);
            EventBus.Subscribe<RunEnded>(OnRunEnded);
            EventBus.Subscribe<TurnStarted>(OnTurnStarted);
            EventBus.Subscribe<RunCheckpointRequested>(OnCheckpointRequested);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<EnemyKilled>(OnEnemyKilled);
            EventBus.Unsubscribe<GoldGained>(OnGoldGained);
            EventBus.Unsubscribe<BossDefeated>(OnBossDefeated);
            EventBus.Unsubscribe<OreGained>(OnOreGained);
            EventBus.Unsubscribe<GoldTheftRequested>(OnTheftRequested);
            EventBus.Unsubscribe<GoldReturnRequested>(OnReturnRequested);
            EventBus.Unsubscribe<RunEnded>(OnRunEnded);
            EventBus.Unsubscribe<TurnStarted>(OnTurnStarted);
            EventBus.Unsubscribe<RunCheckpointRequested>(OnCheckpointRequested);
        }

        private void Start()
        {
            _ = Loadout;   // Kayıt yolu sefer başında belirlensin.
            PublishGold();
            PublishOre();
        }

        internal void OnEnemyKilled(EnemyKilled evt)
        {
            // Altın Avcısı düşman doğarken uygulandı (RoomDirector); burada yeniden çarpılmaz ve yuvarlanmaz.
            AddGold(evt.Gold, false);
        }

        private void OnGoldGained(GoldGained evt)
        {
            AddGold(evt.Amount, true);
        }

        /// <summary>Boss ödülü: gold (Altın Avcısı ile) sefer gold'una, ore sefer ore'una eklenir.</summary>
        internal void OnBossDefeated(BossDefeated evt)
        {
            if (_ended) return;

            var gold = Multiplied(evt.Gold);
            _bossGold += gold;
            _bossOre += evt.Ore;
            _model.Add(gold);
            _model.AddOre(evt.Ore);
            PublishGold();
            PublishOre();
        }

        internal void OnOreGained(OreGained evt)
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

        internal void OnTurnStarted(TurnStarted evt)
        {
            _turn = evt.Turn;
        }

        /// <summary>
        /// Sefer ortası kaydı: "Seferi bitir" ile aynı hesap (tur ödülü var, garanti yok), ama bankanın kopyası üzerinde.
        /// Oyuncu geri dönüp devam ederse sefer sonu hesabı asıl bankayla yapılır; kazanç iki kez sayılmaz.
        /// </summary>
        internal void OnCheckpointRequested(RunCheckpointRequested evt)
        {
            if (_ended || _turn <= 0 || Loadout == null) return;

            var meta = Loadout.Meta.Copy();
            RunReward.SettleRun(meta, config, _model.Gold, _model.Ore, _turn, true);
            SaveService.Save(_savePath, meta.Data);
        }

        /// <summary>Sefer sonu: tur ödülü, bankaya işleme (garanti dahil), kaydetme ve özet.</summary>
        internal void OnRunEnded(RunEnded evt)
        {
            if (_ended) return;
            _ended = true;

            var runGold = _model.Gold;
            var bonus = RunWalletModel.TurnBonus(config.runBonusPerTurn, evt.Turn);
            var kandil = 0;
            if (Loadout != null)
            {
                // Banka: seferde toplanan + tur ödülü, sonra yükseltme garantisi. Kayıt hemen yazılır.
                var settlement = RunReward.SettleRun(Loadout.Meta, config, runGold, _model.Ore, evt.Turn, evt.Abandoned);
                kandil = settlement.KandilBonus;
                SaveService.Save(_savePath, Loadout.Save);
            }

            _model.Add(bonus + kandil);
            PublishGold();
            EventBus.Publish(new RunSummary(evt.Victory, evt.Turn, runGold, bonus, kandil, _model.Ore, _bossGold, _bossOre));
        }

        private void AddGold(int amount, bool multiplied)
        {
            if (_ended || amount <= 0) return;
            _model.Add(multiplied ? Multiplied(amount) : amount);
            PublishGold();
        }

        /// <summary>Sandık ve boss gold'una Altın Avcısı çarpanı.</summary>
        private int Multiplied(int amount)
        {
            var multiplier = Loadout != null ? Loadout.Stats.GoldMultiplier : 1f;
            return Mathf.RoundToInt(amount * multiplier);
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
