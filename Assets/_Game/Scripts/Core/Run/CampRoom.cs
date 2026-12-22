using LastLantern.Events;
using UnityEngine;

namespace LastLantern.Core.Run
{
    /// <summary>
    /// Kamp (29. tur): HP'yi doldurur. HP akması bu odada durur (TurnFlow). Oyuncu "Boss'a hazırım"
    /// deyince (CampPanel → BossReadyRequested) odayı bitirir; sıradaki tur boss'a yürünür.
    /// </summary>
    public sealed class CampRoom : MonoBehaviour
    {
        private int _turn;
        private bool _active;

        private void OnEnable()
        {
            EventBus.Subscribe<RoomEntered>(OnRoomEntered);
            EventBus.Subscribe<BossReadyRequested>(OnBossReady);
            EventBus.Subscribe<SkipRoomRequested>(OnSkipRoom);
            EventBus.Subscribe<HeroDied>(OnHeroDied);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<RoomEntered>(OnRoomEntered);
            EventBus.Unsubscribe<BossReadyRequested>(OnBossReady);
            EventBus.Unsubscribe<SkipRoomRequested>(OnSkipRoom);
            EventBus.Unsubscribe<HeroDied>(OnHeroDied);
        }

        // Olay işleyicileri internal: EditMode testleri (Awake/OnEnable çağrılmadan) doğrudan çağırır.

        internal void OnRoomEntered(RoomEntered evt)
        {
            if (evt.Kind != RoomKind.Camp || _active) return;

            _turn = evt.Turn;
            _active = true;
            EventBus.Publish(new HeroHealRequested(0f, true));
        }

        internal void OnBossReady(BossReadyRequested evt)
        {
            Finish();
        }

        private void OnSkipRoom(SkipRoomRequested evt)
        {
            Finish();
        }

        private void OnHeroDied(HeroDied evt)
        {
            _active = false;
        }

        private void Finish()
        {
            if (!_active) return;
            _active = false;
            EventBus.Publish(new RoomCompleted(_turn));
        }
    }
}
