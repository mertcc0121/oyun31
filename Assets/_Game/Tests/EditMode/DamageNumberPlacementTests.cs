using LastLantern.UI;
using NUnit.Framework;
using UnityEngine;

namespace LastLantern.Tests.EditMode
{
    /// <summary>Boss'un hasar sayısı, boss HUD'unun (ad ve can barı) üst kenarının altında başlamaz.</summary>
    public class DamageNumberPlacementTests
    {
        private const float Gap = 0.15f;
        private GameObject _cameraObject;
        private RenderTexture _target;

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_cameraObject);
            Object.DestroyImmediate(_target);
        }

        private Camera NewCamera(int width, int height)
        {
            _target = new RenderTexture(width, height, 0);
            _cameraObject = new GameObject("Camera");
            _cameraObject.transform.SetPositionAndRotation(new Vector3(0f, 1.6f, 0f), Quaternion.Euler(8f, 0f, 0f));
            var camera = _cameraObject.AddComponent<Camera>();
            camera.fieldOfView = 70f;
            camera.targetTexture = _target;
            return camera;
        }

        [TestCase(1080, 1920)]
        [TestCase(1080, 2340)]
        public void StartBelowTheLine_MovesAboveIt_AtTheSameDepthAndColumn(int width, int height)
        {
            var camera = NewCamera(width, height);
            var start = new Vector3(0.2f, 2f, 5.5f);
            var before = camera.WorldToScreenPoint(start);
            var line = before.y + 60f;

            var moved = camera.WorldToScreenPoint(DamageNumberPlacement.AboveScreenLine(camera, start, line, Gap));

            Assert.Greater(moved.y, line + 1f, "sayı çizginin üstünde");
            Assert.AreEqual(before.x, moved.x, 0.5f, "yatayda kaymaz");
            Assert.AreEqual(before.z, moved.z, 0.01f, "boyutu değişmesin diye aynı derinlikte");
        }

        [Test]
        public void Closer_KeepsTheScreenPoint_AndScalesWithDepth()
        {
            var camera = NewCamera(1080, 2340);
            var point = new Vector3(0.2f, 3f, 5.5f);
            var before = camera.WorldToScreenPoint(point);

            var after = camera.WorldToScreenPoint(DamageNumberPlacement.Closer(camera, point, 3f, out var scale));

            Assert.AreEqual(before.x, after.x, 0.5f);
            Assert.AreEqual(before.y, after.y, 0.5f);
            Assert.AreEqual(3f, after.z, 0.01f);
            Assert.AreEqual(3f / before.z, scale, 0.001f);
        }

        [Test]
        public void Closer_LeavesNearPointsAlone()
        {
            var camera = NewCamera(1080, 1920);
            var point = new Vector3(0f, 1.6f, 2f);

            Assert.AreEqual(point, DamageNumberPlacement.Closer(camera, point, 3f, out var scale));
            Assert.AreEqual(1f, scale);
        }

        [Test]
        public void StartAlreadyAboveTheLine_IsUnchanged()
        {
            var camera = NewCamera(1080, 1920);
            var start = new Vector3(0f, 3f, 5.5f);
            var line = camera.WorldToScreenPoint(start).y - 300f;

            Assert.AreEqual(start, DamageNumberPlacement.AboveScreenLine(camera, start, line, Gap));
        }
    }
}
