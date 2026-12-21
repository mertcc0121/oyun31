using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LastLantern.UI
{
    /// <summary>
    /// Dolan bekleme göstergesi: dolgu soldan sağa dolar, hazır olunca rengi değişir.
    /// Etiket yalnızca gösterilen durum değişince yenilenir (her karede metin üretmez).
    /// Gerekirse tüm gösterge kısa süre titrer (boşa giden dokunuş gibi).
    /// </summary>
    public abstract class CooldownGauge : MonoBehaviour
    {
        [Tooltip("Sol kenara sabitlenmiş dolgu; genişlik anchorMax.x ile değişir.")]
        [SerializeField] private RectTransform fill;
        [SerializeField] private Image fillImage;
        [SerializeField] private TMP_Text label;
        [SerializeField] private Color chargingColor = new Color(0.45f, 0.45f, 0.5f, 1f);
        [SerializeField] private Color readyColor = Color.white;

        [Header("Boşa dokunuş titremesi")]
        [Tooltip("Titremenin süresi (sn).")]
        [Min(0f)] [SerializeField] private float shakeSeconds = 0.15f;

        [Tooltip("Titremenin yatay genliği (piksel).")]
        [Min(0f)] [SerializeField] private float shakeAmplitude = 8f;

        private GaugeShake _shake;
        private RectTransform _rect;
        private Vector2 _basePosition;
        private float _shownOffset;
        private int _shownKey = int.MinValue;

        /// <summary>Etiketin durumu: aynı anahtar için metin yeniden yazılmaz.</summary>
        protected abstract int LabelKey(float remaining, bool ready);

        protected abstract void WriteLabel(TMP_Text target, float remaining, bool ready);

        /// <summary>Göstergeyi kısa süre titretir. Süre dolunca eski konumuna döner.</summary>
        protected void Shake()
        {
            EnsureShake();
            _shake.Trigger();
        }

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

        private void Update()
        {
            EnsureShake();
            _shake.Tick(Time.unscaledDeltaTime);
            var offset = _shake.Offset;
            if (Mathf.Approximately(offset, _shownOffset)) return;

            // Titreme başlarken konum hatırlanır; bitince aynen geri konur.
            if (_shownOffset == 0f) _basePosition = _rect.anchoredPosition;
            _shownOffset = offset;
            _rect.anchoredPosition = _basePosition + new Vector2(offset, 0f);
        }

        private void EnsureShake()
        {
            if (_shake != null) return;
            _rect = (RectTransform)transform;
            _shake = new GaugeShake(shakeSeconds, shakeAmplitude);
        }
    }
}
