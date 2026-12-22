using System.Collections;
using System.Collections.Generic;
using LastLantern.Core.Rooms;
using LastLantern.Core.Run;
using LastLantern.Events;
using UnityEngine;
using Object = UnityEngine.Object;

namespace LastLantern.Tests.PlayMode
{
    public enum BotPhase
    {
        Idle,
        Offering,
        Combat,
        Mining,
        Chest,

        /// <summary>Kamp: "Boss'a hazırım" düğmesi bekleniyor.</summary>
        Camp
    }

    /// <summary>
    /// Yeni oyuncu gibi oynayan bot: kart seçer, düşmanlara dokunur, telegraph'ta kaçınır, iksir içer,
    /// madende damar kırar, sandıkta ibreyi durdurur. Tek bir sefer oynar; test her karede Tick çağırır.
    /// Durumu olaylardan okur, oyuna yalnızca BotInput ile (gerçek dokunmalar) karışır.
    /// Oda türlerine göre parçalara ayrılmıştır: Cards (kart seçimi), Combat (savaş), Rooms (maden, sandık),
    /// Boss (kamp düğmesi; boss, Golem ve Hırsız için rapor sayaçları).
    /// </summary>
    public sealed partial class CareerBot
    {
        /// <summary>Iskalanan dokunuşun hedefden ne kadar uzağa düşeceği (piksel).</summary>
        private const float MissOffsetPixels = 160f;

        private readonly CareerBotProfile _profile;
        private readonly System.Random _rng;

        public BotPhase Phase { get; private set; } = BotPhase.Idle;
        public bool RunEnded { get; private set; }
        public RunSummary Summary { get; private set; }

        /// <summary>
        /// İstatistik: dokunuş denemeleri, düşmana isabet edenler, bekleme yüzünden boşa gidenler,
        /// öldürülen düşmanlar ve kaçınmalar.
        /// </summary>
        public int Taps { get; private set; }
        public int Hits { get; private set; }
        public int Rejected { get; private set; }
        public int Kills { get; private set; }
        public int Dodges { get; private set; }
        public int CardsChosen { get; private set; }

        /// <summary>Ore ekonomisi için: madenin teklif edildiği tur, girilen maden ve madenden kazanılan ore.</summary>
        public int MineOffers { get; private set; }
        public int MinesEntered { get; private set; }
        public int OreMined { get; private set; }

        private float _health;
        private float _maxHealth;
        private int _potions;
        private float _tapCooldown = 1.5f;
        private Camera _camera;

        public CareerBot(CareerBotProfile profile, System.Random rng)
        {
            _profile = profile;
            _rng = rng;
        }

        public void Subscribe()
        {
            EventBus.Subscribe<OfferShown>(OnOfferShown);
            EventBus.Subscribe<RoomChosen>(OnRoomChosen);
            EventBus.Subscribe<RoomEntered>(OnRoomEntered);
            EventBus.Subscribe<RoomCompleted>(OnRoomCompleted);
            EventBus.Subscribe<HeroHealthChanged>(OnHealthChanged);
            EventBus.Subscribe<PotionsChanged>(OnPotionsChanged);
            EventBus.Subscribe<TapCooldownChanged>(OnTapCooldownChanged);
            EventBus.Subscribe<DodgeCooldownChanged>(OnDodgeCooldownChanged);
            EventBus.Subscribe<GoldStolen>(OnGoldStolen);
            EventBus.Subscribe<ChestStarted>(OnChestStarted);
            EventBus.Subscribe<ChestNeedleMoved>(OnChestNeedleMoved);
            EventBus.Subscribe<RunSummary>(OnRunSummary);
            EventBus.Subscribe<EnemyDamaged>(OnEnemyDamaged);
            EventBus.Subscribe<EnemyKilled>(OnEnemyKilled);
            EventBus.Subscribe<TapRejected>(OnTapRejected);
            EventBus.Subscribe<OreGained>(OnOreGained);
            SubscribeBoss();
        }

