using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LastLantern.Core.Boot
{
    /// <summary>
    /// Boot sahnesi açıldığında kısa bir bekleme sonrası sonraki sahneyi yükler.
    /// Boot sahne dosyasına bileşen eklemeden çalışır.
    /// </summary>
    public sealed class BootFlow : MonoBehaviour
    {
        private BootConfig _config;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void OnFirstSceneLoaded()
        {
            var config = Resources.Load<BootConfig>(BootConfig.ResourcePath);
            if (config == null || SceneManager.GetActiveScene().name != config.bootSceneName) return;

            var runner = new GameObject(nameof(BootFlow)).AddComponent<BootFlow>();
            runner._config = config;
        }

        private IEnumerator Start()
        {
            yield return new WaitForSecondsRealtime(_config.delaySeconds);
            SceneManager.LoadScene(_config.nextSceneName);
        }
    }
}
