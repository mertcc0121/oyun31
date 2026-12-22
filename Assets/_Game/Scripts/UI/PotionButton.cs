using LastLantern.Events;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LastLantern.UI
{
    /// <summary>
    /// HUD'daki iksir düğmesi: iksir sayısını gösterir, dokununca iksir kullanılmasını ister.
    /// Oda kartları açıkken düğme gizlenir ve dokunuş almaz: Run sahnesinde düğme üçüncü kartın
    /// altına denk gelir, kart seçimini engellerdi.
    /// </summary>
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
            EventBus.Subscribe<OfferShown>(OnOfferShown);
            EventBus.Subscribe<RoomChosen>(OnRoomChosen);
            EventBus.Subscribe<RunEnded>(OnRunEnded);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<PotionsChanged>(OnPotionsChanged);
            EventBus.Unsubscribe<OfferShown>(OnOfferShown);
            EventBus.Unsubscribe<RoomChosen>(OnRoomChosen);
            EventBus.Unsubscribe<RunEnded>(OnRunEnded);
        }

        private void OnPotionsChanged(PotionsChanged evt)
        {
            label.SetText("İksir {0}/{1}", evt.Count, evt.Max);
            button.interactable = evt.Count > 0;
        }

        private void OnOfferShown(OfferShown evt)
        {
            // Nesne kapatılmaz: kapalı nesne RoomChosen'ı duyamaz. Çizimler ve düğme kapatılır,
            // dokunuşlar altındaki karta geçer.
            Show(false);
        }

        private void OnRoomChosen(RoomChosen evt)
        {
            Show(true);
        }

        private void OnRunEnded(RunEnded evt)
        {
            button.interactable = false;
        }

        private void Show(bool shown)
        {
            foreach (var graphic in GetComponentsInChildren<Graphic>()) graphic.enabled = shown;
            button.enabled = shown;
        }

        private static void OnClicked()
        {
            EventBus.Publish(new PotionUseRequested());
        }
    }
}
