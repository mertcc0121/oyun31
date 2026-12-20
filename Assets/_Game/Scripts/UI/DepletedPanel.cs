using LastLantern.Events;
using UnityEngine;
using UnityEngine.UI;

namespace LastLantern.UI
{
    /// <summary>Yağ bitince "Söndün" panelini açar; Tekrar Dene seferi yeniden başlatır.</summary>
    public sealed class DepletedPanel : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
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
            EventBus.Subscribe<OilDepleted>(OnOilDepleted);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<OilDepleted>(OnOilDepleted);
        }

        private void OnOilDepleted(OilDepleted evt)
        {
            panel.SetActive(true);
        }

        private static void OnRetryClicked()
        {
            EventBus.Publish(new RunRestartRequested());
        }
    }
}
