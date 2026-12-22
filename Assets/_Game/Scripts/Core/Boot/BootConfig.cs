using UnityEngine;

namespace LastLantern.Core.Boot
{
    /// <summary>
    /// Boot sahnesinden sonra hangi sahnenin açılacağı.
    /// Resources altında "BootConfig" adıyla durmalıdır.
    /// </summary>
    [CreateAssetMenu(fileName = "BootConfig", menuName = "Last Lantern/Boot Config")]
    public sealed class BootConfig : ScriptableObject
    {
        public const string ResourcePath = "BootConfig";

        public string bootSceneName;
        public string nextSceneName;

        [Tooltip("Boot ekranının görünür kalacağı süre (sn).")]
        [Min(0f)] public float delaySeconds;

        [Tooltip("Hedef kare hızı. Unity telefonda ayarlanmazsa 30 FPS ile sınırlar.")]
        [Min(30)] public int targetFrameRate;
    }
}
