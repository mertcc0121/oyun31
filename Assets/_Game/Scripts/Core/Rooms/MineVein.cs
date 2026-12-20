using UnityEngine;

namespace LastLantern.Core.Rooms
{
    /// <summary>Madendeki bir damar: dokunma ışını bunu bulup damarın sırasını yayınlar.</summary>
    public sealed class MineVein : MonoBehaviour
    {
        public int Index { get; private set; }

        private Vector3 _fullScale;

        public void Init(int index)
        {
            Index = index;
            _fullScale = transform.localScale;
        }

        /// <summary>Kalan dayanıklılığa göre küçülür (geri bildirim).</summary>
        public void ShowDurability(float fraction)
        {
            transform.localScale = _fullScale * Mathf.Lerp(0.45f, 1f, Mathf.Clamp01(fraction));
        }
    }
}
