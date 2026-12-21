using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace LastLantern.Editor
{
    /// <summary>
    /// Arayüzün statik fontunu üretir: yazdırılabilir ASCII, Türkçe harfler ve arayüz simgeleri tek bir
    /// atlas'ta. Böylece yeni metin eklendiğinde TextMeshPro'nun dinamik font dosyası değişmez; kapsam dışı
    /// karakterler çalışma zamanında dinamik fallback'a düşer.
    /// Kullanım: menü "Last Lantern > UI Font'u Yeniden Üret" ya da <see cref="Bake"/>.
    /// </summary>
    public static class UiFontBaker
    {
        public const string MenuPath = "Last Lantern/UI Font'u Yeniden Üret";
        public const string FontPath = "Assets/_Game/Art/UI/ui_font_latin_turkish.asset";
        public const string FontName = "ui_font_latin_turkish";
        public const string SourceFontPath = "Assets/TextMesh Pro/Fonts/LiberationSans.ttf";
        public const string DynamicFontPath =
            "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset";
        public const string SettingsPath = "Assets/TextMesh Pro/Resources/TMP Settings.asset";
        public const string ScenesFolder = "Assets/_Game/Scenes";

        /// <summary>Türkçe harfler.</summary>
        public const string Turkish = "çğıİöşüÇĞÖŞÜ";

        /// <summary>Arayüzde kullanılan simgeler: tireler, üç nokta, madde, çarpı, derece, oklar, kalp, durak.</summary>
        public const string Symbols = "–—−…•·×°→←↑↓♥●○";

        /// <summary>
        /// Örnekleme boyutu ve padding. 122 karakter bu değerlerle tek bir 512x512 atlas'a sığar;
        /// 64 noktada ikinci atlas açılır ve dosya iki katına çıkar.
        /// </summary>
        public const int SamplingPointSize = 58;
        public const int Padding = 5;
        public const int AtlasSize = 512;

        public static string CharacterSet
        {
            get
            {
                var sb = new StringBuilder();
                for (var c = 0x20; c <= 0x7E; c++) sb.Append((char)c);
                return sb + Turkish + Symbols;
            }
        }

        [MenuItem(MenuPath)]
        private static void BakeFromMenu()
        {
            Debug.Log(Bake());
        }

        /// <summary>
        /// Font asset'ini baştan üretir, TMP varsayılanı yapar, dinamik fontu fallback'a koyar ve sahnelerdeki
        /// bütün TextMeshPro metinlerini ona bağlar. Play Mode'da çalışmaz.
        /// Yeniden üretim font asset'inin GUID'ini değiştirir; sahneler ve TMP Settings burada otomatik
        /// yeniden bağlanır. Fontu referans veren başka bir asset varsa o da yeniden bağlanmalı.
        /// </summary>
        /// <returns>Rapor.</returns>
        public static string Bake()
        {
            if (EditorApplication.isPlaying) return "REFUSED: Editor Play Mode'da";
            var source = AssetDatabase.LoadAssetAtPath<Font>(SourceFontPath);
            var dynamicFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(DynamicFontPath);
            if (source == null || dynamicFont == null) return "REFUSED: kaynak font ya da dinamik font bulunamadı";

            var report = new StringBuilder();
            var characters = CharacterSet;

            // Font Asset Creator'ın yaptığı gibi: karakterler dinamik kipte eklenir (TryAddCharacters Static
            // kipte çalışmaz), sonra asset statique çevrilir.
            if (AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath) != null)
                AssetDatabase.DeleteAsset(FontPath);

            var font = TMP_FontAsset.CreateFontAsset(source, SamplingPointSize, Padding, GlyphRenderMode.SDFAA_HINTED,
                AtlasSize, AtlasSize, AtlasPopulationMode.Dynamic, true);
            font.name = FontName;
            font.TryAddCharacters(characters, out var missing);
            font.atlasPopulationMode = AtlasPopulationMode.Static;
            font.fallbackFontAssetTable = new List<TMP_FontAsset> { dynamicFont };

            AssetDatabase.CreateAsset(font, FontPath);
            foreach (var texture in font.atlasTextures)
            {
                if (texture == null) continue;
                if (font.atlasTextures.Length > 1) texture.name = FontName + " Atlas " + texture.name;
                else texture.name = FontName + " Atlas";
                AssetDatabase.AddObjectToAsset(texture, font);
            }
            if (font.material != null)
            {
                font.material.name = FontName + " Mat";
                AssetDatabase.AddObjectToAsset(font.material, font);
            }
            EditorUtility.SetDirty(font);
            AssetDatabase.SaveAssets();
            AssetDatabase.ImportAsset(FontPath);

            report.AppendLine($"font: {FontPath}");
            report.AppendLine($"karakter: {font.characterTable.Count} / {characters.Length}"
                              + (string.IsNullOrEmpty(missing) ? "" : ", eksik: " + missing));
            report.AppendLine($"atlas: {font.atlasTextures.Count(t => t != null)} adet {AtlasSize}x{AtlasSize}, "
                              + $"{font.atlasRenderMode}, örnekleme {SamplingPointSize}, padding {Padding}, {font.atlasPopulationMode}");
            report.AppendLine(ApplyToSettings());
            report.Append(ApplyToScenes());
            return report.ToString();
        }

        /// <summary>TMP varsayılan fontu statik olur; dinamik font genel fallback listesine girer.</summary>
        private static string ApplyToSettings()
        {
            var settings = AssetDatabase.LoadAssetAtPath<TMP_Settings>(SettingsPath);
            var staticFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
            var dynamicFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(DynamicFontPath);
            if (settings == null || staticFont == null || dynamicFont == null) return "TMP Settings: ayar ya da font bulunamadı";

            var so = new SerializedObject(settings);
            so.FindProperty("m_defaultFontAsset").objectReferenceValue = staticFont;
            var fallbacks = so.FindProperty("m_fallbackFontAssets");
            fallbacks.arraySize = 1;
            fallbacks.GetArrayElementAtIndex(0).objectReferenceValue = dynamicFont;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(settings);
            AssetDatabase.SaveAssets();
            return "TMP Settings: varsayılan font = " + TMP_Settings.defaultFontAsset.name
                   + ", fallback = " + string.Join(", ", TMP_Settings.fallbackFontAssets.Select(f => f == null ? "null" : f.name));
        }

        /// <summary>Build listesindeki sahnelerin bütün TextMeshPro metinleri statik fontu ve materyalini kullanır.</summary>
        private static string ApplyToScenes()
        {
            var staticFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
            var material = staticFont.material;
            var report = new StringBuilder();

            var scenes = EditorBuildSettings.scenes.Where(s => s.enabled && s.path.EndsWith(".unity")).Select(s => s.path)
                .Distinct().ToList();
            foreach (var path in scenes)
            {
                var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                var texts = Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include).ToList();
                var changed = 0;
                foreach (var text in texts)
                {
                    if (text.font == staticFont && text.fontSharedMaterial == material) continue;
                    text.font = staticFont;
                    text.fontSharedMaterial = material;
                    EditorUtility.SetDirty(text);
                    changed++;
                }

                if (changed <= 0) continue;
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
            }

            report.AppendLine($"sahneler ({scenes.Count}): metinler {FontName} fontuna bağlı");
            return report.ToString();
        }
    }
}
