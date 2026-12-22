using UnityEngine;

namespace LastLantern.Visual
{
    /// <summary>Arka planın önünde kayan sis: kodla üretilen doku, tek düzlemde iki hızda (parallax).</summary>
    [RequireComponent(typeof(MeshRenderer))]
    public sealed class FogLayer : MonoBehaviour
    {
        private static readonly int FogTexId = Shader.PropertyToID("_FogTex");
        private static readonly int ColorId = Shader.PropertyToID("_Color");
        private static readonly int DensityId = Shader.PropertyToID("_Density");
        private static readonly int OffsetId = Shader.PropertyToID("_Offset");
        private static readonly int TilingId = Shader.PropertyToID("_Tiling");
        private static readonly int BandId = Shader.PropertyToID("_Band");

        [SerializeField] private RoomVisualConfig config;

        private Material _material;
        private Texture2D _texture;
        private Vector2 _offset;

        /// <summary>Sis yoğunluğu (0–1).</summary>
        public float Density { get; set; }

        public float SpeedScale { get; set; } = 1f;

        private void Awake()
        {
            _texture = FogTexture.Create(config);
            var fog = GetComponent<MeshRenderer>();
            fog.sortingOrder = DrawOrder.Fog;
            _material = fog.material;   // bu sahneye özel kopya; asset değişmez
            _material.SetTexture(FogTexId, _texture);
            _material.SetVector(TilingId, config.fogTiling);
            _material.SetVector(BandId, config.fogBand);
            Density = config.fogDensity;
        }

        private void OnDestroy()
        {
            Destroy(_material);
            Destroy(_texture);
        }

        private void LateUpdate()
        {
            _offset += config.fogDrift * (SpeedScale * Time.deltaTime);
            var far = _offset * config.fogParallax;
            _material.SetVector(OffsetId, new Vector4(_offset.x, _offset.y, far.x, far.y));
            _material.SetFloat(DensityId, Density);
            var swap = Mathf.InverseLerp(config.fogDensity, config.fogSwapDensity, Density);
            _material.SetColor(ColorId, Color.Lerp(config.fogColor, config.fogSwapColor, swap));
        }
    }
}
