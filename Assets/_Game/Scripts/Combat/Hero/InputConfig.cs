using UnityEngine;

namespace LastLantern.Combat.Hero
{
    /// <summary>Dokunma ve kaydırma algılama eşikleri.</summary>
    [CreateAssetMenu(fileName = "InputConfig", menuName = "Last Lantern/Input Config")]
    public sealed class InputConfig : ScriptableObject
    {
        [Tooltip("Bir dokunuşun en uzun süresi (sn).")]
        [Min(0f)] public float tapMaxSeconds;

        [Tooltip("Dokunuşta parmağın en fazla kayabileceği mesafe, ekran yüksekliğine oranla.")]
        [Range(0f, 1f)] public float tapMaxMoveFraction;

        [Tooltip("Kaydırma sayılması için gereken yatay mesafe, ekran genişliğine oranla.")]
        [Range(0f, 1f)] public float swipeMinFraction;

        [Tooltip("Düşmana dokunma ışınının en uzun mesafesi (metre).")]
        [Min(0f)] public float tapRayDistance;
    }
}
