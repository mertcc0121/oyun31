using LastLantern.Events;
using TMPro;
using UnityEngine;

namespace LastLantern.UI
{
    /// <summary>Ekranın üstündeki ince yağ barı ve sayısı.</summary>
    public sealed class OilBarHud : MonoBehaviour
    {
        [Tooltip("Sol kenara sabitlenmiş dolgu; genişliği anchorMax.x ile değişir.")]
        [SerializeField] private RectTransform fill;

        [SerializeField] private TMP_Text valueLabel;

        private int _shownValue = -1;

        private void OnEnable()
        {
            EventBus.Subscribe<OilChanged>(OnOilChanged);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<OilChanged>(OnOilChanged);
        }

        private void OnOilChanged(OilChanged evt)
        {
            var anchorMax = fill.anchorMax;
            anchorMax.x = Mathf.Clamp01(evt.Normalized);
            fill.anchorMax = anchorMax;

            var value = Mathf.CeilToInt(evt.Current);
            if (value == _shownValue) return;

            _shownValue = value;
            valueLabel.SetText("{0}", value);
        }
    }
}
