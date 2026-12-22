using LastLantern.Core.Lantern;
using LastLantern.Events;
using UnityEngine;

namespace LastLantern.Visual
{
    /// <summary>
    /// Yürürken eli, feneri, ekranı ve fener ışığını birlikte sallar; dururken el nefes alır.
    /// Kamera yerinde kalır (dokunma ışını etkilenmesin), arka planın kökü oynar.
    /// </summary>
    public sealed class ViewMotion : MonoBehaviour
    {
        [SerializeField] private WalkFeelConfig config;
        [SerializeField] private RoomVisualConfig rooms;
        [SerializeField] private Camera eyeCamera;

        [Tooltip("Arka plan ve sisin ortak kökü.")]
        [SerializeField] private Transform backdropRoot;

        [SerializeField] private SpriteRenderer hand;
        [SerializeField] private LanternMask lantern;

        private WalkFeelModel _model;

        private void Awake()
        {
            _model = new WalkFeelModel(config);
            hand.sortingOrder = DrawOrder.Hand;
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
            _model.Tick(Time.deltaTime);
            backdropRoot.localPosition = Vector3.up * (_model.Screen * ViewFit.SizeAt(eyeCamera, rooms.distance).y);
            lantern.Sway = _model.Light;

            var depth = hand.transform.localPosition.z;
            var area = ViewFit.SizeAt(eyeCamera, depth);
            var bounds = hand.sprite.bounds;
            var scale = config.handHeight * area.y / bounds.size.y;
            hand.transform.localScale = new Vector3(scale, scale, 1f);
            // Sprite'ın sağ alt köşesi ekranın sağ alt köşesinin biraz dışında durur.
            var corner = new Vector2(area.x * 0.5f, -area.y * 0.5f)
                         + (_model.Hand + new Vector2(config.handOverscan.x, -config.handOverscan.y)) * area.y;
            hand.transform.localPosition = new Vector3(corner.x - bounds.max.x * scale, corner.y - bounds.min.y * scale, depth);
        }

        private void OnWalkRequested(WalkRequested evt) => _model.Walking = true;
        private void OnWalkFinished(WalkFinished evt) => _model.Walking = false;
        private void OnHeroDied(HeroDied evt) => _model.Walking = false;
    }
}
