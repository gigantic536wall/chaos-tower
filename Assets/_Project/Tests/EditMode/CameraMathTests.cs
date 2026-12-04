using ChaosTower.Gameplay.Cameras;
using ChaosTower.Gameplay.Data;
using NUnit.Framework;
using UnityEngine;

namespace ChaosTower.Tests.EditMode
{
    public sealed class CameraMathTests
    {
        private CameraConfig _config;

        [SetUp]
        public void SetUp() => _config = ScriptableObject.CreateInstance<CameraConfig>();

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_config);

        [TestCase(9f / 19.5f)] // phone portrait
        [TestCase(9f / 21f)]
        [TestCase(3f / 4f)]
        [TestCase(16f / 9f)] // PC landscape
        [TestCase(21f / 9f)]
        public void Frame_IsAtLeast10mWide_InAnyOrientation(float aspect)
        {
            float size = CameraMath.OrthographicSize(aspect, _config);
            float width = 2f * size * aspect;
            Assert.That(width, Is.GreaterThanOrEqualTo(_config.minWorldWidth - 1e-4f));
            Assert.That(2f * size, Is.GreaterThanOrEqualTo(_config.minWorldHeight - 1e-4f));
        }

        [Test]
        public void Portrait_IsLimitedByWidth()
        {
            float aspect = 9f / 19.5f;
            float size = CameraMath.OrthographicSize(aspect, _config);
            Assert.That(2f * size * aspect, Is.EqualTo(10f).Within(1e-4f));
        }

        [Test]
        public void LowTower_KeepsPlatformAtItsScreenFraction()
        {
            float size = 10f;
            float y = CameraMath.TargetY(0f, size, _config);
            float platformFraction = (0f - (y - size)) / (2f * size);
            Assert.That(platformFraction, Is.EqualTo(_config.platformScreenY).Within(1e-4f));
        }

        [Test]
        public void HighTower_IsHeldAtTopAnchor()
        {
            float size = 10f;
            float top = 40f;
            float y = CameraMath.TargetY(top, size, _config);
            float topFraction = (top - (y - size)) / (2f * size);
            Assert.That(topFraction, Is.EqualTo(_config.topAnchor).Within(1e-4f));
        }

        [Test]
        public void Collapse_ZoomsOutAtLeastByFactor()
        {
            float size = CameraMath.CollapseSize(2f, 10f, _config);
            Assert.That(size, Is.GreaterThanOrEqualTo(10f * _config.collapseZoomOut - 1e-4f));
        }

        [Test]
        public void Collapse_ShowsTheWholeTallTower()
        {
            float top = 80f;
            float size = CameraMath.CollapseSize(top, 10f, _config);
            float y = CameraMath.PlatformAnchoredY(size, _config);
            Assert.That(y - size, Is.LessThanOrEqualTo(0f), "платформа в кадре");
            Assert.That(y + size, Is.GreaterThanOrEqualTo(top), "вершина в кадре");
        }
    }
}
