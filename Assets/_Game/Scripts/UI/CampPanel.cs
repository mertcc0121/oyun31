using LastLantern.Core.Run;
using LastLantern.Events;
using UnityEngine;
using UnityEngine.UI;

namespace LastLantern.UI
{
    /// <summary>
    /// Kamp ekranı: kampta açılır ("HP doldu", sıradaki durak). "Boss'a hazırım" düğmesi odayı
    /// bitirir (BossReadyRequested); HP akması oyuncu beklerken durur.
    /// </summary>
    public sealed class CampPanel : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private Button readyButton;

        private void Awake()
        {
            panel.SetActive(false);
            readyButton.onClick.AddListener(OnReadyClicked);
        }

        private void OnDestroy()
        {
            readyButton.onClick.RemoveListener(OnReadyClicked);
        }

        private void OnEnable()
        {
            EventBus.Subscribe<RoomEntered>(OnRoomEntered);
            EventBus.Subscribe<RoomCompleted>(OnRoomCompleted);
            EventBus.Subscribe<RunEnded>(OnRunEnded);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<RoomEntered>(OnRoomEntered);
            EventBus.Unsubscribe<RoomCompleted>(OnRoomCompleted);
            EventBus.Unsubscribe<RunEnded>(OnRunEnded);
        }

        private void OnRoomEntered(RoomEntered evt)
        {
            if (evt.Kind == RoomKind.Camp) panel.SetActive(true);
        }

        private void OnRoomCompleted(RoomCompleted evt)
        {
            panel.SetActive(false);
        }

        private void OnRunEnded(RunEnded evt)
        {
            panel.SetActive(false);
        }

        private void OnReadyClicked()
        {
            panel.SetActive(false);
            EventBus.Publish(new BossReadyRequested());
        }
    }
}
