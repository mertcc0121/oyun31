using UnityEngine;
using UnityEngine.UI;

namespace LastLantern.UI
{
    /// <summary>Düğme ve kartlardaki ikon görseli: "Icon" adlı alt nesne.</summary>
    public static class UiIcon
    {
        public static Image Find(Transform owner)
        {
            var icon = owner.Find("Icon");
            return icon != null ? icon.GetComponent<Image>() : null;
        }

        /// <summary>Sprite yoksa ikon gizlenir; beyaz kare görünmez.</summary>
        public static void Show(Image image, Sprite sprite)
        {
            if (image == null) return;
            image.sprite = sprite;
            image.enabled = sprite != null;
        }
    }
}
