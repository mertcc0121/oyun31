using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LastLantern.UI
{
    /// <summary>
    /// Dolan bekleme göstergesi: dolgu soldan sağa dolar, hazır olunca rengi değişir.
    /// Etiket yalnızca gösterilen durum değişince yenilenir (her karede metin üretmez).
    /// </summary>
    public abstract class CooldownGauge : MonoBehaviour
    {
        [Tooltip("Sol kenara sabitlenmiş dolgu; genişlik anchorMax.x ile değişir.")]
        [SerializeField] private RectTransform fill;
        [SerializeField] private Image fillImage;
        [SerializeField] private TMP_Text label;
        [SerializeField] private Color chargingColor = new Color(0.45f, 0.45f, 0.5f, 1f);
        [SerializeField] private Color readyColor = Color.white;

        private int _shownKey = int.MinValue;

        /// <summary>Etiketin durumu: aynı anahtar için metin yeniden yazılmaz.</summary>
        protected abstract int LabelKey(float remaining, bool ready);

        protected abstract void WriteLabel(TMP_Text target, float remaining, bool ready);

        protected void Show(float remaining, float total)
        {
            var ready = remaining <= 0f;
            var progress = total > 0f ? 1f - Mathf.Clamp01(remaining / total) : 1f;
            var anchorMax = fill.anchorMax;
            if (!Mathf.Approximately(anchorMax.x, progress))
            {
                anchorMax.x = progress;
                fill.anchorMax = anchorMax;
            }

            var key = LabelKey(remaining, ready);
            if (key == _shownKey) return;
            _shownKey = key;
            if (fillImage != null) fillImage.color = ready ? readyColor : chargingColor;
            WriteLabel(label, remaining, ready);
        }
    }
}
