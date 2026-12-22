using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace LastLantern.Visual
{
    /// <summary>
    /// Sahnede kameraya bakan sprite (düşman, kaya, sandık). Sprite yoksa aynı boyda düz renkli bir kutu çizer.
    /// Renk, parlama ve saydamlık malzeme bloğuyla verilir; ortak malzeme değişmez.
    /// </summary>
    [NoAutoStaticsCleanup]   // yer tutucu sprite yeniden kullanılır; yok olduysa yeniden üretilir
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class WorldSprite : MonoBehaviour
    {
        private static readonly int TintId = Shader.PropertyToID("_Tint");
        private static readonly int FlashId = Shader.PropertyToID("_Flash");
        private static Sprite _placeholder;

        private SpriteRenderer _renderer;
        private MaterialPropertyBlock _block;
        private Color _placeholderColor;
        private float _height;
        private Color _tint = Color.white;
        private Color _flash = Color.clear;

        /// <summary>1×1 metrelik beyaz kare, tabanı ortada.</summary>
        public static Sprite Placeholder
        {
            get
            {
                if (_placeholder != null) return _placeholder;
                var texture = Texture2D.whiteTexture;
                _placeholder = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0f), texture.width);
                _placeholder.name = "placeholder";
                _placeholder.hideFlags = HideFlags.HideAndDontSave;
                return _placeholder;
            }
        }

        public Sprite Sprite => _renderer.sprite;

        /// <param name="ground">Sprite'ın alt kenarının ortası (dünya konumu).</param>
        /// <param name="height">Sprite karesinin yüksekliği (metre).</param>
        public static WorldSprite Create(string name, Transform parent, Vector3 ground, float height, Sprite sprite,
            Color placeholderColor, Material material, int order = DrawOrder.World)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = ground;
            var eye = Camera.main;
            if (eye != null) go.transform.rotation = eye.transform.rotation;

            var created = go.AddComponent<WorldSprite>();
            created._renderer = go.GetComponent<SpriteRenderer>();
            created._renderer.sharedMaterial = material;
            created._renderer.sortingOrder = order;
            created._block = new MaterialPropertyBlock();
            created._placeholderColor = placeholderColor;
            created._height = height;
            created.Show(sprite);
            return created;
        }

        public void Show(Sprite sprite)
        {
            _renderer.sprite = sprite != null ? sprite : Placeholder;
            SetScale(1f, 1f);
            Apply();
        }

        /// <summary>Boya göre çarpanlar; taban noktası yerinde kalır.</summary>
        public void SetScale(float x, float y)
        {
            var scale = _height / _renderer.sprite.bounds.size.y;
            transform.localScale = new Vector3(scale * x, scale * y, 1f);
        }

        /// <param name="tint">Çarpılan renk; alfası görünürlüktür.</param>
        /// <param name="flash">Üstüne boyanan renk; alfası şiddettir.</param>
        public void SetColors(Color tint, Color flash)
        {
            if (tint == _tint && flash == _flash) return;
            _tint = tint;
            _flash = flash;
            Apply();
        }

        private void Apply()
        {
            _renderer.GetPropertyBlock(_block);
            _block.SetColor(TintId, _renderer.sprite == _placeholder ? _tint * _placeholderColor : _tint);
            _block.SetColor(FlashId, _flash);
            _renderer.SetPropertyBlock(_block);
        }
    }
}
