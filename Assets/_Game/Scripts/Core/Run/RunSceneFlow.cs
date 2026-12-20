using LastLantern.Events;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LastLantern.Core.Run
{
    /// <summary>Sefer sahnesinin yeniden başlatılmasını yönetir.</summary>
    public sealed class RunSceneFlow : MonoBehaviour
    {
        private void OnEnable()
        {
            EventBus.Subscribe<RunRestartRequested>(OnRestartRequested);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<RunRestartRequested>(OnRestartRequested);
        }

        private void OnRestartRequested(RunRestartRequested evt)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
