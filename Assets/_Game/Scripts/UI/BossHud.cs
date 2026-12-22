using LastLantern.Combat.Boss;
using LastLantern.Events;
using TMPro;
using UnityEngine;

namespace LastLantern.UI
{
    /// <summary>
    /// Boss savaşı HUD'u: ekranın üstünde boss adı, can barı ve faz; dalga telegraph'ı sırasında
    /// yanıp sönen "kaydır" uyarısı. Boss öldüğünde ya da oda bitince kapanır.
    /// </summary>
    public sealed class BossHud : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private TMP_Text nameLabel;
        [SerializeField] private RectTransform fill;
        [SerializeField] private TMP_Text phaseLabel;
        [SerializeField] private TMP_Text warningLabel;

        private float _health;
        private float _maxHealth = 1f;
        private bool _warning;
        private Color _warningColor;

        private void Awake()
        {
            panel.SetActive(false);
            warningLabel.gameObject.SetActive(false);
            _warningColor = warningLabel.color;
        }

        private void OnEnable()
        {
            EventBus.Subscribe<BossStarted>(OnBossStarted);
            EventBus.Subscribe<EnemyDamaged>(OnEnemyDamaged);
            EventBus.Subscribe<BossPhaseChanged>(OnBossPhaseChanged);
            EventBus.Subscribe<BossWaveTelegraphStarted>(OnWaveTelegraphStarted);
            EventBus.Subscribe<BossWaveReleased>(OnWaveReleased);
            EventBus.Subscribe<RoomCompleted>(OnRoomCompleted);
            EventBus.Subscribe<RunEnded>(OnRunEnded);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<BossStarted>(OnBossStarted);
            EventBus.Unsubscribe<EnemyDamaged>(OnEnemyDamaged);
            EventBus.Unsubscribe<BossPhaseChanged>(OnBossPhaseChanged);
            EventBus.Unsubscribe<BossWaveTelegraphStarted>(OnWaveTelegraphStarted);
            EventBus.Unsubscribe<BossWaveReleased>(OnWaveReleased);
            EventBus.Unsubscribe<RoomCompleted>(OnRoomCompleted);
            EventBus.Unsubscribe<RunEnded>(OnRunEnded);
        }

        private void Update()
        {
            if (!_warning) return;
            var color = _warningColor;
            color.a = 0.55f + 0.45f * Mathf.Sin(Time.time * 16f);
            warningLabel.color = color;
        }

        private void OnBossStarted(BossStarted evt)
        {
            _maxHealth = Mathf.Max(1f, evt.MaxHealth);
            _health = _maxHealth;
            nameLabel.SetText(evt.Name);
            ShowPhase(1);
            SetFraction(1f);
            HideWarning();
            panel.SetActive(true);
        }

        private void OnEnemyDamaged(EnemyDamaged evt)
        {
            if (evt.Id != BossEnemy.Id) return;
            _health = Mathf.Max(0f, _health - evt.Amount);
            SetFraction(_health / _maxHealth);
        }

        private void OnBossPhaseChanged(BossPhaseChanged evt)
        {
            ShowPhase(evt.Phase);
        }

        private void OnWaveTelegraphStarted(BossWaveTelegraphStarted evt)
        {
            _warning = true;
            warningLabel.color = _warningColor;
            warningLabel.gameObject.SetActive(true);
        }

        private void OnWaveReleased(BossWaveReleased evt)
        {
            HideWarning();
        }

        private void OnRoomCompleted(RoomCompleted evt)
        {
            HideWarning();
            panel.SetActive(false);
        }

        private void OnRunEnded(RunEnded evt)
        {
            HideWarning();
            panel.SetActive(false);
        }

        private void ShowPhase(int phase)
        {
            phaseLabel.SetText(phase >= 3 ? "Faz 3 · öfkeli" : "Faz " + phase);
        }

        private void SetFraction(float fraction)
        {
            var anchorMax = fill.anchorMax;
            anchorMax.x = Mathf.Clamp01(fraction);
            fill.anchorMax = anchorMax;
        }

        private void HideWarning()
        {
            _warning = false;
            warningLabel.gameObject.SetActive(false);
        }
    }
}
