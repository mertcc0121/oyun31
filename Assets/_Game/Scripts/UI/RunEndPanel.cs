using LastLantern.Events;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace LastLantern.UI
{
    /// <summary>
    /// Sefer bitince "Söndün" ya da "Sefer tamamlandı" panelini açar: tur, seferde toplanan gold, sefer sonu
    /// ödülü, (varsa) Kandil bonusu ve boss ödülü, toplam ve ore. "Köz'e dön" düğmesi Hub'a götürür.
    /// </summary>
    public sealed class RunEndPanel : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private TMP_Text titleLabel;
        [SerializeField] private TMP_Text summaryLabel;
        [FormerlySerializedAs("retryButton")] [SerializeField] private Button homeButton;

        private void Awake()
        {
            panel.SetActive(false);
            homeButton.onClick.AddListener(OnHomeClicked);
        }

        private void OnDestroy()
        {
            homeButton.onClick.RemoveListener(OnHomeClicked);
        }

        private void OnEnable()
        {
            EventBus.Subscribe<RunSummary>(OnRunSummary);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<RunSummary>(OnRunSummary);
        }

        private void OnRunSummary(RunSummary evt)
        {
            titleLabel.SetText(evt.Victory ? "Sefer tamamlandı" : "Söndün");
            summaryLabel.SetText(Describe(evt));
            panel.SetActive(true);
        }

        public static string Describe(RunSummary evt)
        {
            var text = $"Tur {evt.Turn}\n\nSeferde gold  {evt.RunGold}\nTur ödülü  +{evt.TurnBonus}";
            if (evt.KandilBonus > 0) text += $"\nKandil bonusu  +{evt.KandilBonus}";
            if (evt.BossGold > 0 || evt.BossOre > 0) text += $"\nBoss ödülü  +{evt.BossGold} gold, +{evt.BossOre} ore";
            return text + $"\nToplam gold  {evt.TotalGold}\nOre  {evt.Ore}";
        }

        private static void OnHomeClicked()
        {
            EventBus.Publish(new HubReturnRequested());
        }
    }
}
