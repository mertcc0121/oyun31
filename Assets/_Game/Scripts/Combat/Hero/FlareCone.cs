using UnityEngine;

namespace LastLantern.Combat.Hero
{
    /// <summary>Fener Parlaması konisinin geometrisi (yatay düzlemde). Saf C#.</summary>
    public static class FlareCone
    {
        /// <param name="origin">Koninin tepe noktası.</param>
        /// <param name="forward">Koninin yönü (yatay).</param>
        /// <param name="point">Sınanan nokta.</param>
        /// <param name="coneAngle">Toplam açı (derece).</param>
        /// <param name="range">Menzil (metre).</param>
        public static bool Contains(Vector3 origin, Vector3 forward, Vector3 point, float coneAngle, float range)
        {
            var offset = point - origin;
            offset.y = 0f;
            forward.y = 0f;

            var distance = offset.magnitude;
            if (distance > range) return false;
            if (distance <= Mathf.Epsilon) return true;

            return Vector3.Angle(forward, offset) <= coneAngle * 0.5f;
        }
    }
}
