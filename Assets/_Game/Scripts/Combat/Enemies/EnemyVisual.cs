using LastLantern.UI;
using LastLantern.Visual;
using UnityEngine;

namespace LastLantern.Combat.Enemies
{
    /// <summary>
    /// Düşmanın görünen kısmı: sprite, nefes, belirme, vurulma, telegraph ve kaçış. Dokunma kutusu ve konum
    /// Enemy/BossEnemy'nin nesnesindedir; buradaki hareketler onları değiştirmez.
    /// </summary>
    public sealed class EnemyVisual : MonoBehaviour
    {
        private WorldSprite _sprite;
        private SpriteMotionConfig _motion;
        private FeedbackConfig _feedback;
        private Sprite _normal;
        private Sprite _telegraph;
        private Vector3 _ground;
        private float _age;
        private float _hitFlash;
        private float _knockback;
        private float _attackGlow;

        public bool Telegraphing { get; set; }

        /// <summary>Kaçan Hırsız sise karıştıkça azalır (0–1).</summary>
        public float Visibility { get; set; } = 1f;

        /// <summary>Şu an görünen sprite.</summary>
        public Sprite Shown => _sprite.Sprite;

        /// <param name="boxHeight">Dokunma kutusunun boyu; sprite'ın ayakları kutunun tabanındadır.</param>
        public void Init(Sprite normal, Sprite telegraph, Color placeholderColor, float spriteHeight, float boxHeight,
            SpriteMotionConfig motion, FeedbackConfig feedback)
        {
            _normal = normal;
            _telegraph = telegraph;
            _motion = motion;
            _feedback = feedback;
            _ground = Vector3.down * (boxHeight * 0.5f);
            _sprite = WorldSprite.Create("Visual", transform, transform.position + _ground, spriteHeight, normal,
                placeholderColor, motion.spriteMaterial);
            Tick(0f);
        }

        public void FlashHit()
        {
            _hitFlash = _feedback.hitFlashSeconds;
            _knockback = _motion.knockbackSeconds;
        }

        /// <summary>Telegraph'ı olmayan düşman vurduğu anda kısaca parlar.</summary>
        public void FlashAttack()
        {
            _attackGlow = _motion.attackGlowSeconds;
        }

        /// <summary>Görüntüyü düşmandan ayırır: ölünce küçülerek, kaçınca olduğu yerde söner.</summary>
        public void Release(bool killed)
        {
            if (_sprite == null) return;
            var flash = killed ? _feedback.hitFlashColor : _motion.mistColor;
            SpriteDissolve.Play(_sprite, transform.parent, _motion.deathSeconds, killed ? _motion.deathScale : 1f, Visibility, flash);
            _sprite = null;
        }

        private void LateUpdate()
        {
            if (_sprite != null) Tick(Time.deltaTime);
        }

        internal void Tick(float deltaTime)
        {
            _age += deltaTime;
            _hitFlash = Mathf.Max(0f, _hitFlash - deltaTime);
            _knockback = Mathf.Max(0f, _knockback - deltaTime);
            _attackGlow = Mathf.Max(0f, _attackGlow - deltaTime);

            var wanted = Telegraphing && _telegraph != null ? _telegraph : _normal;
            if (_sprite.Sprite != wanted && wanted != null) _sprite.Show(wanted);

            var breath = Mathf.Sin(_age * 2f * Mathf.PI / _motion.breatheSeconds) * _motion.breatheAmplitude;
            _sprite.SetScale(1f - breath * 0.5f, 1f + breath);

            var push = Mathf.Sin(_knockback / _motion.knockbackSeconds * Mathf.PI) * _motion.knockbackDistance;
            _sprite.transform.localPosition = _ground + Vector3.forward * push;

            var appeared = Mathf.Clamp01(_age / _motion.appearSeconds);
            _sprite.SetColors(new Color(1f, 1f, 1f, appeared * Visibility), Flash(appeared));
        }

        private Color Flash(float appeared)
        {
            if (_hitFlash > 0f) return _feedback.hitFlashColor;

            var glow = _motion.glowColor;
            if (Telegraphing && _telegraph == null)
            {
                glow.a *= 0.75f + 0.25f * Mathf.Sin(_age * _motion.glowPulsesPerSecond * 2f * Mathf.PI);
                return glow;
            }
            if (_attackGlow > 0f)
            {
                glow.a *= _attackGlow / _motion.attackGlowSeconds;
                return glow;
            }

            var mist = _motion.mistColor;
            mist.a *= 1f - appeared * Visibility;
            return mist;
        }
    }
}
