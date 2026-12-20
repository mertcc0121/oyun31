using LastLantern.Events;
using TMPro;

namespace LastLantern.UI
{
    /// <summary>
    /// Tık saldırısının bekleme göstergesi: vuruştan sonra boşalır, dolarken gri, dolunca parlak.
    /// Bekleme sırasında dokunuş bir şey yapmadığı için oyuncu ne zaman vurabileceğini buradan görür.
    /// </summary>
    public sealed class TapCooldownHud : CooldownGauge
    {
        private void OnEnable()
        {
            EventBus.Subscribe<TapCooldownChanged>(OnCooldownChanged);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<TapCooldownChanged>(OnCooldownChanged);
        }

        private void OnCooldownChanged(TapCooldownChanged evt)
        {
            Show(evt.Remaining, evt.Total);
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
