using ChaosTower.Gameplay.Data;
using NUnit.Framework;
using UnityEngine;

namespace ChaosTower.Tests.EditMode
{
    // Ф8.3: the zone by height and the 3 m blend into it.
    public sealed class SkyConfigTests
    {
        private SkyConfig _sky;

        [SetUp]
        public void SetUp() => _sky = ScriptableObject.CreateInstance<SkyConfig>();

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_sky);

        [Test]
        public void ZoneAt_FollowsTheBoundaries()
        {
            Assert.That(_sky.ZoneAt(0f), Is.EqualTo(0));
            Assert.That(_sky.ZoneAt(11.99f), Is.EqualTo(0));
            Assert.That(_sky.ZoneAt(12f), Is.EqualTo(1));
            Assert.That(_sky.ZoneAt(30f), Is.EqualTo(2));
            Assert.That(_sky.ZoneAt(200f), Is.EqualTo(3));
        }

        [Test]
        public void Colors_BlendOverThreeMetresAboveTheBoundary()
        {
            _sky.ColorsAt(12f, out Color atStart, out _);
            _sky.ColorsAt(13.5f, out Color halfway, out _);
            _sky.ColorsAt(15f, out Color done, out _);

            Assert.That(atStart, Is.EqualTo(_sky.zones[0].topColor));
            Assert.That(halfway, Is.EqualTo(Color.Lerp(_sky.zones[0].topColor, _sky.zones[1].topColor, 0.5f)));
            Assert.That(done, Is.EqualTo(_sky.zones[1].topColor));
        }
    }
}
