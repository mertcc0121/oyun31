using LastLantern.Events;
using TMPro;

namespace LastLantern.UI
{
    /// <summary>
    /// Tık saldırısının bekleme göstergesi: vuruştan sonra boşalır, dolarken gri, dolunca parlak.
    /// Bekleme sırasında dokunuş hasar vermez; böyle bir dokunuşta gösterge kısa süre titrer
    /// ki oyuncu boşa dokunduğunu fark etsin.
    /// </summary>
    public sealed class TapCooldownHud : CooldownGauge
    {
        private void OnEnable()
        {
            EventBus.Subscribe<TapCooldownChanged>(OnCooldownChanged);
            EventBus.Subscribe<TapRejected>(OnTapRejected);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<TapCooldownChanged>(OnCooldownChanged);
            EventBus.Unsubscribe<TapRejected>(OnTapRejected);
        }

        private void OnCooldownChanged(TapCooldownChanged evt)
        {
            Show(evt.Remaining, evt.Total);
        }

        private void OnTapRejected(TapRejected evt)
        {
            Shake();
        }

        protected override int LabelKey(float remaining, bool ready)
        {
            return ready ? 1 : 0;
        }

        protected override void WriteLabel(TMP_Text target, float remaining, bool ready)
        {
            target.SetText(ready ? "Vuruş hazır: düşmana dokun" : "Vuruş doluyor…");
        }
    }
}
