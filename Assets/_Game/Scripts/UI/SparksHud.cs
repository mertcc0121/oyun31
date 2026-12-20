using LastLantern.Events;
using TMPro;
using UnityEngine;

namespace LastLantern.UI
{
    /// <summary>HUD'daki sefer içi Kıvılcım sayacı.</summary>
    public sealed class SparksHud : MonoBehaviour
    {
        [SerializeField] private TMP_Text label;

        private void OnEnable()
        {
            EventBus.Subscribe<SparksChanged>(OnSparksChanged);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<SparksChanged>(OnSparksChanged);
        }

        private void OnSparksChanged(SparksChanged evt)
        {
            label.SetText("Kıvılcım {0}", evt.Total);
        }
    }
}
