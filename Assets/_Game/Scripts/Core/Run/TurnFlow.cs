using LastLantern.Events;
using UnityEngine;

namespace LastLantern.Core.Run
{
    /// <summary>
    /// Seferin tur döngüsü: teklif göster → seçimi al → yürüt → odayı başlat → bitince sıradaki tur.
    /// Kamp ve boss turlarında teklif yoktur. Kahraman ölünce ya da son tur bitince sefer biter.
    /// HP akması kampta ve sefer bitince durdurulur (HpDrainPaused).
    /// </summary>
    public sealed class TurnFlow : MonoBehaviour
    {
        [SerializeField] private RunConfig config;
        [SerializeField] private CombatScalingConfig scaling;

        private RunProgress _progress;
        private RoomOffer[] _offers;
        private RoomKind _pendingKind;
        private int _pendingSlot;
        private bool _walking;
        private bool _inRoom;
        private bool _ended;

        public int Seed { get; private set; }

        private void Awake()
        {
            _progress = new RunProgress(config);
            Seed = config.randomizeSeed ? System.Environment.TickCount : config.seed;
        }

        private void OnEnable()
        {
            EventBus.Subscribe<RoomChosen>(OnRoomChosen);
            EventBus.Subscribe<WalkFinished>(OnWalkFinished);
            EventBus.Subscribe<RoomCompleted>(OnRoomCompleted);
            EventBus.Subscribe<HeroDied>(OnHeroDied);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<RoomChosen>(OnRoomChosen);
            EventBus.Unsubscribe<WalkFinished>(OnWalkFinished);
            EventBus.Unsubscribe<RoomCompleted>(OnRoomCompleted);
            EventBus.Unsubscribe<HeroDied>(OnHeroDied);
        }

        private void Start()
        {
            BeginTurn();
        }

        private void BeginTurn()
        {
            EventBus.Publish(new TurnStarted(_progress.Turn, config.turnCount));

            if (_progress.HasOffer)
            {
                _offers = RoomOfferGenerator.Generate(config, scaling, Seed, _progress.Turn);
                EventBus.Publish(new OfferShown(_progress.Turn, _offers));
                return;
            }

            Walk(_progress.IsBossTurn ? RoomKind.Boss : RoomKind.Camp, -1);
        }

        private void OnRoomChosen(RoomChosen evt)
        {
            if (_ended || _walking || _inRoom || _offers == null || evt.Turn != _progress.Turn) return;
            if (evt.Slot < 0 || evt.Slot >= _offers.Length) return;

            var kind = _offers[evt.Slot].Kind;
            _offers = null;
            Walk(kind, evt.Slot);
        }

        private void Walk(RoomKind kind, int slot)
        {
            _pendingKind = kind;
            _pendingSlot = slot;
            _walking = true;
            EventBus.Publish(new WalkRequested(kind));
        }

        private void OnWalkFinished(WalkFinished evt)
        {
            if (!_walking || _ended) return;
            _walking = false;
            _inRoom = true;
            if (RoomKindRules.PausesDrain(_pendingKind)) EventBus.Publish(new HpDrainPaused(true));
            EventBus.Publish(new RoomEntered(_progress.Turn, _pendingKind, _pendingSlot, Seed));
        }

        private void OnRoomCompleted(RoomCompleted evt)
        {
            if (_ended || !_inRoom || evt.Turn != _progress.Turn) return;
            _inRoom = false;
            if (RoomKindRules.PausesDrain(_pendingKind)) EventBus.Publish(new HpDrainPaused(false));

            if (_progress.CompleteTurn()) End(true);
            else BeginTurn();
        }

        private void OnHeroDied(HeroDied evt)
        {
            if (_ended) return;
            _progress.Fail();
            End(false, evt.Abandoned);
        }

        private void End(bool victory, bool abandoned = false)
        {
            _ended = true;
            _walking = false;
            _inRoom = false;
            EventBus.Publish(new HpDrainPaused(true));
            EventBus.Publish(new RunEnded(victory, _progress.Turn, abandoned));
        }
    }
}
