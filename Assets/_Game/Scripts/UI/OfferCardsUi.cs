using LastLantern.Core.Run;
using LastLantern.Events;
using LastLantern.Visual;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LastLantern.UI
{
    /// <summary>Turun oda kartlarını gösterir; dokunulan kartı RoomChosen olarak yayınlar.</summary>
    public sealed class OfferCardsUi : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private Button[] cards;
        [SerializeField] private TMP_Text[] labels;
        [SerializeField] private Image[] backgrounds;
        [SerializeField] private Image[] icons;
        [SerializeField] private IconSet iconSet;

        [Header("Kart renkleri")]
        [SerializeField] private Color combatColor;
        [SerializeField] private Color eliteColor;
        [SerializeField] private Color mineColor;
        [SerializeField] private Color chestColor;

        private int _turn;

        private void Awake()
        {
            panel.SetActive(false);
            for (var i = 0; i < cards.Length; i++)
            {
                var slot = i;
                cards[i].onClick.AddListener(() => OnCardClicked(slot));
            }
        }

        private void OnDestroy()
        {
            foreach (var card in cards) card.onClick.RemoveAllListeners();
        }

        private void OnEnable()
        {
            EventBus.Subscribe<OfferShown>(OnOfferShown);
            EventBus.Subscribe<RunEnded>(OnRunEnded);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<OfferShown>(OnOfferShown);
            EventBus.Unsubscribe<RunEnded>(OnRunEnded);
        }

        private void OnOfferShown(OfferShown evt)
        {
            _turn = evt.Turn;
            for (var i = 0; i < cards.Length; i++)
            {
                var visible = i < evt.Offers.Length;
                cards[i].gameObject.SetActive(visible);
                if (!visible) continue;

                var offer = evt.Offers[i];
                labels[i].SetText(Describe(offer));
                backgrounds[i].color = ColorOf(offer);
                UiIcon.Show(icons[i], iconSet.Room(offer.Kind));
            }
            panel.SetActive(true);
        }

        private void OnCardClicked(int slot)
        {
            panel.SetActive(false);
            EventBus.Publish(new RoomChosen(_turn, slot));
        }

        private void OnRunEnded(RunEnded evt)
        {
            panel.SetActive(false);
        }

        private static string Describe(RoomOffer offer)
        {
            switch (offer.Kind)
            {
                case RoomKind.Combat:
                    return offer.HasElite
                        ? $"Savaş\n{offer.EnemyCount} düşman\nElite!"
                        : $"Savaş\n{offer.EnemyCount} düşman";
                case RoomKind.Mine: return "Maden\nore";
                case RoomKind.Chest: return "Sandık\nödül";
                default: return offer.Kind.ToString();
            }
        }

        private Color ColorOf(RoomOffer offer)
        {
            switch (offer.Kind)
            {
                case RoomKind.Combat: return offer.HasElite ? eliteColor : combatColor;
                case RoomKind.Mine: return mineColor;
                default: return chestColor;
            }
        }
    }
}
