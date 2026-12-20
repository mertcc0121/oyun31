using LastLantern.Events;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LastLantern.UI
{
    /// <summary>
    /// Sefer bitince "Söndün" ya da "Sefer tamamlandı" panelini açar: tur, seferde toplanan gold, sefer sonu
    /// ödülü, (varsa) Kandil bonusu, toplam ve ore. Tekrar Dene seferi yeniden başlatır.
    /// </summary>
    public sealed class RunEndPanel : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private TMP_Text titleLabel;
        [SerializeField] private TMP_Text summaryLabel;
        [SerializeField] private Button retryButton;

        private void Awake()
        {
            panel.SetActive(false);
            retryButton.onClick.AddListener(OnRetryClicked);
        }

        private void OnDestroy()
        {
            retryButton.onClick.RemoveListener(OnRetryClicked);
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
            return text + $"\nToplam gold  {evt.TotalGold}\nOre  {evt.Ore}";
        }

        private static void OnRetryClicked()
        {
            EventBus.Publish(new RunRestartRequested());
        }
    }
}
