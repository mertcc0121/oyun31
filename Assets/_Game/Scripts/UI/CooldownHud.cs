using LastLantern.Events;
using TMPro;
using UnityEngine;

namespace LastLantern.UI
{
    /// <summary>Ekranın altındaki Parlama ve kaçınma bekleme göstergeleri.</summary>
    public sealed class CooldownHud : MonoBehaviour
    {
        [Tooltip("Sol kenara sabitlenmiş dolgular; genişlik anchorMax.x ile değişir.")]
        [SerializeField] private RectTransform flareFill;
        [SerializeField] private TMP_Text flareLabel;
        [SerializeField] private RectTransform dodgeFill;
        [SerializeField] private TMP_Text dodgeLabel;

        private int _flareShown = -1;
        private int _dodgeShown = -1;

        private void OnEnable()
        {
            EventBus.Subscribe<CooldownsChanged>(OnCooldownsChanged);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<CooldownsChanged>(OnCooldownsChanged);
        }

        private void OnCooldownsChanged(CooldownsChanged evt)
        {
            SetFill(flareFill, evt.FlareRemaining, evt.FlareTotal);
            SetFill(dodgeFill, evt.DodgeRemaining, evt.DodgeTotal);
            SetLabel(flareLabel, "Parlama", evt.FlareRemaining, ref _flareShown);
            SetLabel(dodgeLabel, "Kaçınma", evt.DodgeRemaining, ref _dodgeShown);
        }

        private static void SetFill(RectTransform fill, float remaining, float total)
        {
            var ready = total > 0f ? 1f - Mathf.Clamp01(remaining / total) : 1f;
            var anchorMax = fill.anchorMax;
            if (Mathf.Approximately(anchorMax.x, ready)) return;
            anchorMax.x = ready;
            fill.anchorMax = anchorMax;
        }

        /// <summary>Etiketi yalnızca gösterilen tam saniye değişince yeniler (her karede metin üretmez).</summary>
        private static void SetLabel(TMP_Text label, string name, float remaining, ref int shown)
        {
            var seconds = Mathf.CeilToInt(remaining);
            if (seconds == shown) return;
            shown = seconds;

            if (seconds <= 0) label.SetText(name);
            else label.SetText(name + " {0}", seconds);
        }
    }
}
