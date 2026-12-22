using UnityEditor;
using UnityEngine;

namespace LastLantern.Editor
{
    /// <summary>
    /// Art klasöründeki png'lerin içe aktarma ayarları: Point filtre, sıkıştırma yok, mipmap yok, sabit
    /// piksel/birim. Düşman ve objelerin pivotu taban ortasıdır. Kaynak: docs/style-guide.md.
    /// </summary>
    public sealed class ArtImportRules : AssetPostprocessor
    {
        public const string Root = "Assets/_Game/Art/";
        public const float PixelsPerUnit = 64f;

        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(Root) || !assetPath.EndsWith(".png")) return;

            var importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Sprite;
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMode = (int)SpriteImportMode.Single;
            settings.spriteMeshType = SpriteMeshType.FullRect;
            settings.spritePixelsPerUnit = PixelsPerUnit;
            settings.spriteGenerateFallbackPhysicsOutline = false;
            var standing = assetPath.Contains("/Sprites/Enemies/") || assetPath.Contains("/Sprites/Objects/");
            settings.spriteAlignment = (int)(standing ? SpriteAlignment.BottomCenter : SpriteAlignment.Center);
            settings.filterMode = FilterMode.Point;
            settings.wrapMode = TextureWrapMode.Clamp;
            settings.mipmapEnabled = false;
            settings.alphaIsTransparency = true;
            settings.npotScale = TextureImporterNPOTScale.None;
            importer.SetTextureSettings(settings);
            importer.textureCompression = TextureImporterCompression.Uncompressed;
        }
    }
}
