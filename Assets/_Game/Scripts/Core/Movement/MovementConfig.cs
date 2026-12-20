using UnityEngine;

namespace LastLantern.Core.Movement
{
    /// <summary>Kahramanın ilerleme ve kamera ayarları (GDD bölüm 7).</summary>
    [CreateAssetMenu(fileName = "MovementConfig", menuName = "Last Lantern/Movement Config")]
    public sealed class MovementConfig : ScriptableObject
    {
        [Tooltip("İleri yürüme hızı (metre/sn).")]
        [Min(0f)] public float walkSpeed;

        [Tooltip("Kameranın zeminden yüksekliği (metre).")]
        [Min(0f)] public float eyeHeight;

        [Tooltip("Kameranın aşağı eğimi (derece). Yakındaki alçak düşmanlar kadrajda kalsın.")]
        [Range(0f, 45f)] public float cameraPitch;

        [Tooltip("Dikey görüş açısı (derece).")]
        [Range(1f, 179f)] public float verticalFieldOfView;

        [Tooltip("Kahramanın koridor başından uzaklığı (metre).")]
        [Min(0f)] public float startOffset;

        [Tooltip("Kahramanın koridor sonundaki duvara ne kadar kala durduğu (metre).")]
        [Min(0f)] public float endStopMargin;
    }
}
