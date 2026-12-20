using LastLantern.Events;
using TMPro;
using UnityEngine;

namespace LastLantern.UI
{
    /// <summary>Süreli odanın (maden) kalan süresi; süre yokken gizli.</summary>
    public sealed class RoomTimerHud : MonoBehaviour
    {
        [SerializeField] private TMP_Text label;

        private int _shownTenths = -1;

        private void Awake()
        {
            label.gameObject.SetActive(false);
        }

        private void OnEnable()
        {
            EventBus.Subscribe<RoomTimerChanged>(OnTimerChanged);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<RoomTimerChanged>(OnTimerChanged);
        }

        private void OnTimerChanged(RoomTimerChanged evt)
        {
            var visible = evt.Remaining > 0f;
            if (label.gameObject.activeSelf != visible) label.gameObject.SetActive(visible);
            if (!visible) return;

            // Metin yalnızca gösterilen onda bir saniye değişince yenilenir.
            var tenths = Mathf.CeilToInt(evt.Remaining * 10f);
            if (tenths == _shownTenths) return;
            _shownTenths = tenths;
            label.SetText("{0:1} sn", tenths / 10f);
        }
    }
}
