using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.EventSystems;

namespace LastLantern.Tests.PlayMode
{
    /// <summary>
    /// Botun oyuna dokunuşları: Input System'e fare durumu enjekte eder. Böylece gerçek dokunma yolu
    /// (CombatInput ışını, bekleme süresi, arayüzün EventSystem'i) çalışır; olaylar doğrudan yayınlanmaz.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class BotInput
    {
        private const int LeftButton = 1;
        private const int HoldFrames = 2;
        private static InputSettings.BackgroundBehavior _savedBackgroundBehavior;
        private static InputSettings.EditorInputBehaviorInPlayMode _savedEditorBehavior;
        private static bool _settingsChanged;

        /// <summary>
        /// Test yarıda kesilip geri alma çalışmazsa diye, Play Mode'dan çıkılırken de eski ayarlara dönülür.
        /// </summary>
#if UNITY_EDITOR
        [UnityEditor.InitializeOnLoadMethod]
        private static void RestoreWhenPlayModeEnds()
        {
            UnityEditor.EditorApplication.playModeStateChanged += change =>
            {
                if (change == UnityEditor.PlayModeStateChange.ExitingPlayMode) RestoreInputSettings();
            };
        }
#endif

        /// <summary>
        /// Editor'de fare ve klavye olayları varsayılan olarak yalnızca Game penceresi odaktayken oyuna gider;
        /// odakta değilken Editor'e gider ve oyunda hiç görünmez. Bot, uzaktan yönetilen odakta olmayan bir
        /// Editor'de çalıştığı için test süresince iki Editor ayarı değiştirilir: tüm girdi her zaman oyuna
        /// gitsin ve odak yok sayılsın (yoksa arayüz, bırakma anındaki tıklamayı odak kaybı sanıp atlar).
        /// Ayarların oyunda (telefonda) karşılığı yoktur; test bitince RestoreInputSettings geri alır.
        /// </summary>
        public static void RouteInputToGameWhileUnfocused()
        {
#if UNITY_EDITOR
            if (_settingsChanged) return;   // Zaten açık: ilk halini tekrar yazma, yoksa geri alınamaz.
            var settings = InputSystem.settings;
            _savedBackgroundBehavior = settings.backgroundBehavior;
            _savedEditorBehavior = settings.editorInputBehaviorInPlayMode;
            settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            _settingsChanged = true;
            var mouse = Mouse.current;
            if (mouse != null && !mouse.enabled) InputSystem.EnableDevice(mouse);
#endif
        }

        public static void RestoreInputSettings()
        {
#if UNITY_EDITOR
            if (!_settingsChanged) return;
            var settings = InputSystem.settings;
            settings.backgroundBehavior = _savedBackgroundBehavior;
            settings.editorInputBehaviorInPlayMode = _savedEditorBehavior;
            _settingsChanged = false;
#endif
        }

        /// <summary>Overlay Canvas'taki bir arayüz parçasının ekran koordinatındaki merkezi.</summary>
        public static Vector2 Center(RectTransform rect)
        {
            var corners = new Vector3[4];
            rect.GetWorldCorners(corners);
            var world = (corners[0] + corners[2]) * 0.5f;
            return RectTransformUtility.WorldToScreenPoint(null, world);
        }

        /// <summary>
        /// Arayüz parçasının, üstünde başka bir arayüz olmayan bir noktası. Başlangıç merkezdir; orası başka
        /// bir parçayla örtüşüyorsa yukarı doğru aranır. (Run sahnesinde iksir düğmesi üçüncü kartın merkezine
        /// denk gelir: oraya dokununca kart değil iksir düğmesi basılır.)
        /// </summary>
        public static Vector2 TapPoint(RectTransform rect)
        {
            var center = Center(rect);
            if (IsFree(center, rect)) return center;

            var corners = new Vector3[4];
            rect.GetWorldCorners(corners);
            var top = RectTransformUtility.WorldToScreenPoint(null, corners[1]);
            for (var step = 1; step <= 6; step++)
            {
                var candidate = new Vector2(center.x, Mathf.Lerp(center.y, top.y, step / 6f));
                if (IsFree(candidate, rect)) return candidate;
            }
            return center;
        }

        /// <summary>Noktadaki en üst arayüz öğesi, verilen parçanın kendisi mi (ya da alt öğelerinden biri mi)?</summary>
        private static bool IsFree(Vector2 point, RectTransform rect)
        {
            var eventSystem = EventSystem.current;
            if (eventSystem == null) return true;
            var data = new PointerEventData(eventSystem) { position = point };
            var hits = new System.Collections.Generic.List<RaycastResult>();
            eventSystem.RaycastAll(data, hits);
            if (hits.Count == 0) return false;
            var first = hits[0].gameObject.transform;
            return first == rect || first.IsChildOf(rect);
        }

        /// <summary>Kısa bir dokunuş: bas, iki kare tut (tıpkı bir parmak gibi), bırak.</summary>
        public static IEnumerator Tap(Vector2 position)
        {
            var mouse = Mouse.current;
            if (mouse == null) throw new System.InvalidOperationException("Fare aygıtı yok; dokunma enjekte edilemez.");

            for (var frame = 0; frame < HoldFrames; frame++)
            {
                InputSystem.QueueStateEvent(mouse, new MouseState { position = position, buttons = LeftButton });
                yield return null;
            }
            InputSystem.QueueStateEvent(mouse, new MouseState { position = position, buttons = 0 });
            yield return null;
        }

        /// <summary>Yatay kaydırma: bas, üç karede hedefe kay, bırak.</summary>
        public static IEnumerator Swipe(Vector2 from, Vector2 to)
        {
            var mouse = Mouse.current;
            if (mouse == null) throw new System.InvalidOperationException("Fare aygıtı yok; kaydırma enjekte edilemez.");

            InputSystem.QueueStateEvent(mouse, new MouseState { position = from, buttons = LeftButton });
            yield return null;
            for (var step = 1; step <= 3; step++)
            {
                InputSystem.QueueStateEvent(mouse, new MouseState { position = Vector2.Lerp(from, to, step / 3f), buttons = LeftButton });
                yield return null;
            }
            InputSystem.QueueStateEvent(mouse, new MouseState { position = to, buttons = 0 });
            yield return null;
        }

        /// <summary>Ekrandaki nokta arayüzün üstünde mi (oyun da aynı sorguyu yapar).</summary>
        public static bool IsOverUi(Vector2 position)
        {
            var eventSystem = EventSystem.current;
            if (eventSystem == null) return false;
            var data = new PointerEventData(eventSystem) { position = position };
            var hits = new System.Collections.Generic.List<RaycastResult>();
            eventSystem.RaycastAll(data, hits);
            return hits.Count > 0;
        }

        /// <summary>Yolu verilen arayüz parçası görünür ve basılabilir mi?</summary>
        public static RectTransform Find(string path)
        {
            var go = GameObject.Find(path);
            if (go == null || !go.activeInHierarchy) return null;
            var rect = go.transform as RectTransform;
            if (rect == null) return null;
            var button = go.GetComponent<UnityEngine.UI.Button>();
            return button != null && !button.interactable ? null : rect;
        }

        /// <summary>Bir nesnenin altında adıyla arar (çalışırken üretilen düğmeler için).</summary>
        public static RectTransform FindDeep(string rootPath, string name)
        {
            var root = GameObject.Find(rootPath);
            if (root == null) return null;
            var found = FindDeep(root.transform, name);
            if (found == null) return null;
            var go = found.gameObject;
            if (!go.activeInHierarchy) return null;
            var button = go.GetComponent<UnityEngine.UI.Button>();
            return button != null && !button.interactable ? null : (RectTransform)found;
        }

        private static Transform FindDeep(Transform parent, string name)
        {
            foreach (Transform child in parent)
            {
                if (child.name == name) return child;
                var nested = FindDeep(child, name);
                if (nested != null) return nested;
            }
            return null;
        }
    }
}
