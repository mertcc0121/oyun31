using UnityEngine;

namespace LastLantern.Core.Movement
{
    /// <summary>Kahramanın odaya giriş yürüyüşü ve kamera ayarları (GDD bölüm 7).</summary>
    [CreateAssetMenu(fileName = "MovementConfig", menuName = "Last Lantern/Movement Config")]
    public sealed class MovementConfig : ScriptableObject
    {
        [Tooltip("Yürüme hızı (metre/sn).")]
        [Min(0.01f)] public float walkSpeed;

        [Tooltip("Her odaya girerken yürünen mesafe (metre).")]
        [Min(0f)] public float walkInDistance;

        [Tooltip("Kameranın zeminden yüksekliği (metre).")]
        [Min(0f)] public float eyeHeight;

        [Tooltip("Kameranın aşağı eğimi (derece). Yakındaki alçak düşmanlar kadrajda kalsın.")]
        [Range(0f, 45f)] public float cameraPitch;

        [Tooltip("Dikey görüş açısı (derece).")]
        [Range(1f, 179f)] public float verticalFieldOfView;
    }
}
