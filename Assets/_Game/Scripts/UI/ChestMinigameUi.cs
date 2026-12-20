using LastLantern.Core.Rooms;
using LastLantern.Events;
using TMPro;
using UnityEngine;

namespace LastLantern.UI
{
    /// <summary>
    /// Sandık mini oyununun çubuğu: yeşil ve mükemmel bölgeler, gidip gelen ibre, sonuç yazısı.
    /// Bölgeler ve ibre, çubuğun genişliği içinde anchor'larla konumlanır (0–1).
    /// </summary>
    public sealed class ChestMinigameUi : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private RectTransform greenZone;
        [SerializeField] private RectTransform perfectZone;
        [SerializeField] private RectTransform needle;
        [SerializeField] private TMP_Text label;

        private void Awake()
        {
            panel.SetActive(false);
        }

        private void OnEnable()
        {
            EventBus.Subscribe<ChestStarted>(OnStarted);
            EventBus.Subscribe<ChestNeedleMoved>(OnNeedleMoved);
            EventBus.Subscribe<ChestResolved>(OnResolved);
            EventBus.Subscribe<RoomCompleted>(OnRoomCompleted);
            EventBus.Subscribe<RunEnded>(OnRunEnded);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<ChestStarted>(OnStarted);
            EventBus.Unsubscribe<ChestNeedleMoved>(OnNeedleMoved);
            EventBus.Unsubscribe<ChestResolved>(OnResolved);
            EventBus.Unsubscribe<RoomCompleted>(OnRoomCompleted);
            EventBus.Unsubscribe<RunEnded>(OnRunEnded);
        }

        private void OnStarted(ChestStarted evt)
        {
            Span(greenZone, evt.ZoneCenter, evt.GreenWidth);
            Span(perfectZone, evt.ZoneCenter, evt.PerfectWidth);
            label.SetText("Sandık: ibre yeşildeyken dokun");
            panel.SetActive(true);
        }

        private void OnNeedleMoved(ChestNeedleMoved evt)
        {
            needle.anchorMin = new Vector2(evt.Position, 0f);
            needle.anchorMax = new Vector2(evt.Position, 1f);
        }

        private void OnResolved(ChestResolved evt)
        {
            label.SetText(Describe(evt));
        }

        private void OnRoomCompleted(RoomCompleted evt)
        {
            panel.SetActive(false);
        }

        private void OnRunEnded(RunEnded evt)
        {
            panel.SetActive(false);
        }

        public static string Describe(ChestResolved evt)
        {
            var head = evt.Result == ChestResult.Perfect ? "Mükemmel!" : evt.Result == ChestResult.Hit ? "Açıldı!" : "Iska";
            if (evt.Amount <= 0) return head + "\nödül yok";
            var what = evt.Kind == ChestRewardKind.Gold ? "gold" : evt.Kind == ChestRewardKind.Ore ? "ore" : "iksir";
            return $"{head}\n+{evt.Amount} {what}";
        }

        private static void Span(RectTransform rect, float center, float width)
        {
            rect.anchorMin = new Vector2(Mathf.Clamp01(center - width * 0.5f), 0f);
            rect.anchorMax = new Vector2(Mathf.Clamp01(center + width * 0.5f), 1f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }
}
