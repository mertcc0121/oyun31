using LastLantern.Events;
using UnityEngine;

namespace LastLantern.UI
{
    /// <summary>
    /// Köz'deki ekranlardan biri: kendi ekranı istendiğinde panelini gösterir, diğerleri istendiğinde gizler.
    /// Bileşen, hep aktif olan bir nesnede durur (Canvas); panel ayrı bir nesnedir. Aksi halde panel
    /// gizlenirken bu bileşen de dinlemeyi bırakırdı.
    /// </summary>
    public sealed class MenuScreen : MonoBehaviour
    {
        [SerializeField] private AppScreen screen;
        [SerializeField] private GameObject panel;

        private void Awake()
        {
            panel.SetActive(screen == AppScreen.Hub);
        }

        private void OnEnable()
        {
            EventBus.Subscribe<ScreenRequested>(OnScreenRequested);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<ScreenRequested>(OnScreenRequested);
        }

        private void OnScreenRequested(ScreenRequested evt)
        {
            panel.SetActive(evt.Screen == screen);
        }
    }
}
