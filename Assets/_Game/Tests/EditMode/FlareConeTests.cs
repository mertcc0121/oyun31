using LastLantern.Combat.Hero;
using NUnit.Framework;
using UnityEngine;

namespace LastLantern.Tests.EditMode
{
    public class FlareConeTests
    {
        private const float Angle = 60f;
        private const float Range = 6f;

        private static bool Hit(float x, float z)
        {
            return FlareCone.Contains(Vector3.zero, Vector3.forward, new Vector3(x, 0.5f, z), Angle, Range);
        }

        [Test]
        public void StraightAhead_IsInside()
        {
            Assert.IsTrue(Hit(0f, 3f));
        }

        [Test]
        public void BeyondRange_IsOutside()
        {
            Assert.IsFalse(Hit(0f, 6.1f));
        }

        [Test]
        public void AtRangeEdge_IsInside()
        {
            Assert.IsTrue(Hit(0f, 6f));
        }

        [Test]
        public void OutsideAngle_IsOutside()
        {
            // 45° sağda: 30°'lik yarım açının dışında.
            Assert.IsFalse(Hit(2f, 2f));
        }

        [Test]
        public void LaneEnemyAtAttackRange_IsInside()
        {
            // Oda şeridi ±0,8 m, saldırı menzili 1,5 m: atan(0,8/1,5) ≈ 28° < 30°.
            Assert.IsTrue(Hit(0.8f, 1.5f));
        }

        [Test]
        public void Behind_IsOutside()
        {
            Assert.IsFalse(Hit(0f, -1f));
        }
    }
}
