using LastLantern.Events;
using TMPro;
using UnityEngine;

namespace LastLantern.UI
{
    /// <summary>Ekranın ortasında kısa süreli bilgi yazısı (kamp, henüz yapılmamış odalar).</summary>
    public sealed class RoomBanner : MonoBehaviour
    {
        [SerializeField] private TMP_Text label;

        private float _remaining;

        private void Awake()
        {
            label.gameObject.SetActive(false);
        }

        private void OnEnable()
        {
            EventBus.Subscribe<BannerRequested>(OnBannerRequested);
            EventBus.Subscribe<RoomCompleted>(OnRoomCompleted);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<BannerRequested>(OnBannerRequested);
            EventBus.Unsubscribe<RoomCompleted>(OnRoomCompleted);
        }

        private void Update()
        {
            if (_remaining <= 0f) return;
            _remaining -= Time.deltaTime;
            if (_remaining <= 0f) label.gameObject.SetActive(false);
        }

        private void OnBannerRequested(BannerRequested evt)
        {
            label.SetText(evt.Text);
            label.gameObject.SetActive(true);
            _remaining = evt.Seconds;
        }

        private void OnRoomCompleted(RoomCompleted evt)
        {
            _remaining = 0f;
            label.gameObject.SetActive(false);
        }
    }
}
