using LastLantern.Events;
using UnityEngine;
using UnityEngine.UI;

namespace LastLantern.UI
{
    /// <summary>
    /// Köz'de başka bir ekranı açan düğme(ler): "Kandil Ağacı", "Demirci", "Geri".
    /// Aynı hedefe giden düğmeler tek bileşende toplanabilir.
    /// </summary>
    public sealed class ScreenButton : MonoBehaviour
    {
        [SerializeField] private Button[] buttons;
        [SerializeField] private AppScreen target;

        private void Awake()
        {
            foreach (var button in buttons) button.onClick.AddListener(OnClicked);
        }

        private void OnDestroy()
        {
            foreach (var button in buttons)
            {
                if (button != null) button.onClick.RemoveListener(OnClicked);
            }
        }

        private void OnClicked()
        {
            EventBus.Publish(new ScreenRequested(target));
        }
    }
}
