using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using LastLantern.Editor;
using TMPro;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace LastLantern.Tests.EditMode
{
    /// <summary>
    /// Arayüz metinlerinin statik fontu: kapsadığı karakterler, dinamik fallback'u ve sahnelerde kullanımı.
    /// Amaç: yeni metin eklendiğinde TextMeshPro'nun dinamik font dosyası değişmesin.
    /// Fontu yeniden üretmek için <see cref="UiFontBaker"/>.
    /// </summary>
    public class UiFontTests
    {
        /// <summary>Dinamik font dosyası boş halinde 55 KB; üretilmiş harf verisi yazılmışsa MB'larca olur.</summary>
        private const long DynamicFontFileLimitBytes = 200 * 1024;

        private TMP_FontAsset _static;
        private TMP_FontAsset _dynamic;

        [SetUp]
        public void SetUp()
        {
            _static = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(UiFontBaker.FontPath);
            _dynamic = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(UiFontBaker.DynamicFontPath);
            Assert.IsNotNull(_static, "statik font asset'i yok: " + UiFontBaker.FontPath);
            Assert.IsNotNull(_dynamic, "dinamik font asset'i yok: " + UiFontBaker.DynamicFontPath);
        }

        [Test]
        public void StaticFont_IsStatic_WithASingleAtlas()
        {
            Assert.AreEqual(AtlasPopulationMode.Static, _static.atlasPopulationMode);
            Assert.AreEqual(1, _static.atlasTextures.Length, "karakterler tek atlasta kalmalı; ikinci atlas açılmamalı");
            Assert.IsNotNull(_static.material);
            // Unity aynı yerel dokuyu Texture ve Texture2D olmak üzere iki sarmalayıcıyla verebilir;
            // bu yüzden yönetilen referans değil, Unity'nin == karşılaştırması kullanılır.
            Assert.IsTrue(_static.atlasTextures[0] == _static.material.mainTexture, "materyal statik atlası kullanır");
        }

        [Test]
        public void StaticFont_CoversEveryCharacterOfTheBakedSet()
        {
            var missing = UiFontBaker.CharacterSet.Where(c => !_static.HasCharacter(c)).ToArray();
            Assert.IsEmpty(new string(missing), "statik atlasta eksik karakterler");
        }

        [Test]
        public void BakedSet_IsPrintableAscii_TurkishAndUiSymbols()
        {
            var set = UiFontBaker.CharacterSet;
            for (var c = 0x20; c <= 0x7E; c++)
            {
                StringAssert.Contains(((char)c).ToString(), set, "yazdırılabilir ASCII'nin tamamı olmalı");
            }
            StringAssert.Contains("çğıİöşüÇĞÖŞÜ", set, "Türkçe harfler");
            StringAssert.Contains("–—−…•·×°→←↑↓♥●○", set, "arayüz simgeleri");
            Assert.AreEqual(set.Length, set.Distinct().Count(), "karakter kümesinde yineleme olmasın");
        }

        [Test]
        public void DynamicFont_StaysDynamic_AndIsTheFallback()
        {
            Assert.AreEqual(AtlasPopulationMode.Dynamic, _dynamic.atlasPopulationMode, "eski font dinamik kalmalı");
            Assert.Contains(_dynamic, _static.fallbackFontAssetTable, "statik fontun fallback'u dinamik font");
            // Fallback yalnızca karakter fallback'ta zaten varsa bulur; EditMode'da harf ürettirmeyiz
            // (dinamik font dosyası değişir). Kapsam dışı karakter çalışma zamanında fallback'a düşer.
            Assert.IsFalse(_static.HasCharacter('☃'), "kapsam dışı karakter statik atlasta yok");
        }

        [Test]
        public void TmpSettings_DefaultIsStatic_WithDynamicFallback()
        {
            var settings = AssetDatabase.LoadAssetAtPath<TMP_Settings>(UiFontBaker.SettingsPath);
            Assert.IsNotNull(settings);
            // TMP_Settings'in üyeleri statiktir: yüklü varsayılan ayar asset'ini (TMP Settings) okur.
            Assert.AreSame(settings, TMP_Settings.instance, "test yüklü TMP Settings asset'ine bakıyor");
            Assert.AreSame(_static, TMP_Settings.defaultFontAsset, "TMP varsayılan fontu statik font");
            Assert.Contains(_dynamic, TMP_Settings.fallbackFontAssets, "genel fallback listesinde dinamik font");
        }

        [Test]
        public void EverySceneText_UsesTheStaticFontAndItsMaterial()
        {
            var staticGuid = AssetDatabase.AssetPathToGUID(UiFontBaker.FontPath);
            var fontPattern = new Regex(@"m_fontAsset: \{fileID: \d+, guid: ([0-9a-f]{32})");
            var materialPattern = new Regex(@"m_sharedMaterial: \{fileID: \d+, guid: ([0-9a-f]{32})");
            var scenes = Directory.GetFiles(UiFontBaker.ScenesFolder, "*.unity");
            Assert.IsNotEmpty(scenes);

            foreach (var scene in scenes)
            {
                var text = File.ReadAllText(scene);
                var fonts = fontPattern.Matches(text).Cast<Match>().Select(m => m.Groups[1].Value).ToList();
                var materials = materialPattern.Matches(text).Cast<Match>().Select(m => m.Groups[1].Value).ToList();
                Assert.IsNotEmpty(fonts, Path.GetFileName(scene) + " içinde TextMeshPro metni bulunamadı");
                Assert.That(fonts.All(g => g == staticGuid), Is.True, Path.GetFileName(scene) + ": statik fontu kullanmayan metin var");
                Assert.That(materials.All(g => g == staticGuid), Is.True, Path.GetFileName(scene) + ": statik fontun materyalini kullanmayan metin var");
            }
        }

        [Test]
        public void DynamicFontFile_CarriesNoGeneratedGlyphData()
        {
            var size = new FileInfo(UiFontBaker.DynamicFontPath).Length;
            Assert.LessOrEqual(size, DynamicFontFileLimitBytes,
                "dinamik font dosyası üretilmiş harf verisi içeriyor. Arayüzde statik fontun kapsamadığı bir karakter " +
                "kullanılmış olabilir (UiFontBaker.CharacterSet'e bak) ya da bir metin hâlâ dinamik fontu kullanıyor. " +
                "Dosyayı commit'li haline döndür.");
        }
    }
}
