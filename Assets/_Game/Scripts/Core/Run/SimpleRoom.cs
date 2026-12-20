using LastLantern.Events;
using UnityEngine;

namespace LastLantern.Core.Run
{
    /// <summary>
    /// Kamp ve henüz yapılmamış odalar: kısa bir yazı gösterir, süre dolunca odayı bitirir.
    /// Kamp HP'yi doldurur. Maden ve Sandık 1.3b'de, boss 1.3d'de gerçek odalarla değişir.
    /// </summary>
    public sealed class SimpleRoom : MonoBehaviour
    {
        [SerializeField] private RunConfig config;

        private int _turn;
        private float _remaining;
        private bool _active;

        private void OnEnable()
        {
            EventBus.Subscribe<RoomEntered>(OnRoomEntered);
            EventBus.Subscribe<SkipRoomRequested>(OnSkipRoom);
            EventBus.Subscribe<HeroDied>(OnHeroDied);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<RoomEntered>(OnRoomEntered);
            EventBus.Unsubscribe<SkipRoomRequested>(OnSkipRoom);
            EventBus.Unsubscribe<HeroDied>(OnHeroDied);
        }

        private void Update()
        {
            if (!_active) return;
            _remaining -= Time.deltaTime;
            if (_remaining <= 0f) Finish();
        }

        private void OnRoomEntered(RoomEntered evt)
        {
            var text = Text(evt.Kind);
            if (text == null) return;

            if (evt.Kind == RoomKind.Camp) EventBus.Publish(new HeroHealRequested(0f, true));

            _turn = evt.Turn;
            _remaining = config.placeholderSeconds;
            _active = true;
            EventBus.Publish(new BannerRequested(text, config.placeholderSeconds));
        }

        private static string Text(RoomKind kind)
        {
            switch (kind)
            {
                case RoomKind.Camp: return "Kamp\nHP doldu";
                case RoomKind.Mine: return "Maden\n(1.3b'de gelecek)";
                case RoomKind.Chest: return "Sandık\n(1.3b'de gelecek)";
                case RoomKind.Boss: return "Bataklık Bekçisi\n(1.3d'de gelecek)";
                default: return null;
            }
        }

        private void OnSkipRoom(SkipRoomRequested evt)
        {
            if (_active) Finish();
        }

        private void OnHeroDied(HeroDied evt)
        {
            _active = false;
        }

        private void Finish()
        {
            _active = false;
            EventBus.Publish(new RoomCompleted(_turn));
        }
    }
}