        public void Unsubscribe()
        {
            EventBus.Unsubscribe<OfferShown>(OnOfferShown);
            EventBus.Unsubscribe<RoomChosen>(OnRoomChosen);
            EventBus.Unsubscribe<RoomEntered>(OnRoomEntered);
            EventBus.Unsubscribe<RoomCompleted>(OnRoomCompleted);
            EventBus.Unsubscribe<HeroHealthChanged>(OnHealthChanged);
            EventBus.Unsubscribe<PotionsChanged>(OnPotionsChanged);
            EventBus.Unsubscribe<TapCooldownChanged>(OnTapCooldownChanged);
            EventBus.Unsubscribe<DodgeCooldownChanged>(OnDodgeCooldownChanged);
            EventBus.Unsubscribe<GoldStolen>(OnGoldStolen);
            EventBus.Unsubscribe<ChestStarted>(OnChestStarted);
            EventBus.Unsubscribe<ChestNeedleMoved>(OnChestNeedleMoved);
            EventBus.Unsubscribe<RunSummary>(OnRunSummary);
            EventBus.Unsubscribe<EnemyDamaged>(OnEnemyDamaged);
            EventBus.Unsubscribe<EnemyKilled>(OnEnemyKilled);
            EventBus.Unsubscribe<TapRejected>(OnTapRejected);
            EventBus.Unsubscribe<OreGained>(OnOreGained);
            UnsubscribeBoss();
        }

        /// <summary>Bu karede yapılacak eylem; dokunma gerekiyorsa birkaç kare sürebilir.</summary>
        public IEnumerator Tick()
        {
            if (RunEnded) yield break;
            switch (Phase)
            {
                case BotPhase.Offering: yield return ChooseCard(); break;
                case BotPhase.Combat: yield return Fight(); break;
                case BotPhase.Mining: yield return Mine(); break;
                case BotPhase.Chest: yield return StopNeedle(); break;
                case BotPhase.Camp: yield return ReadyForBoss(); break;
            }
        }

        /// <summary>Seferin kamerası (birinci şahıs göz). Odaya girilince bulunur.</summary>
        private Camera Eye
        {
            get
            {
                if (_camera == null) _camera = Camera.main != null ? Camera.main : Object.FindAnyObjectByType<Camera>();
                return _camera;
            }
        }

        private bool LowHealth(float fraction)
        {
            return _maxHealth > 0f && _health < _maxHealth * fraction;
        }

        // ---- olaylar ----

        private void OnOfferShown(OfferShown evt)
        {
            _offers = evt.Offers;
            if (IndexOf(evt.Offers, RoomKind.Mine) >= 0) MineOffers++;
            _chooseAt = Time.time + _profile.ChooseSeconds;
            Phase = BotPhase.Offering;
        }

        private void OnRoomChosen(RoomChosen evt)
        {
            _offers = null;
            Phase = BotPhase.Idle;
            CardsChosen++;
        }

        private void OnRoomEntered(RoomEntered evt)
        {
            _ = Eye;
            if (evt.Kind == RoomKind.Mine) MinesEntered++;
            _chestTarget = -1f;
            _chestPrevious = -1f;
            switch (evt.Kind)
            {
                case RoomKind.Combat: Phase = BotPhase.Combat; break;
                case RoomKind.Mine: Phase = BotPhase.Mining; break;
                case RoomKind.Chest: Phase = BotPhase.Chest; break;
                case RoomKind.Camp: Phase = BotPhase.Camp; EnterCamp(); break;
                case RoomKind.Boss: Phase = BotPhase.Combat; break;   // boss da savaştır
                default: Phase = BotPhase.Idle; break;
            }
        }

        private void OnRoomCompleted(RoomCompleted evt)
        {
            Phase = BotPhase.Idle;
            _telegraphStart.Clear();
            _dodgeDecided.Clear();
        }

        private void OnHealthChanged(HeroHealthChanged evt)
        {
            _health = evt.Current;
            _maxHealth = evt.Max;
        }

        private void OnPotionsChanged(PotionsChanged evt)
        {
            _potions = evt.Count;
        }

        private void OnTapCooldownChanged(TapCooldownChanged evt)
        {
            _tapCooldown = evt.Total;
        }

        private void OnEnemyDamaged(EnemyDamaged evt)
        {
            Hits++;
        }

        private void OnEnemyKilled(EnemyKilled evt)
        {
            Kills++;
        }

        private void OnTapRejected(TapRejected evt)
        {
            Rejected++;
        }

        private void OnOreGained(OreGained evt)
        {
            if (Phase == BotPhase.Mining) OreMined += evt.Amount;
        }

        private void OnRunSummary(RunSummary evt)
        {
            Summary = evt;
            RunEnded = true;
        }
    }
}
