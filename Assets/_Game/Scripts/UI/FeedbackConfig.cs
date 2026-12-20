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

        public Color numberColor;
        public Color heroDamageColor;

        [Min(1)] public int numberPoolSize;
    }
}
