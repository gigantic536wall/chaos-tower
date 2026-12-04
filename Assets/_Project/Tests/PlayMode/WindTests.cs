using ChaosTower.Core.Random;
using ChaosTower.Gameplay.Pieces;
using ChaosTower.Gameplay.Wind;
using NUnit.Framework;
using UnityEngine;

namespace ChaosTower.Tests.PlayMode
{
    // Ф4.3: the wind drifts the falling piece by ½·a·t² (± 10 cm) and leaves landed pieces alone.
    public sealed class WindTests
    {
        private GameHarness _game;
        private WindService _wind;

        [SetUp]
        public void SetUp()
        {
            _game = new GameHarness();
            _wind = new WindService(_game.Physics, _game.Config.difficulty);
        }

        [TearDown]
        public void TearDown()
        {
            _wind.Dispose();
            _game.Dispose();
        }

        [TestCase(3f)]
        [TestCase(-4.5f)]
        public void FallFrom3m_DriftsByHalfATSquared(float acceleration)
        {
            _wind.Set(2, acceleration);
            Piece piece = _game.Drop("cube", 0f, 3f);
            _wind.SetTarget(piece);
            float startX = piece.Body.position.x;

            while (!piece.HasTouched && _game.Physics.SimulatedSeconds < 3f)
                _game.Run(GameHarness.Frame);

            float t = Mathf.Sqrt(2f * 3f / Mathf.Abs(_game.Config.physics.gravity.y));
            float expected = 0.5f * acceleration * t * t;
            Assert.That(piece.Body.position.x - startX, Is.EqualTo(expected).Within(0.1f));
        }

        [Test]
        public void LandedPiece_IsNotPushed()
        {
            Piece landed = _game.Drop("cube", 0f, 0f);
            _game.Run(1f);
            Vector2 before = landed.Body.position;

            _wind.Set(3, 4.5f);
            _wind.SetTarget(landed);
            _game.Run(2f);

            Assert.That(Vector2.Distance(landed.Body.position, before), Is.LessThan(0.005f));
        }

        [Test]
        public void Roll_IsCalmBelow12m_AndInRangeAbove()
        {
            var random = new SeededRandom(9);
            _wind.Roll(0, random);
            Assert.That(_wind.Level, Is.EqualTo(0));
            Assert.That(_wind.Acceleration, Is.EqualTo(0f));

            for (int i = 0; i < 200; i++)
            {
                _wind.Roll(3, random);
                float a = Mathf.Abs(_wind.Acceleration);
                Assert.That(a, Is.InRange(2.25f - 1e-4f, 4.5f + 1e-4f));
            }
        }

        [Test]
        public void Roll_SameSeed_SameWind()
        {
            var a = new SeededRandom(77);
            var b = new SeededRandom(77);
            for (int i = 0; i < 20; i++)
            {
                _wind.Roll(2, a);
                float first = _wind.Acceleration;
                _wind.Roll(2, b);
                Assert.That(_wind.Acceleration, Is.EqualTo(first));
            }
        }
    }
}
