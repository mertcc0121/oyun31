using LastLantern.Events;
using TMPro;
using UnityEngine;

namespace LastLantern.UI
{
    /// <summary>Ekranın altındaki kaçınma bekleme göstergesi.</summary>
    public sealed class DodgeCooldownHud : MonoBehaviour
    {
        [Tooltip("Sol kenara sabitlenmiş dolgu; genişlik anchorMax.x ile değişir.")]
        [SerializeField] private RectTransform fill;
        [SerializeField] private TMP_Text label;

        private int _shown = -1;

        private void OnEnable()
        {
            EventBus.Subscribe<DodgeCooldownChanged>(OnCooldownChanged);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<DodgeCooldownChanged>(OnCooldownChanged);
        }

        private void OnCooldownChanged(DodgeCooldownChanged evt)
        {
            var ready = evt.Total > 0f ? 1f - Mathf.Clamp01(evt.Remaining / evt.Total) : 1f;
            var anchorMax = fill.anchorMax;
            if (!Mathf.Approximately(anchorMax.x, ready))
            {
                anchorMax.x = ready;
                fill.anchorMax = anchorMax;
            }

            // Etiket yalnızca gösterilen tam saniye değişince yenilenir (her karede metin üretmez).
            var seconds = Mathf.CeilToInt(evt.Remaining);
            if (seconds == _shown) return;
            _shown = seconds;
            if (seconds <= 0) label.SetText("Kaçınma: kaydır");
            else label.SetText("Kaçınma {0}", seconds);
        }
    }
}
