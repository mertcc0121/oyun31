using UnityEngine;

namespace LastLantern.UI
{
    /// <summary>Vuruş geri bildirimi: beyaz yanıp sönme ve uçan hasar sayıları.</summary>
    [CreateAssetMenu(fileName = "FeedbackConfig", menuName = "Last Lantern/Feedback Config")]
    public sealed class FeedbackConfig : ScriptableObject
    {
        [Tooltip("Vurulan düşmanın beyaz kaldığı süre (sn).")]
        [Min(0f)] public float hitFlashSeconds;

        public Color hitFlashColor;

        [Header("Hasar sayıları")]
        [Min(0f)] public float numberLifetime;
        [Min(0f)] public float numberRiseSpeed;
        [Min(0f)] public float numberFontSize;

        [Tooltip("Sayının düşmanın üstünden ne kadar yukarıda başladığı (metre).")]
        [Min(0f)] public float numberStartHeight;

        [Tooltip("Boss'un hasar sayısı, boss HUD'unun üst kenarından en az bu kadar yukarıda başlar (metre).")]
        [Min(0f)] public float bossNumberGap;

        [Tooltip("Boss'un hasar sayısının kameraya en fazla uzaklığı (metre). Tavanın önünde kalması için; ekrandaki boyu değişmez.")]
        [Min(0.5f)] public float bossNumberDepth;

        public Color numberColor;
        public Color heroDamageColor;

        [Min(1)] public int numberPoolSize;
    }
}
