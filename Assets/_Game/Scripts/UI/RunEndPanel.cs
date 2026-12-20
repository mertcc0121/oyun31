using LastLantern.Events;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LastLantern.UI
{
    /// <summary>Sefer bitince "Söndün" ya da "Sefer tamamlandı" panelini açar; Tekrar Dene yeniden başlatır.</summary>
    public sealed class RunEndPanel : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private TMP_Text titleLabel;
        [SerializeField] private TMP_Text summaryLabel;
        [SerializeField] private Button retryButton;

        private int _gold;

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
            EventBus.Subscribe<GoldChanged>(OnGoldChanged);
            EventBus.Subscribe<RunEnded>(OnRunEnded);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<GoldChanged>(OnGoldChanged);
            EventBus.Unsubscribe<RunEnded>(OnRunEnded);
        }

        private void OnGoldChanged(GoldChanged evt)
        {
            _gold = evt.RunTotal;
        }

        private void OnRunEnded(RunEnded evt)
        {
            titleLabel.SetText(evt.Victory ? "Sefer tamamlandı" : "Söndün");
            summaryLabel.SetText("Tur {0}\nGold {1}", evt.Turn, _gold);
            panel.SetActive(true);
        }

        private static void OnRetryClicked()
        {
            EventBus.Publish(new RunRestartRequested());
        }
    }
}
