using System;
using System.IO;
using LastLantern.Combat.Boss;
using LastLantern.Combat.Enemies;
using LastLantern.Core.Rooms;
using LastLantern.Core.Run;
using LastLantern.Editor;
using LastLantern.Progression.Meta;
using LastLantern.Visual;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace LastLantern.Tests.EditMode
{
    /// <summary>Görsel ayarların ve asset'lerin eksiksizliği, sprite içe aktarma kuralları (docs/style-guide.md).</summary>
    public class VisualAssetsTests
    {
        private const string Data = "Assets/_Game/Data/";

        private static T Load<T>(string path) where T : UnityEngine.Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(Data + path);
            Assert.IsNotNull(asset, path);
            return asset;
        }

        [Test]
        public void EveryRoomKind_HasItsOwnBackgroundAndCardIcon()
        {
            var rooms = Load<RoomVisualConfig>("Visual/RoomVisualConfig.asset");
            var icons = Load<IconSet>("Visual/IconSet.asset");
            var seen = new System.Collections.Generic.HashSet<Sprite>();
            foreach (RoomKind kind in Enum.GetValues(typeof(RoomKind)))
            {
                Assert.IsNotNull(rooms.BackgroundOf(kind), $"{kind}: arka plan yok");
                Assert.IsTrue(seen.Add(rooms.BackgroundOf(kind)), $"{kind}: arka plan başka odayla aynı");
                Assert.IsNotNull(icons.Room(kind), $"{kind}: kart ikonu yok");
            }
        }

        [Test]
        public void EveryTreeNode_HasItsOwnIcon()
        {
            var icons = Load<IconSet>("Visual/IconSet.asset");
            var seen = new System.Collections.Generic.HashSet<Sprite>();
            foreach (var node in Load<SkillTreeConfig>("Meta/SkillTreeConfig.asset").nodes)
            {
                Assert.IsNotNull(icons.Node(node.id), $"{node.id}: ikon yok");
                Assert.IsTrue(seen.Add(icons.Node(node.id)), $"{node.id}: ikon başka düğümle aynı");
            }
            Assert.IsNotNull(icons.Equipment(EquipmentKind.Sword));
            Assert.IsNotNull(icons.Equipment(EquipmentKind.Armor));
        }

        [TestCase("Enemies/enm_mist_leech.asset", false)]
        [TestCase("Enemies/enm_bog_wolf.asset", false)]
        [TestCase("Enemies/enm_lantern_thief.asset", false)]
        [TestCase("Enemies/enm_mud_golem.asset", true)]
        public void Enemies_HaveSprites(string path, bool telegraph)
        {
            var enemy = Load<EnemyConfig>(path);
            Assert.IsNotNull(enemy.sprite);
            Assert.AreEqual(telegraph, enemy.telegraphSprite != null);
        }

        [Test]
        public void BossAndRoomObjects_HaveSprites()
        {
            var boss = Load<BossConfig>("Run/BossConfig.asset");
            Assert.IsNotNull(boss.sprite);
            Assert.IsNotNull(boss.telegraphSprite);
            var mine = Load<MineConfig>("Run/MineConfig.asset");
            Assert.IsNotNull(mine.rockSprite);
            Assert.IsNotNull(mine.veinSprite);
            var chest = Load<ChestConfig>("Run/ChestConfig.asset");
            Assert.IsNotNull(chest.closedSprite);
            Assert.IsNotNull(chest.openSprite);
        }

        /// <summary>Görünen düşmana dokunan vurabilmeli: sprite, dokunma kutusundan belirgin büyük olmamalı.</summary>
        [Test]
        public void VisibleSprites_LieInsideTheirTapBoxes()
        {
            foreach (var name in new[] { "enm_mist_leech", "enm_bog_wolf", "enm_lantern_thief", "enm_mud_golem" })
            {
                var enemy = Load<EnemyConfig>($"Enemies/{name}.asset");
                AssertTappable(enemy.sprite, enemy.spriteHeight, enemy.size, 0f);
            }
            var boss = Load<BossConfig>("Run/BossConfig.asset");
            AssertTappable(boss.sprite, boss.spriteHeight, boss.size, 0f);
            var mine = Load<MineConfig>("Run/MineConfig.asset");
            AssertTappable(mine.veinSprite, mine.veinSpriteHeight, Vector2.one * mine.veinSize, (mine.veinSpriteHeight - mine.veinSize) * 0.5f);
        }

        private static void AssertTappable(Sprite sprite, float height, Vector2 box, float boxBottom)
        {
            var texture = new Texture2D(2, 2);
            try
            {
                texture.LoadImage(File.ReadAllBytes(AssetDatabase.GetAssetPath(sprite)));
                var pixels = texture.GetPixels32();
                int visible = 0, tappable = 0;
                for (var i = 0; i < pixels.Length; i++)
                {
                    if (pixels[i].a == 0) continue;
                    visible++;
                    var x = ((i % texture.width + 0.5f) / texture.height - 0.5f) * height;
                    var y = (i / texture.width + 0.5f) / texture.height * height;
                    if (Mathf.Abs(x) <= box.x * 0.5f && y >= boxBottom && y <= boxBottom + box.y) tappable++;
                }
                Assert.GreaterOrEqual((float)tappable / visible, 0.9f, $"{sprite.name}: görünen alanın dokunulabilir oranı");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(texture);
            }
        }

        [Test]
        public void EveryArtTexture_FollowsTheImportRulesAndSize()
        {
            var count = 0;
            foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { ArtImportRules.Root.TrimEnd('/') }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                if (!path.EndsWith(".png")) continue;
                count++;
                var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                Assert.AreEqual(TextureImporterType.Sprite, importer.textureType, path);
                Assert.AreEqual(FilterMode.Point, importer.filterMode, path);
                Assert.AreEqual(TextureImporterCompression.Uncompressed, importer.textureCompression, path);
                Assert.IsFalse(importer.mipmapEnabled, path);
                Assert.AreEqual(ArtImportRules.PixelsPerUnit, importer.spritePixelsPerUnit, path);

                var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                var expected = ExpectedSize(Path.GetFileNameWithoutExtension(path), path);
                if (expected != Vector2Int.zero) Assert.AreEqual(expected, new Vector2Int(texture.width, texture.height), path);
            }
            Assert.Greater(count, 0);
        }

        private static Vector2Int ExpectedSize(string name, string path)
        {
            if (name == "palette") return Vector2Int.zero;
            if (path.Contains("/Textures/")) return new Vector2Int(270, 480);
            if (name.StartsWith("ui_") || name == "env_ore_vein") return new Vector2Int(32, 32);
            if (name.StartsWith("chr_") || name.StartsWith("enm_boss")) return new Vector2Int(128, 128);
            return new Vector2Int(64, 64);
        }
    }
}
