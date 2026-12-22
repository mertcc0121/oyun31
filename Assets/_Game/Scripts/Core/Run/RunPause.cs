using LastLantern.Events;
using UnityEngine;

namespace LastLantern.Core.Run
{
    /// <summary>
    /// Seferi duraklatır: Time.timeScale 0 olur; HP akması, düşmanlar ve bütün sayaçlar Time.deltaTime ile
    /// işlediği için birlikte durur. Uygulama arka plana alınınca kendiliğinden duraklatır ve kayıt ister
    /// (RunCheckpointRequested); geri dönünce oyuncu "Devam"a basana kadar duraklamış kalır.
    /// Sefer bitince duraklama kalkar ve bir daha açılmaz.
    /// </summary>
    public sealed class RunPause : MonoBehaviour
    {
        private bool _inBackground;
        private bool _ended;

        public bool IsPaused { get; private set; }

        private void OnEnable()
        {
            EventBus.Subscribe<RunPauseRequested>(OnPauseRequested);
            EventBus.Subscribe<RunEnded>(OnRunEnded);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<RunPauseRequested>(OnPauseRequested);
            EventBus.Unsubscribe<RunEnded>(OnRunEnded);
            // Sahne duraklamışken kapanırsa sonraki sahne donuk açılmasın.
            if (IsPaused) Time.timeScale = 1f;
        }

        internal void OnPauseRequested(RunPauseRequested evt)
        {
            if (!_ended) SetPaused(evt.Paused);
        }

        internal void OnRunEnded(RunEnded evt)
        {
            _ended = true;
            SetPaused(false);
        }

        private void OnApplicationPause(bool paused)
        {
            SetInBackground(paused);
        }

        private void OnApplicationFocus(bool focused)
        {
            // Telefonda runInBackground kapalıdır. Açıksa (Editor'de testler ve araçlar) odak kaybı oyunu durdurmaz.
            if (!focused && Application.runInBackground) return;
            SetInBackground(!focused);
        }

        private void OnApplicationQuit()
        {
            if (!_ended) EventBus.Publish(new RunCheckpointRequested());
        }

        /// <summary>
        /// Android arka plana geçerken hem odak kaybını hem duraklatmayı bildirir; kayıt bir kez istenir.
        /// Android uygulamayı sonradan haber vermeden kapatabildiği için kayıt burada alınır.
        /// </summary>
        internal void SetInBackground(bool inBackground)
        {
            if (inBackground == _inBackground) return;
            _inBackground = inBackground;
            if (!inBackground || _ended) return;

            SetPaused(true);
            EventBus.Publish(new RunCheckpointRequested());
        }

        private void SetPaused(bool paused)
        {
            if (paused == IsPaused) return;
            IsPaused = paused;
            Time.timeScale = paused ? 0f : 1f;
            EventBus.Publish(new RunPauseChanged(paused));
        }
    }
}
