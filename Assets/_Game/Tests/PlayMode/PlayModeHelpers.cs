using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace LastLantern.Tests.PlayMode
{
    /// <summary>
    /// PlayMode testlerinin ortak yardımcıları: düğmeye basma, bekleme, geçici kayıt yolu ve ayar yükleme.
    /// </summary>
    public static class PlayModeHelpers
    {
        /// <summary>Projedeki bir ScriptableObject ayarı (testler yalnızca Editor'de çalışır).</summary>
        public static T LoadConfig<T>(string path) where T : ScriptableObject
        {
#if UNITY_EDITOR
            return UnityEditor.AssetDatabase.LoadAssetAtPath<T>(path);
#else
            return null;
#endif
        }

        /// <summary>Her koşu için benzersiz geçici kayıt yolu; geliştiricinin kendi kaydına dokunulmaz.</summary>
        public static string NewTempSavePath(string prefix)
        {
            return Path.Combine(Path.GetTempPath(), "lastlantern_" + prefix + "_" + System.Guid.NewGuid().ToString("N") + ".json");
        }

        /// <summary>Yolu verilen nesne sahnede var ve sahne hiyerarşisinde etkin mi.</summary>
        public static bool IsActive(string path)
        {
            var go = GameObject.Find(path);
            return go != null && go.activeInHierarchy;
        }

        /// <summary>Düğme etkisini gösterene kadar 0,25 saniyede bir dokunur.</summary>
        public static IEnumerator ClickUntil(string buttonPath, System.Func<bool> done)
        {
            var deadline = Time.unscaledTime + 10f;   // Duraklamada (timeScale 0) da işler.
            while (!done())
            {
                if (Time.unscaledTime > deadline) Assert.Fail("Düğme işe yaramadı ya da beklenen sonuç gelmedi: " + buttonPath);
                var target = BotInput.Find(buttonPath);
                if (target != null) yield return BotInput.Tap(BotInput.TapPoint(target));
                yield return new WaitForSecondsRealtime(0.25f);
            }
        }

        public static IEnumerator WaitUntil(System.Func<bool> condition, float timeoutSeconds, string message)
        {
            var deadline = Time.unscaledTime + timeoutSeconds;
            while (!condition())
            {
                if (Time.unscaledTime > deadline) Assert.Fail(message);
                yield return null;
            }
        }

        /// <summary>
        /// Açık bir ekrandaki satın alma düğmesine gerçek dokunuşla basar ve kaydın değiştiğini doğrular.
        /// </summary>
        /// <param name="changeCount">O ana kadar gelen MetaChanged olaylarının sayısı.</param>
        public static IEnumerator Buy(string panelPath, string buttonName, System.Func<int> changeCount)
        {
            var target = BotInput.FindDeep(panelPath, buttonName);
            Assert.IsNotNull(target, "alınabilir yükseltmenin düğmesi yok ya da basılamıyor: " + buttonName);
            var before = changeCount();
            yield return BotInput.Tap(BotInput.TapPoint(target));
            yield return WaitUntil(() => changeCount() > before, 2f, "satın alma gerçekleşmedi: " + buttonName);
        }

        /// <summary>Projedeki Logs klasörüne rapor yazar (Editor dışında bir şey yapmaz).</summary>
        public static void WriteReport(string text, string fileName)
        {
            if (!Application.isEditor) return;
            var logs = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Logs"));
            Directory.CreateDirectory(logs);
            File.WriteAllText(Path.Combine(logs, fileName), text);
        }

        /// <summary>Yolu verilen TextMeshPro etiketinin yazısı.</summary>
        public static string Label(string path)
        {
            var go = GameObject.Find(path);
            Assert.IsNotNull(go, path + " bulunamadı");
            var label = go.GetComponent<TMPro.TMP_Text>();
            Assert.IsNotNull(label, path + " bir TextMeshPro etiketi değil");
            return label.text;
        }

        /// <summary>Açık bir ekrandaki bir düğmenin yazısı (düğme basılabilir olmasa da).</summary>
        public static string TextOf(string panelPath, string buttonName)
        {
            var panel = GameObject.Find(panelPath);
            Assert.IsNotNull(panel, panelPath + " bulunamadı");
            foreach (var button in panel.GetComponentsInChildren<UnityEngine.UI.Button>(true))
            {
                if (button.name != buttonName) continue;
                var label = button.GetComponentInChildren<TMPro.TMP_Text>(true);
                return label != null ? label.text : null;
            }
            Assert.Fail(panelPath + " altında " + buttonName + " yok");
            return null;
        }
    }
}
