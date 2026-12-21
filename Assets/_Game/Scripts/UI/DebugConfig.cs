using UnityEngine;

namespace LastLantern.UI
{
    /// <summary>Geliştirme sırasında kullanılan debug paneli ayarları.</summary>
    [CreateAssetMenu(fileName = "DebugConfig", menuName = "Last Lantern/Debug Config")]
    public sealed class DebugConfig : ScriptableObject
    {
        [Tooltip("Debug panelini göster.")]
        public bool showPanel;

        [Tooltip("\"Hasar al\" butonunun verdiği hasar.")]
        [Min(0f)] public float debugDamage;

        [Tooltip("FPS değerinin kaç saniyelik ortalama olduğu.")]
        [Min(0.01f)] public float fpsSampleInterval;

        [Tooltip("\"+ gold\" butonunun bankaya eklediği gold (Köz sahnesi).")]
        [Min(0)] public int debugGold;

        [Tooltip("\"+ ore\" butonunun bankaya eklediği ore (Köz sahnesi).")]
        [Min(0)] public int debugOre;
    }
}
