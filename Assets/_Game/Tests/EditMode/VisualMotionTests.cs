using LastLantern.Combat.Enemies;
using LastLantern.Core.Lantern;
using LastLantern.Events;
using LastLantern.UI;
using LastLantern.Visual;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace LastLantern.Tests.EditMode
{
    /// <summary>Kodla yapılan görsel hareketler: telegraph sprite'ı, yürüme sallanması, fener daralması, sis dokusu.</summary>
    public class VisualMotionTests
    {
        private const string Data = "Assets/_Game/Data/";
        private GameObject _go;

        [TearDown]
        public void TearDown()
        {
            if (_go != null) Object.DestroyImmediate(_go);
        }

        private static T Load<T>(string path) where T : Object
        {
            return AssetDatabase.LoadAssetAtPath<T>(Data + path);
        }

        private EnemyVisual Visual(string enemy)
        {
            var config = Load<EnemyConfig>($"Enemies/{enemy}.asset");
            _go = new GameObject(enemy);
            var visual = _go.AddComponent<EnemyVisual>();
            visual.Init(config.sprite, config.telegraphSprite, config.color, config.spriteHeight, config.size.y,
                Load<SpriteMotionConfig>("Visual/SpriteMotionConfig.asset"), Load<FeedbackConfig>("Run/FeedbackConfig.asset"));
            return visual;
        }

        [Test]
        public void Golem_ShowsTelegraphSprite_OnlyWhileTelegraphing()
        {
            var config = Load<EnemyConfig>("Enemies/enm_mud_golem.asset");
            var visual = Visual("enm_mud_golem");
            Assert.AreEqual(config.sprite, visual.Shown);
            visual.Telegraphing = true;
            visual.Tick(0.1f);
            Assert.AreEqual(config.telegraphSprite, visual.Shown);
            visual.Telegraphing = false;
            visual.Tick(0.1f);
            Assert.AreEqual(config.sprite, visual.Shown);
        }

        [Test]
        public void EnemyWithoutTelegraphSprite_KeepsItsSprite()
        {
            var visual = Visual("enm_bog_wolf");
            var before = visual.Shown;
            visual.Telegraphing = true;
            visual.Tick(0.1f);
            Assert.AreEqual(before, visual.Shown);
        }

        [Test]
        public void MotionNeverMovesTheTapTarget()
        {
            var visual = Visual("enm_bog_wolf");
            visual.FlashHit();
            for (var i = 0; i < 30; i++) visual.Tick(0.05f);
            Assert.AreEqual(Vector3.zero, _go.transform.position);
            Assert.AreEqual(Vector3.one, _go.transform.localScale);
        }

        [Test]
        public void WalkBob_SwaysWhileWalking_AndSettlesToZero()
        {
            var config = Load<WalkFeelConfig>("Visual/WalkFeelConfig.asset");
            var model = new WalkFeelModel(config) { Walking = true };
            float left = 0f, right = 0f;
            for (var i = 0; i < 90; i++)
            {
                model.Tick(1f / 60f);
                left = Mathf.Min(left, model.Hand.x);
                right = Mathf.Max(right, model.Hand.x);
            }
            Assert.Less(left, -config.handBob.x * 0.5f);
            Assert.Greater(right, config.handBob.x * 0.5f);

            model.Walking = false;
            for (var t = 0f; t <= config.settleSeconds + 0.1f; t += 1f / 60f) model.Tick(1f / 60f);
            Assert.AreEqual(0f, model.Weight);
            Assert.AreEqual(0f, model.Hand.x, 1e-5f);
            Assert.AreEqual(0f, model.Screen, 1e-5f);
            Assert.AreEqual(1f, model.Light, 1e-5f);
            Assert.LessOrEqual(Mathf.Abs(model.Hand.y), config.breatheHeight + 1e-5f);
        }

        [Test]
        public void Lantern_NarrowsWithHealth_AndWithBossPhaseThree()
        {
            var config = Load<LanternConfig>("Run/LanternConfig.asset");
            _go = new GameObject("mask");
            _go.SetActive(false);
            var mask = _go.AddComponent<LanternMask>();
            var serialized = new SerializedObject(mask);
            serialized.FindProperty("lanternConfig").objectReferenceValue = config;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            mask.OnHealthChanged(new HeroHealthChanged(40f, 40f));
            Settle(mask);
            Assert.AreEqual(1f, mask.Fraction, 1e-4f);
            mask.OnHealthChanged(new HeroHealthChanged(4f, 40f));
            Settle(mask);
            Assert.AreEqual(config.minRadiusFraction, mask.Fraction, 1e-4f);
            mask.OnHealthChanged(new HeroHealthChanged(40f, 40f));
            mask.OnScaleChanged(new LanternScaleChanged(0.5f));
            Settle(mask);
            Assert.AreEqual(0.5f, mask.Fraction, 1e-4f);
        }

        [Test]
        public void Hurt_FlashesOnce_AndFadesInConfiguredTime()
        {
            var config = Load<LanternConfig>("Run/LanternConfig.asset");
            _go = new GameObject("mask");
            _go.SetActive(false);
            var mask = _go.AddComponent<LanternMask>();
            var serialized = new SerializedObject(mask);
            serialized.FindProperty("lanternConfig").objectReferenceValue = config;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            Assert.AreEqual(0f, mask.Hurt);
            mask.OnHeroDamaged(new HeroDamaged(5f));
            Assert.AreEqual(1f, mask.Hurt, 1e-4f);
            mask.Tick(config.hurtSeconds * 0.5f);
            Assert.AreEqual(0.5f, mask.Hurt, 1e-3f);
            mask.Tick(config.hurtSeconds);
            Assert.AreEqual(0f, mask.Hurt);
        }

        private static void Settle(LanternMask mask)
        {
            for (var i = 0; i < 300; i++) mask.Tick(1f / 60f);
        }

        [Test]
        public void Fog_IsReproducible_AndUsesTheConfiguredSteps()
        {
            var config = Load<RoomVisualConfig>("Visual/RoomVisualConfig.asset");
            var first = FogTexture.Pixels(64, config.fogCells, config.fogOctaves, config.fogSteps, config.fogSeed);
            var second = FogTexture.Pixels(64, config.fogCells, config.fogOctaves, config.fogSteps, config.fogSeed);
            CollectionAssert.AreEqual(first, second);
            var levels = new System.Collections.Generic.HashSet<byte>(first);
            Assert.LessOrEqual(levels.Count, config.fogSteps);
            Assert.Greater(levels.Count, 2);
        }

        [TestCase(1080f, 1920f)]
        [TestCase(1080f, 2340f)]
        [TestCase(1536f, 2048f)]
        public void Background_CoversEveryAspect(float width, float height)
        {
            var content = new Vector2(270f, 480f);
            var scale = ViewFit.Cover(content, new Vector2(width, height));
            Assert.GreaterOrEqual(content.x * scale, width - 0.01f);
            Assert.GreaterOrEqual(content.y * scale, height - 0.01f);
        }
    }
}
