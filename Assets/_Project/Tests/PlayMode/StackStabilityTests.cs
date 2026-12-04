using ChaosTower.Gameplay.Pieces;
using ChaosTower.Gameplay.Tower;
using NUnit.Framework;
using UnityEngine;

namespace ChaosTower.Tests.PlayMode
{
    // Ф3.6 acceptance (D20): whatever stays dynamic (the chaos zone, 6 m) stands by itself, and a 30-piece tower built
    // the way a run builds it stands 60 s with its top moving less than 2 cm. A pure-physics column of 30 bodies is
    // beyond Box2D at our step (it leans and falls even without our code), which is why D3 freezes the bottom.
    public sealed class StackStabilityTests
    {
        private const float MaxDrift = 0.02f;

        private GameHarness _game;

        [SetUp]
        public void SetUp() => _game = new GameHarness(prewarmPerPiece: 2);

        [TearDown]
        public void TearDown() => _game.Dispose();

        [Test]
        public void DynamicColumnTallerThanChaosZone_Stands60s()
        {
            // 10 cubes arriving one by one like in a run, all dynamic (no tower service, so nothing freezes).
            int count = Mathf.CeilToInt(_game.Config.run.chaosZone) + 4;
            Piece top = null;
            for (int i = 0; i < count; i++)
            {
                top = _game.Drop("cube", 0f, i);
                _game.Run(0.6f);
            }
            _game.Run(1f);
            Vector2 start = top.Body.position;

            _game.Run(60f);

            AssertDrift(top, start);
            Assert.That(_game.Pieces.Active.Count, Is.EqualTo(count), "ни один кубик не упал");
        }

        [Test]
        public void Tower30_BuiltLikeARun_Stands60s()
        {
            var tower = new TowerService(_game.Pieces, _game.Config.run);
            _game.OnFrame += tower.Tick;
            Piece top = null;
            for (int i = 0; i < 30; i++)
            {
                top = _game.Drop("cube", 0f, i);
                _game.Run(0.6f);
            }
            _game.Run(3f);
            Vector2 start = top.Body.position;

            _game.Run(60f);

            AssertDrift(top, start);
            Assert.That(tower.HeightCm, Is.InRange(2980, 3060), "30 кубиков + зазоры контактов Box2D");
        }

        [Test]
        public void MixedPyramid_DoesNotCreep()
        {
            _game.Drop("bar", 0f, 0f);
            _game.Drop("brick", -0.2f, 1f);
            _game.Drop("plate", 0.1f, 1.75f);
            _game.Drop("cube", 0f, 2.25f);
            Piece top = _game.Drop("trapezoid", 0f, 3.25f);
            _game.Run(2f);
            Vector2 start = top.Body.position;

            _game.Run(30f);

            AssertDrift(top, start);
        }

        private static void AssertDrift(Piece top, Vector2 start)
        {
            float drift = Vector2.Distance(top.Body.position, start);
            Assert.That(drift, Is.LessThan(MaxDrift), $"вершина сместилась на {drift * 100f:0.0} см");
        }
    }
}
