using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LastLantern.Core.Boot
{
    /// <summary>
    /// Boot sahnesi açıldığında kısa bir bekleme sonrası sonraki sahneyi yükler.
    /// Boot sahne dosyasına bileşen eklemeden çalışır. Kare hızını da açılışta ayarlar.
    /// </summary>
    public sealed class BootFlow : MonoBehaviour
    {
        private BootConfig _config;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void OnFirstSceneLoaded()
        {
            var config = Resources.Load<BootConfig>(BootConfig.ResourcePath);
            if (config == null) return;
            ApplyFrameRate(config);
            if (SceneManager.GetActiveScene().name != config.bootSceneName) return;

            var runner = new GameObject(nameof(BootFlow)).AddComponent<BootFlow>();
            runner._config = config;
        }

        /// <summary>Uygulama açılışında bir kez: VSync kapalı, kare hızı BootConfig'ten.</summary>
        internal static void ApplyFrameRate(BootConfig config)
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = config.targetFrameRate;
        }

        private IEnumerator Start()
        {
            yield return new WaitForSecondsRealtime(_config.delaySeconds);
            SceneManager.LoadScene(_config.nextSceneName);
        }
    }
}
