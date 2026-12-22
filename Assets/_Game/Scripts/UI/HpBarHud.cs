using LastLantern.Events;
using TMPro;
using UnityEngine;

namespace LastLantern.UI
{
    /// <summary>Ekranın üstündeki ince HP barı, sayısı ve alınan son hasar.</summary>
    public sealed class HpBarHud : MonoBehaviour
    {
        [Tooltip("Sol kenara sabitlenmiş dolgu; genişliği anchorMax.x ile değişir.")]
        [SerializeField] private RectTransform fill;

        [SerializeField] private TMP_Text valueLabel;

        [Header("Alınan hasar")]
        [SerializeField] private TMP_Text damageLabel;
        [SerializeField] private FeedbackConfig feedback;

        private int _shownValue = -1;
        private float _damageRemaining;

        private void Awake()
        {
            damageLabel.gameObject.SetActive(false);
        }

        private void OnEnable()
        {
            EventBus.Subscribe<HeroHealthChanged>(OnHealthChanged);
            EventBus.Subscribe<HeroDamaged>(OnDamaged);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<HeroHealthChanged>(OnHealthChanged);
            EventBus.Unsubscribe<HeroDamaged>(OnDamaged);
        }

        private void Update()
        {
            if (_damageRemaining <= 0f) return;
            _damageRemaining -= Time.deltaTime;
            if (_damageRemaining <= 0f)
            {
                damageLabel.gameObject.SetActive(false);
                return;
            }
            var color = feedback.heroDamageColor;
            color.a *= Mathf.Clamp01(_damageRemaining / feedback.numberLifetime);
            damageLabel.color = color;
        }

        private void OnDamaged(HeroDamaged evt)
        {
            // Üst üste gelen vuruşta son vuruş görünür.
            damageLabel.SetText("-{0}", Mathf.Max(1, Mathf.RoundToInt(evt.Amount)));
            damageLabel.color = feedback.heroDamageColor;
            damageLabel.gameObject.SetActive(true);
            _damageRemaining = feedback.numberLifetime;
        }

        private void OnHealthChanged(HeroHealthChanged evt)
        {
            var anchorMax = fill.anchorMax;
            anchorMax.x = Mathf.Clamp01(evt.Normalized);
            fill.anchorMax = anchorMax;

            var value = Mathf.CeilToInt(evt.Current);
            if (value == _shownValue) return;

            _shownValue = value;
            valueLabel.SetText("HP {0}", value);
        }
    }
}
