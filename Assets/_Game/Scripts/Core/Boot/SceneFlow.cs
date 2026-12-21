using LastLantern.Events;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LastLantern.Core.Boot
{
    /// <summary>
    /// Sahneler arası akış: Köz'de "Sefere Çık" → Run, sefer sonunda "Köz'e dön" → Hub.
    /// Akış: Boot → Hub → Run → (ölüm / zafer paneli) → Hub.
    /// </summary>
    public sealed class SceneFlow : MonoBehaviour
    {
        [SerializeField] private string runScene = SceneNames.Run;
        [SerializeField] private string hubScene = SceneNames.Hub;

        private void OnEnable()
        {
            EventBus.Subscribe<RunStartRequested>(OnRunStartRequested);
            EventBus.Subscribe<HubReturnRequested>(OnHubReturnRequested);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<RunStartRequested>(OnRunStartRequested);
            EventBus.Unsubscribe<HubReturnRequested>(OnHubReturnRequested);
        }

        private void OnRunStartRequested(RunStartRequested evt)
        {
            SceneManager.LoadScene(runScene);
        }

        private void OnHubReturnRequested(HubReturnRequested evt)
        {
            SceneManager.LoadScene(hubScene);
        }
    }
}
