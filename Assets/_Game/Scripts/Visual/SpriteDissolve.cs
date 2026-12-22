using UnityEngine;

namespace LastLantern.Visual
{
    /// <summary>
    /// Sahibinden ayrılan sprite'ı küçültüp söndürür, sonra yok eder. Düşman oyundan anında çıkar;
    /// bu yalnızca arkada kalan görüntüdür ve turun süresini etkilemez.
    /// </summary>
    [RequireComponent(typeof(WorldSprite))]
    public sealed class SpriteDissolve : MonoBehaviour
    {
        private WorldSprite _sprite;
        private Color _startFlash;
        private float _startAlpha;
        private float _endScale;
        private float _duration;
        private float _elapsed;

        public static void Play(WorldSprite sprite, Transform parent, float duration, float endScale, float alpha, Color flash)
        {
            sprite.transform.SetParent(parent, true);
            var dissolve = sprite.gameObject.AddComponent<SpriteDissolve>();
            dissolve._sprite = sprite;
            dissolve._startFlash = flash;
            dissolve._startAlpha = alpha;
            dissolve._endScale = endScale;
            dissolve._duration = duration;
        }

        private void Update()
        {
            Tick(Time.deltaTime);
        }

        internal void Tick(float deltaTime)
        {
            _elapsed += deltaTime;
            var t = _duration > 0f ? Mathf.Clamp01(_elapsed / _duration) : 1f;
            var scale = Mathf.Lerp(1f, _endScale, t * t);
            _sprite.SetScale(scale, scale);
            var flash = _startFlash;
            flash.a *= 1f - t;
            _sprite.SetColors(new Color(1f, 1f, 1f, _startAlpha * (1f - t)), flash);
            if (t >= 1f) Destroy(gameObject);
        }
    }
}
