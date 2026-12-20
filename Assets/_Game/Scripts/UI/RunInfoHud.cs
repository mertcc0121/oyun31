using LastLantern.Events;
using TMPro;
using UnityEngine;

namespace LastLantern.UI
{
    /// <summary>HUD'daki tur sayacı, sefer gold'u ve ore'u.</summary>
    public sealed class RunInfoHud : MonoBehaviour
    {
        [SerializeField] private TMP_Text turnLabel;
        [SerializeField] private TMP_Text goldLabel;
        [SerializeField] private TMP_Text oreLabel;

        private void OnEnable()
        {
            EventBus.Subscribe<TurnStarted>(OnTurnStarted);
            EventBus.Subscribe<GoldChanged>(OnGoldChanged);
            EventBus.Subscribe<OreChanged>(OnOreChanged);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<TurnStarted>(OnTurnStarted);
            EventBus.Unsubscribe<GoldChanged>(OnGoldChanged);
            EventBus.Unsubscribe<OreChanged>(OnOreChanged);
        }

        private void OnTurnStarted(TurnStarted evt)
        {
            turnLabel.SetText("Tur {0}/{1}", evt.Turn, evt.TurnCount);
        }

        private void OnGoldChanged(GoldChanged evt)
        {
            goldLabel.SetText("Gold {0}", evt.RunTotal);
        }

        private void OnOreChanged(OreChanged evt)
        {
            oreLabel.SetText("Ore {0}", evt.RunTotal);
        }
    }
}
