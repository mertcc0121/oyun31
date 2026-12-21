using LastLantern.Events;
using UnityEngine;
using UnityEngine.UI;

namespace LastLantern.UI
{
    /// <summary>"Sefere Çık" düğmesi: RunStartRequested yayınlar, sahne akışı Run sahnesini açar.</summary>
    public sealed class StartRunButton : MonoBehaviour
    {
        [SerializeField] private Button button;

        private void Awake()
        {
            button.onClick.AddListener(OnClicked);
        }

        private void OnDestroy()
        {
            button.onClick.RemoveListener(OnClicked);
        }

        private static void OnClicked()
        {
            EventBus.Publish(new RunStartRequested());
        }
    }
}
