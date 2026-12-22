using UnityEngine;

namespace LastLantern.Visual
{
    /// <summary>Düşman sprite'larının kodla yapılan hareketleri. Yalnızca görsel; vurma ve hasar etkilenmez.</summary>
    [CreateAssetMenu(fileName = "SpriteMotionConfig", menuName = "Last Lantern/Sprite Motion Config")]
    public sealed class SpriteMotionConfig : ScriptableObject
    {
        [Tooltip("Sahnedeki sprite'ların malzemesi (LastLantern/WorldSprite).")]
        public Material spriteMaterial;

        [Header("Nefes")]
        [Tooltip("Boyun uzayıp kısalma oranı.")]
        [Range(0f, 0.3f)] public float breatheAmplitude;

        [Min(0.1f)] public float breatheSeconds;

        [Header("Vurulma (beyaz yanıp sönme FeedbackConfig'te)")]
        [Tooltip("Geri itilme (metre).")]
        [Min(0f)] public float knockbackDistance;

        [Min(0.01f)] public float knockbackSeconds;

        [Header("Belirme ve kaybolma")]
        [Tooltip("Sisten belirme süresi (sn).")]
        [Min(0.01f)] public float appearSeconds;

        [Tooltip("Belirirken sprite'ın büründüğü sis rengi.")]
        public Color mistColor;

        [Min(0.01f)] public float deathSeconds;

        [Tooltip("Ölürken ulaşılan boy oranı.")]
        [Range(0f, 1f)] public float deathScale;

        [Header("Telegraph ve saldırı")]
        [Tooltip("Telegraph sprite'ı olmayan düşmanın parlama rengi; saydamlık şiddettir.")]
        public Color glowColor;

        [Min(0f)] public float glowPulsesPerSecond;

        [Tooltip("Telegraph'ı olmayan düşmanın vurduğu andaki parlama süresi (sn).")]
        [Min(0f)] public float attackGlowSeconds;

        [Header("Hırsızın kaçışı")]
        [Tooltip("Yana kayma hızı (metre/sn).")]
        [Min(0f)] public float fleeSideSpeed;

        [Tooltip("Yana kaymanın sınırı: uzaklığın oranı. Ekrandan çıkmasın diye.")]
        [Range(0f, 0.3f)] public float fleeSideLimit;

        [Tooltip("Kaçış süresinin sonundaki görünürlük; vurulabildiği sürece görünür kalır.")]
        [Range(0f, 1f)] public float fleeVisibility;
    }
}
