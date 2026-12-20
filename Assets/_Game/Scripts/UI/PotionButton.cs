using LastLantern.Events;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LastLantern.UI
{
    /// <summary>HUD'daki iksir düğmesi: iksir sayısını gösterir, dokununca iksir kullanılmasını ister.</summary>
    public sealed class PotionButton : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private TMP_Text label;

        private void Awake()
        {
            button.onClick.AddListener(OnClicked);
        }

        private void OnDestroy()
        {
            button.onClick.RemoveListener(OnClicked);
        }

        private void OnEnable()
        {
            EventBus.Subscribe<PotionsChanged>(OnPotionsChanged);
            EventBus.Subscribe<RunEnded>(OnRunEnded);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<PotionsChanged>(OnPotionsChanged);
            EventBus.Unsubscribe<RunEnded>(OnRunEnded);
        }

        private void OnPotionsChanged(PotionsChanged evt)
        {
            label.SetText("İksir {0}/{1}", evt.Count, evt.Max);
            button.interactable = evt.Count > 0;
        }

        private void OnRunEnded(RunEnded evt)
        {
            button.interactable = false;
        }

        private static void OnClicked()
        {
            EventBus.Publish(new PotionUseRequested());
        }
    }
}
