using LastLantern.UI;
using UnityEngine;

namespace LastLantern.Combat.Enemies
{
    /// <summary>Düşman küpünün rengini yönetir: normal, telegraph parlaması ve vuruş anı beyazı.</summary>
    [RequireComponent(typeof(Renderer))]
    public sealed class EnemyFlash : MonoBehaviour
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        private Renderer _renderer;
        private MaterialPropertyBlock _block;
        private Color _baseColor;
        private Color _telegraphColor;
        private FeedbackConfig _feedback;
        private float _hitFlashRemaining;
        private Color _shown;

        public bool Telegraphing { get; set; }

        public void Init(Color baseColor, Color telegraphColor, FeedbackConfig feedback)
        {
            _renderer = GetComponent<Renderer>();
            _block = new MaterialPropertyBlock();
            _baseColor = baseColor;
            _telegraphColor = telegraphColor;
            _feedback = feedback;
            Apply(_baseColor);
        }

        public void FlashHit()
        {
            _hitFlashRemaining = _feedback.hitFlashSeconds;
        }

        private void Update()
        {
            if (_renderer == null) return;

            if (_hitFlashRemaining > 0f) _hitFlashRemaining -= Time.deltaTime;

            var target = _hitFlashRemaining > 0f ? _feedback.hitFlashColor
                : Telegraphing ? _telegraphColor
                : _baseColor;
            if (target != _shown) Apply(target);
        }

        private void Apply(Color color)
        {
            _shown = color;
            _block.SetColor(BaseColorId, color);
            _renderer.SetPropertyBlock(_block);
        }
    }
}
