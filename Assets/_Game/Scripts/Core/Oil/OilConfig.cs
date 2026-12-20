using UnityEngine;

namespace LastLantern.Core.Oil
{
    /// <summary>Yağ (can) sistemi değerleri. Kaynak: GDD bölüm 6.</summary>
    [CreateAssetMenu(fileName = "OilConfig", menuName = "Last Lantern/Oil Config")]
    public sealed class OilConfig : ScriptableObject
    {
        [Tooltip("Maksimum ve başlangıç yağı.")]
        [Min(0f)] public float maxOil;

        [Tooltip("Saniyede akan yağ.")]
        [Min(0f)] public float drainPerSecond;

        [Tooltip("Bir yağ şişesinin verdiği yağ.")]
        [Min(0f)] public float bottleAmount;

        [Tooltip("Yağ oranı bu değerin altındayken ışık alanı minimum yarıçapta kalır.")]
        [Range(0f, 1f)] public float radiusShrinkThreshold;

        [Tooltip("Minimum yarıçapın tam yarıçapa oranı.")]
        [Range(0f, 1f)] public float minRadiusFraction;

        [Tooltip("Yağ oranı bu değerin altındayken ekran kenarı titrer.")]
        [Range(0f, 1f)] public float warningThreshold;
    }
}
