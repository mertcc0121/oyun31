using System.Collections.Generic;
using LastLantern.Combat.Boss;
using LastLantern.Events;
using LastLantern.Visual;
using TMPro;
using UnityEngine;

namespace LastLantern.UI
{
    /// <summary>Vurulan düşmanın üstünden yukarı uçan hasar sayıları. Nesneler havuzdan gelir.</summary>
    public sealed class DamageNumbers : MonoBehaviour
    {
        [SerializeField] private FeedbackConfig config;
        [SerializeField] private Camera viewCamera;

        [Tooltip("Boss HUD'unun koyu zemini: boss'un hasar sayıları bunun üst kenarının üstünde başlar.")]
        [SerializeField] private RectTransform bossHudArea;

        private struct Number
        {
            public TextMeshPro Text;
            public float Age;
            public float Scale;
            public bool Active;
        }

        private readonly Vector3[] _corners = new Vector3[4];
        private readonly Dictionary<int, Transform> _enemies = new Dictionary<int, Transform>();
        private Number[] _pool;
        private int _next;

        private void Awake()
        {
            _pool = new Number[config.numberPoolSize];
            for (var i = 0; i < _pool.Length; i++)
            {
                var go = new GameObject($"DamageNumber_{i}");
                go.transform.SetParent(transform, false);
                var text = go.AddComponent<TextMeshPro>();
                text.fontSize = config.numberFontSize;
                text.alignment = TextAlignmentOptions.Center;
                text.color = config.numberColor;
                text.sortingOrder = DrawOrder.Numbers;
                go.SetActive(false);
                _pool[i] = new Number { Text = text };
            }
        }

        private void OnEnable()
        {
            EventBus.Subscribe<EnemySpawned>(OnEnemySpawned);
            EventBus.Subscribe<EnemyRemoved>(OnEnemyRemoved);
            EventBus.Subscribe<EnemyDamaged>(OnEnemyDamaged);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<EnemySpawned>(OnEnemySpawned);
            EventBus.Unsubscribe<EnemyRemoved>(OnEnemyRemoved);
            EventBus.Unsubscribe<EnemyDamaged>(OnEnemyDamaged);
        }

        private void LateUpdate()
        {
            var rotation = viewCamera != null ? viewCamera.transform.rotation : Quaternion.identity;
            var delta = Time.deltaTime;

            for (var i = 0; i < _pool.Length; i++)
            {
                if (!_pool[i].Active) continue;

                _pool[i].Age += delta;
                var text = _pool[i].Text;
                if (_pool[i].Age >= config.numberLifetime)
                {
                    _pool[i].Active = false;
                    text.gameObject.SetActive(false);
                    continue;
                }

                text.transform.position += Vector3.up * (config.numberRiseSpeed * _pool[i].Scale * delta);
                text.transform.rotation = rotation;
                var color = text.color;
                color.a = 1f - _pool[i].Age / config.numberLifetime;
                text.color = color;
            }
        }

        private void OnEnemyDamaged(EnemyDamaged evt)
        {
            if (!_enemies.TryGetValue(evt.Id, out var enemy) || enemy == null) return;

            ref var number = ref _pool[_next];
            _next = (_next + 1) % _pool.Length;

            number.Active = true;
            number.Age = 0f;
            number.Text.gameObject.SetActive(true);
            number.Text.color = config.numberColor;
            number.Text.SetText("{0}", Mathf.RoundToInt(evt.Amount));
            var halfHeight = enemy.TryGetComponent<BoxCollider>(out var box) ? box.size.y * 0.5f : 0f;
            var start = enemy.position + Vector3.up * (halfHeight + config.numberStartHeight);
            number.Scale = 1f;
            if (evt.Id == BossEnemy.Id) start = AboveBossHud(start, out number.Scale);
            number.Text.transform.position = start;
            number.Text.transform.localScale = Vector3.one * number.Scale;
        }

        /// <summary>Boss HUD'u açıkken sayıyı boss adının ve can barının üstüne taşır.</summary>
        private Vector3 AboveBossHud(Vector3 start, out float scale)
        {
            scale = 1f;
            if (viewCamera == null || bossHudArea == null || !bossHudArea.gameObject.activeInHierarchy) return start;

            // Canvas "Screen Space - Overlay": köşeler doğrudan ekran pikselidir (1: sol üst).
            bossHudArea.GetWorldCorners(_corners);
            var above = DamageNumberPlacement.AboveScreenLine(viewCamera, start, _corners[1].y, config.bossNumberGap);
            return DamageNumberPlacement.Closer(viewCamera, above, config.bossNumberDepth, out scale);
        }

        private void OnEnemySpawned(EnemySpawned evt)
        {
            _enemies[evt.Id] = evt.Transform;
        }

        private void OnEnemyRemoved(EnemyRemoved evt)
        {
            _enemies.Remove(evt.Id);
        }
    }
}
