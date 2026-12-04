using ChaosTower.Gameplay.Pieces;
using NUnit.Framework;

namespace ChaosTower.Tests.PlayMode
{
    // Ф3.1: Landed → Settled, Fallen exactly once, fallen pieces go back to the pool.
    public sealed class PieceLifecycleTests
    {
        private GameHarness _game;

        [SetUp]
        public void SetUp() => _game = new GameHarness();

        [TearDown]
        public void TearDown() => _game.Dispose();

        [Test]
        public void PieceOnPlatform_LandsThenSettles_Once()
        {
            int landed = 0, settled = 0;
            _game.Pieces.PieceLanded += _ => landed++;
            _game.Pieces.PieceSettled += _ => settled++;

            Piece piece = _game.Drop("cube", 0f, 3f);
            _game.Run(3f);

            Assert.That(piece.State, Is.EqualTo(PieceState.Settled));
            Assert.That(landed, Is.EqualTo(1));
            Assert.That(settled, Is.EqualTo(1));
            Assert.That(_game.Pieces.HighestTop, Is.EqualTo(1f).Within(0.02f));
        }

        [Test]
        public void PieceBesideThePlatform_FallsExactlyOnce_AndIsRecycled()
        {
            int fallen = 0;
            _game.Pieces.PieceFallen += _ => fallen++;

            Piece piece = _game.Drop("cube", _game.Config.run.platformWidth, 3f); // fully outside the 6 m platform
            _game.Run(1.5f);
            Assert.That(fallen, Is.EqualTo(1));
            Assert.That(piece.State, Is.EqualTo(PieceState.Fallen));

            _game.Run(_game.Config.run.fallenRecycleAfter + 0.5f);
            Assert.That(fallen, Is.EqualTo(1), "падение засчитывается один раз");
            Assert.That(_game.Pieces.Active.Count, Is.EqualTo(0));
            Assert.That(piece.State, Is.EqualTo(PieceState.Pooled));
        }

        [Test]
        public void PieceOnTopOfAnother_Settles_AndRaisesTheTop()
        {
            _game.Drop("plate", 0f, 2f);
            _game.Run(2f);
            _game.Drop("cube", 0f, 3.5f);
            _game.Run(3f);
            Assert.That(_game.Pieces.HighestTop, Is.EqualTo(1.5f).Within(0.03f));
        }

        [Test]
        public void ReleaseAll_EmptiesTheTower()
        {
            _game.Drop("cube", 0f, 3f);
            _game.Drop("cube", 0f, 5f);
            _game.Run(2f);
            _game.Pieces.ReleaseAll();
            Assert.That(_game.Pieces.Active.Count, Is.EqualTo(0));
            Assert.That(_game.Pieces.HighestTop, Is.EqualTo(0f));
        }
    }
}
