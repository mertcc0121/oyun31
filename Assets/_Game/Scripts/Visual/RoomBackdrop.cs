using LastLantern.Core.Movement;
using LastLantern.Core.Run;
using LastLantern.Events;
using UnityEngine;

namespace LastLantern.Visual
{
    /// <summary>
    /// Odanın 2D arka planı. Yürüyüş başlayınca görüntü büyüyerek yaklaşır, sis yoğunlaşır; sis en yoğunken
    /// yeni odanın arka planı gelir ve varışa kadar yaklaşmaya devam eder.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class RoomBackdrop : MonoBehaviour
    {
        [SerializeField] private RoomVisualConfig config;
        [SerializeField] private MovementConfig movement;
        [SerializeField] private Camera eyeCamera;
        [SerializeField] private FogLayer fog;

        private SpriteRenderer _renderer;
        private RoomKind _next;
        private float _elapsed;
        private float _zoom = 1f;
        private float _startZoom = 1f;
        private bool _walking;

        /// <summary>Şu an görünen arka planın odası.</summary>
        public RoomKind Shown { get; private set; }

        private float WalkSeconds => movement.walkInDistance / movement.walkSpeed;

        private void Awake()
        {
            _renderer = GetComponent<SpriteRenderer>();
            _renderer.sortingOrder = DrawOrder.Backdrop;
            Show(RoomKind.Combat);
        }

        private void OnEnable()
        {
            EventBus.Subscribe<WalkRequested>(OnWalkRequested);
            EventBus.Subscribe<WalkFinished>(OnWalkFinished);
            EventBus.Subscribe<HeroDied>(OnHeroDied);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<WalkRequested>(OnWalkRequested);
            EventBus.Unsubscribe<WalkFinished>(OnWalkFinished);
            EventBus.Unsubscribe<HeroDied>(OnHeroDied);
        }

        private void LateUpdate()
        {
            if (_walking) Walk(Time.deltaTime);
            Fit();
        }

        private void Walk(float deltaTime)
        {
            _elapsed += deltaTime;
            var t = Mathf.Clamp01(_elapsed / WalkSeconds);
            var swap = config.swapAt;
            if (t < swap)
            {
                var leaving = t / swap;
                _zoom = _startZoom * Mathf.Lerp(1f, config.walkZoom, leaving * leaving);
                fog.Density = Mathf.Lerp(config.fogDensity, config.fogSwapDensity, leaving);
                return;
            }

            if (Shown != _next) Show(_next);
            var arriving = (t - swap) / (1f - swap);
            _zoom = Mathf.Lerp(1f, config.walkZoom, 1f - (1f - arriving) * (1f - arriving));
            fog.Density = Mathf.Lerp(config.fogSwapDensity, config.fogDensity, arriving);
        }

        private void OnWalkRequested(WalkRequested evt)
        {
            _next = evt.Kind;
            _elapsed = 0f;
            _startZoom = _zoom;
            _walking = true;
            fog.SpeedScale = config.fogWalkBoost;
        }

        private void OnWalkFinished(WalkFinished evt)
        {
            if (!_walking) return;
            Stop();
            if (Shown != _next) Show(_next);
            _zoom = config.walkZoom;
            fog.Density = config.fogDensity;
        }

        private void OnHeroDied(HeroDied evt)
        {
            Stop();
        }

        private void Stop()
        {
            _walking = false;
            fog.SpeedScale = 1f;
        }

        private void Show(RoomKind kind)
        {
            Shown = kind;
            var sprite = config.BackgroundOf(kind);
            _renderer.sprite = sprite != null ? sprite : WorldSprite.Placeholder;
            _renderer.color = sprite != null ? Color.white : config.placeholderColor;
        }

        /// <summary>Arka plan her en-boy oranında ekranı kaplar; büyürken odak noktası yerinde kalır.</summary>
        private void Fit()
        {
            var area = ViewFit.SizeAt(eyeCamera, config.distance);
            var content = _renderer.sprite.bounds;
            var scale = ViewFit.Cover(content.size, area) * config.coverMargin * _zoom;
            transform.localScale = new Vector3(scale, scale, 1f);
            var focus = -config.zoomFocus * area.y * (_zoom - 1f);
            transform.localPosition = new Vector3(-content.center.x * scale, focus - content.center.y * scale, config.distance);
        }
    }
}
