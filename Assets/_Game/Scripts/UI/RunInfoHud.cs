using LastLantern.Events;
using TMPro;
using UnityEngine;

namespace LastLantern.UI
{
    /// <summary>HUD'daki tur sayacı ve sefer gold'u.</summary>
    public sealed class RunInfoHud : MonoBehaviour
    {
        [SerializeField] private TMP_Text turnLabel;
        [SerializeField] private TMP_Text goldLabel;

        private void OnEnable()
        {
            EventBus.Subscribe<TurnStarted>(OnTurnStarted);
            EventBus.Subscribe<GoldChanged>(OnGoldChanged);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<TurnStarted>(OnTurnStarted);
            EventBus.Unsubscribe<GoldChanged>(OnGoldChanged);
        }

        private void OnTurnStarted(TurnStarted evt)
        {
            turnLabel.SetText("Tur {0}/{1}", evt.Turn, evt.TurnCount);
        }

        private void OnGoldChanged(GoldChanged evt)
        {
            goldLabel.SetText("Gold {0}", evt.RunTotal);
        }
    }
}
