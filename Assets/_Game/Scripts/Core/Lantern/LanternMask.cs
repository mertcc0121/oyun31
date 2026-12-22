using LastLantern.Events;
using LastLantern.Visual;
using UnityEngine;

namespace LastLantern.Core.Lantern
{
    /// <summary>
    /// Fener ışığı: ekranı kaplayan karartma maskesindeki açık daire. HP'ye göre daralır (GDD bölüm 6),
    /// boss'un 3. fazında geçici olarak kısılır (LanternScaleChanged). Hasar alınca ekran kenarı kırmızı yanıp
    /// söner; aynı çizimde yapılır. Yalnızca görseldir.
    /// </summary>
    [RequireComponent(typeof(MeshRenderer))]
    public sealed class LanternMask : MonoBehaviour
    {
        private static readonly int DarkColorId = Shader.PropertyToID("_DarkColor");
        private static readonly int WarmColorId = Shader.PropertyToID("_WarmColor");
        private static readonly int CenterId = Shader.PropertyToID("_Center");
        private static readonly int RadiusId = Shader.PropertyToID("_Radius");
        private static readonly int SoftnessId = Shader.PropertyToID("_Softness");
        private static readonly int StepsId = Shader.PropertyToID("_Steps");
        private static readonly int AspectId = Shader.PropertyToID("_Aspect");
        private static readonly int HurtColorId = Shader.PropertyToID("_HurtColor");
        private static readonly int HurtWidthId = Shader.PropertyToID("_HurtWidth");

        [SerializeField] private LanternConfig lanternConfig;
        [SerializeField] private Camera eyeCamera;

        private Material _material;
        private float _hurt;
        private float _healthFraction = 1f;
        private float _scale = 1f;

        /// <summary>Yarıçapın tam yarıçapa oranı (yumuşatılmış; titreme ve sallanma hariç).</summary>
        public float Fraction { get; private set; } = 1f;

        public float TargetFraction => _healthFraction * _scale;

        /// <summary>Hasar vinyetinin şiddeti: vuruş anında 1, hurtSeconds içinde 0.</summary>
        public float Hurt => _hurt / lanternConfig.hurtSeconds;

        /// <summary>Düşük HP titremesi (0–1); 0'da fener sönüktür.</summary>
        public float Brightness { get; set; } = 1f;

        /// <summary>Yürüme sallanmasının yarıçap çarpanı.</summary>
        public float Sway { get; set; } = 1f;

        private void Awake()
        {
            var mask = GetComponent<MeshRenderer>();
            mask.sortingOrder = DrawOrder.LanternMask;
            _material = mask.material;   // bu sahneye özel kopya; asset değişmez
            _material.SetColor(DarkColorId, lanternConfig.darkColor);
            _material.SetColor(WarmColorId, lanternConfig.warmColor);
            _material.SetVector(CenterId, lanternConfig.center);
            _material.SetFloat(SoftnessId, lanternConfig.softness);
            _material.SetFloat(StepsId, lanternConfig.steps);
            _material.SetFloat(HurtWidthId, lanternConfig.hurtWidth);
        }

        private void OnDestroy()
        {
            Destroy(_material);
        }

        private void OnEnable()
        {
            EventBus.Subscribe<HeroHealthChanged>(OnHealthChanged);
            EventBus.Subscribe<LanternScaleChanged>(OnScaleChanged);
            EventBus.Subscribe<HeroDamaged>(OnHeroDamaged);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<HeroHealthChanged>(OnHealthChanged);
            EventBus.Unsubscribe<LanternScaleChanged>(OnScaleChanged);
            EventBus.Unsubscribe<HeroDamaged>(OnHeroDamaged);
        }

        private void LateUpdate()
        {
            Tick(Time.deltaTime);
            _material.SetFloat(RadiusId, lanternConfig.fullRadius * Fraction * Brightness * Sway);
            _material.SetFloat(AspectId, eyeCamera.aspect);
            var hurt = lanternConfig.hurtColor;
            hurt.a *= Hurt;
            _material.SetColor(HurtColorId, hurt);
            // Düzlem ekranı tam kaplar.
            var area = ViewFit.SizeAt(eyeCamera, transform.localPosition.z);
            transform.localScale = new Vector3(area.x, area.y, 1f);
        }

        internal void Tick(float deltaTime)
        {
            Fraction = Mathf.MoveTowards(Fraction, TargetFraction, lanternConfig.radiusChangeSpeed * deltaTime);
            _hurt = Mathf.Max(0f, _hurt - deltaTime);
        }

        internal void OnHeroDamaged(HeroDamaged evt)
        {
            _hurt = lanternConfig.hurtSeconds;
        }

        internal void OnHealthChanged(HeroHealthChanged evt)
        {
            _healthFraction = LanternRadius.Fraction(evt.Normalized, lanternConfig);
        }

        internal void OnScaleChanged(LanternScaleChanged evt)
        {
            _scale = Mathf.Clamp(evt.Scale, 0.05f, 1f);
        }
    }
}
