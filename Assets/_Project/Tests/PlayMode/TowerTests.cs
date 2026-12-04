using System.Collections.Generic;
using ChaosTower.Gameplay.Pieces;
using ChaosTower.Gameplay.Tower;
using NUnit.Framework;
using UnityEngine;

namespace ChaosTower.Tests.PlayMode
{
    // Ф3.2–3.3: height from settled pieces, the chaos zone keeps ≤ 30 dynamic bodies at 100 m, frozen pieces hold.
    public sealed class TowerTests
    {
        private GameHarness _game;
        private TowerService _tower;

        [SetUp]
        public void SetUp()
        {
            _game = new GameHarness(prewarmPerPiece: 2);
            _tower = new TowerService(_game.Pieces, _game.Config.run);
            _game.OnFrame += _tower.Tick;
        }

        [TearDown]
        public void TearDown() => _game.Dispose();

        [Test]
        public void Height_CountsSettledPiecesOnly()
        {
            var heights = new List<int>();
            _tower.HeightChanged += heights.Add;

            _game.Drop("cube", 0f, 3f);
            _game.Run(0.4f);
            Assert.That(_tower.HeightCm, Is.EqualTo(0), "пока фигура не устояла, высота не растёт");

            _game.Run(2.5f);
            Assert.That(_tower.HeightCm, Is.InRange(98, 101));
            Assert.That(_tower.BestHeightCm, Is.EqualTo(_tower.HeightCm));
            Assert.That(heights.Count, Is.GreaterThan(0));
        }

        [Test]
        public void Tower100m_HasAtMost30DynamicBodies()
        {
            // Like a real run: one piece at a time, so the chaos zone freezes the bottom while the tower grows.
            int maxDynamic = 0;
            for (int i = 0; i < 100; i++)
            {
                _game.Drop("cube", 0f, i);
                _game.Run(0.6f);
                maxDynamic = Mathf.Max(maxDynamic, _game.Pieces.DynamicCount);
            }
            _game.Run(3f);
            Assert.That(maxDynamic, Is.LessThanOrEqualTo(30), "динамических тел за всё время роста");

            Assert.That(_tower.Top, Is.GreaterThan(95f), "башня устояла");
            Assert.That(_game.Pieces.DynamicCount, Is.LessThanOrEqualTo(30));
            int frozen = 0;
            foreach (Piece piece in _game.Pieces.Active)
                if (piece.State == PieceState.Frozen)
                {
                    frozen++;
                    Assert.That(piece.Body.bodyType, Is.EqualTo(RigidbodyType2D.Static));
                }
            Assert.That(frozen, Is.GreaterThanOrEqualTo(90));
        }

        [Test]
        public void FrozenPieces_DoNotMoveWhenHitFromAbove()
        {
            StackCubes(8);
            _game.Run(3f);
            _tower.FreezeAll();
            var before = new List<Vector2>();
            foreach (Piece piece in _game.Pieces.Active)
                before.Add(piece.Body.position);

            _game.Drop("beam", 0.6f, _tower.Top + 3f);
            _game.Run(3f);

            for (int i = 0; i < before.Count; i++)
                Assert.That(Vector2.Distance(_game.Pieces.Active[i].Body.position, before[i]), Is.LessThan(1e-4f));
        }

        [Test]
        public void ResetRun_ClearsHeightAndBest()
        {
            StackCubes(3);
            _game.Run(3f);
            _game.Pieces.ReleaseAll();
            _tower.ResetRun();
            Assert.That(_tower.HeightCm, Is.EqualTo(0));
            Assert.That(_tower.BestHeightCm, Is.EqualTo(0));
            Assert.That(_tower.Top, Is.EqualTo(0f));
        }

        // A column of 1 m cubes resting exactly on each other (the debug tower does the same).
        private void StackCubes(int count)
        {
            for (int i = 0; i < count; i++)
                _game.Drop("cube", 0f, i);
        }
    }
}
