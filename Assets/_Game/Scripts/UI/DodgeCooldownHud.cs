using LastLantern.Events;
using TMPro;
using UnityEngine;

namespace LastLantern.UI
{
    /// <summary>Ekranın altındaki kaçınma bekleme göstergesi.</summary>
    public sealed class DodgeCooldownHud : CooldownGauge
    {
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
            Show(evt.Remaining, evt.Total);
        }

        protected override int LabelKey(float remaining, bool ready)
        {
            return ready ? 0 : Mathf.CeilToInt(remaining);
        }

        protected override void WriteLabel(TMP_Text target, float remaining, bool ready)
        {
            if (ready) target.SetText("Kaçınma: kaydır");
            else target.SetText("Kaçınma {0}", Mathf.CeilToInt(remaining));
        }
    }
}
