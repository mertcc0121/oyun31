using LastLantern.Events;
using UnityEngine;
using UnityEngine.UI;

namespace LastLantern.UI
{
    /// <summary>
    /// Sefer ekranının köşesindeki duraklatma düğmesi ve duraklatma paneli. "Devam" sürdürür; "Seferi bitir"
    /// ölümle aynı yoldan bitirir: kazanç bankaya geçer, sefer sonu panelinden Köz'e dönülür.
    /// </summary>
    public sealed class PausePanel : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private Button pauseButton;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button endRunButton;

        private void Awake()
        {
            panel.SetActive(false);
            pauseButton.onClick.AddListener(OnPauseClicked);
            resumeButton.onClick.AddListener(OnResumeClicked);
            endRunButton.onClick.AddListener(OnEndRunClicked);
        }

        private void OnDestroy()
        {
            pauseButton.onClick.RemoveListener(OnPauseClicked);
            resumeButton.onClick.RemoveListener(OnResumeClicked);
            endRunButton.onClick.RemoveListener(OnEndRunClicked);
        }

        private void OnEnable()
        {
            EventBus.Subscribe<RunPauseChanged>(OnPauseChanged);
            EventBus.Subscribe<RunEnded>(OnRunEnded);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<RunPauseChanged>(OnPauseChanged);
            EventBus.Unsubscribe<RunEnded>(OnRunEnded);
        }

        private void OnPauseChanged(RunPauseChanged evt)
        {
            panel.SetActive(evt.Paused);
        }

        private void OnRunEnded(RunEnded evt)
        {
            panel.SetActive(false);
            pauseButton.gameObject.SetActive(false);
        }

        private static void OnPauseClicked()
        {
            EventBus.Publish(new RunPauseRequested(true));
        }

        private static void OnResumeClicked()
        {
            EventBus.Publish(new RunPauseRequested(false));
        }

        private static void OnEndRunClicked()
        {
            EventBus.Publish(new RunAbandonRequested());
        }
    }
}
