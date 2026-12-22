using UnityEngine;

namespace LastLantern.UI
{
    /// <summary>Uçan hasar sayısının başlangıç noktasını ekrana göre ayarlar. Saf hesap.</summary>
    public static class DamageNumberPlacement
    {
        /// <summary>
        /// Nokta, ekrandaki screenY çizgisinin gap metre üstünden aşağıdaysa oraya taşınır (aynı derinlikte);
        /// zaten yukarıdaysa değişmez.
        /// </summary>
        public static Vector3 AboveScreenLine(Camera camera, Vector3 start, float screenY, float gap)
        {
            var screen = camera.WorldToScreenPoint(start);
            var lowest = camera.ScreenToWorldPoint(new Vector3(screen.x, screenY, screen.z)) + camera.transform.up * gap;
            return camera.WorldToScreenPoint(lowest).y > screen.y ? lowest : start;
        }

        /// <summary>
        /// Noktayı aynı ekran konumunda en fazla depth metre uzağa getirir (tavanın arkasında kalmasın).
        /// scale, ekrandaki boyun ve yükselme hızının değişmemesi için gereken çarpandır.
        /// </summary>
        public static Vector3 Closer(Camera camera, Vector3 point, float depth, out float scale)
        {
            var screen = camera.WorldToScreenPoint(point);
            scale = 1f;
            if (screen.z <= depth) return point;

            scale = depth / screen.z;
            return camera.ScreenToWorldPoint(new Vector3(screen.x, screen.y, depth));
        }
    }
}
