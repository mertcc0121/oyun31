using UnityEngine;

namespace LastLantern.Visual
{
    /// <summary>Kameranın çocuğu olan düzlemlerin ekrana göre boyu.</summary>
    public static class ViewFit
    {
        /// <summary>Kameradan distance metre ötede ekranın kapladığı alan (metre).</summary>
        public static Vector2 SizeAt(Camera camera, float distance)
        {
            var height = 2f * distance * Mathf.Tan(camera.fieldOfView * 0.5f * Mathf.Deg2Rad);
            return new Vector2(height * camera.aspect, height);
        }

        /// <summary>content'in area'yı oranı bozulmadan kaplaması için gereken çarpan.</summary>
        public static float Cover(Vector2 content, Vector2 area)
        {
            return content.x <= 0f || content.y <= 0f ? 1f : Mathf.Max(area.x / content.x, area.y / content.y);
        }
    }

    /// <summary>Sahnedeki saydam katmanların çizim sırası (küçük olan arkada).</summary>
    public static class DrawOrder
    {
        public const int Backdrop = -20;
        public const int Fog = -10;
        public const int World = 0;
        public const int Front = 5;
        public const int LanternMask = 10;
        public const int Hand = 20;
        public const int Numbers = 30;
    }
}
