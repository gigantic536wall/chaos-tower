using System.Collections.Generic;
using ChaosTower.Gameplay.Cards;
using ChaosTower.Gameplay.Economy;
using ChaosTower.Gameplay.Pieces;
using ChaosTower.Gameplay.Records;
using ChaosTower.Gameplay.Run;
using ChaosTower.Gameplay.Save;
using ChaosTower.Gameplay.Tower;
using ChaosTower.Gameplay.Wind;
using NUnit.Framework;

namespace ChaosTower.Tests.PlayMode
{
    // Ф3.4: a fallen piece costs exactly one heart, the third one starts the collapse; Ф7.3: then the revive offer
    // (timer, hold for the ad, revive once per run), then Results; restart resets.
    public sealed class RunControllerTests
    {
        private GameHarness _game;
        private TowerService _tower;
        private RunController _run;
        private WindService _wind;
        private RunScore _score;
        private List<RunState> _states;

        [SetUp]
        public void SetUp()
        {
            _game = new GameHarness();
            _tower = new TowerService(_game.Pieces, _game.Config.run);
            var progress = new GameProgress();
            _wind = new WindService(_game.Physics, _game.Config.difficulty);
            _score = new RunScore(_game.Pieces, _tower, new EconomyService(progress), new RecordService(progress),
                _game.Config.economy, progress);
            _run = new RunController(_game.Pieces, _tower, _game.Physics, _game.Config.run,
                new CardDealer(_game.Config.difficulty, _game.Config.run), _wind, _score, progress.stats);
            _game.OnFrame += _tower.Tick;
            _game.OnFrame += _run.Tick;
            _states = new List<RunState>();
            _run.StateChanged += _states.Add;
            _run.StartRun();
        }

        [TearDown]
        public void TearDown()
        {
            _run.Dispose();
            _score.Dispose();
            _wind.Dispose();
            _game.Dispose();
        }

        [Test]
        public void GoToMenu_ClearsTheTower()
        {
            _game.Drop("cube", 0f, 3f);
            _game.Run(2f);
            _run.GoToMenu();
            Assert.That(_run.State, Is.EqualTo(RunState.Menu));
            Assert.That(_game.Pieces.Active.Count, Is.EqualTo(0));
        }

        [Test]
        public void SameSeed_GivesTheSameRunRandom()
        {
            _run.StartRun(123);
            uint first = _run.Random.NextUInt();
            _run.StartRun(123);
            Assert.That(_run.Random.NextUInt(), Is.EqualTo(first));
            Assert.That(_run.Seed, Is.EqualTo(123UL));
        }

        [Test]
        public void StartRun_IsPlaying_WithFullHearts()
        {
            Assert.That(_run.State, Is.EqualTo(RunState.Playing));
            Assert.That(_run.Hearts, Is.EqualTo(_game.Config.run.hearts));
        }

        [Test]
        public void FallenPiece_CostsOneHeart_AndSlowsPhysicsBriefly()
        {
            DropBesidePlatform();
            _game.Run(1.2f);

            Assert.That(_run.Hearts, Is.EqualTo(_game.Config.run.hearts - 1));
            Assert.That(_run.State, Is.EqualTo(RunState.Playing));

            _game.Run(_game.Config.run.fallSlowMo + 0.1f);
            Assert.That(_game.Physics.TimeScale, Is.EqualTo(1f), "замедление закончилось");
        }

        [Test]
        public void ThirdFall_Collapses_OffersRevive_TimerLeadsToResults()
        {
            LoseAllHearts();

            Assert.That(_run.Hearts, Is.EqualTo(0));
            Assert.That(_states, Does.Contain(RunState.Collapse));

            _game.Run(_game.Config.run.collapseSeconds + 0.1f);
            Assert.That(_run.State, Is.EqualTo(RunState.ReviveOffer));
            Assert.That(_game.Physics.TimeScale, Is.EqualTo(1f));

            _game.Run(_game.Config.run.reviveOfferSeconds + 0.1f);
            Assert.That(_run.State, Is.EqualTo(RunState.Results), "Таймер истёк — итоги");
        }

        [Test]
        public void HeldOffer_WaitsForTheAd()
        {
            LoseAllHearts();
            _game.Run(_game.Config.run.collapseSeconds + 0.1f);
            _run.HoldReviveOffer();
            _game.Run(_game.Config.run.reviveOfferSeconds * 2f);
            Assert.That(_run.State, Is.EqualTo(RunState.ReviveOffer));
            _run.DeclineRevive();
            Assert.That(_run.State, Is.EqualTo(RunState.Results));
        }

        [Test]
        public void Revive_FreezesTheTower_GivesHearts_OncePerRun()
        {
            Piece standing = _game.Drop("cube", 0f, 0.05f);
            _game.Run(1.5f);
            LoseAllHearts();
            _game.Run(_game.Config.run.collapseSeconds + 0.1f);

            _run.Revive();

            Assert.That(_run.State, Is.EqualTo(RunState.Playing));
            Assert.That(_run.Hearts, Is.EqualTo(_game.Config.run.reviveHearts));
            Assert.That(standing.State, Is.EqualTo(PieceState.Frozen), "Башня на платформе застыла");

            LoseAllHearts(_game.Config.run.reviveHearts);
            _game.Run(_game.Config.run.collapseSeconds + 0.1f);
            Assert.That(_run.State, Is.EqualTo(RunState.Results), "Второго предложения нет");
        }

        [Test]
        public void Revive_DropsDebrisBesideThePlatform()
        {
            LoseAllHearts();
            // Debris resting beside the platform edge (a ledge that is not part of the tower).
            var ledge = new UnityEngine.GameObject("Ledge");
            ledge.transform.position = new UnityEngine.Vector3(_game.Config.run.platformWidth, -0.3f, 0f);
            ledge.AddComponent<UnityEngine.BoxCollider2D>().size = new UnityEngine.Vector2(2f, 0.2f);
            Piece debris = _game.Drop("cube", _game.Config.run.platformWidth, 0f);
            _game.Run(_game.Config.run.collapseSeconds + 0.1f);

            _run.Revive();

            Assert.That(debris.State, Is.EqualTo(PieceState.Fallen));
            UnityEngine.Object.DestroyImmediate(ledge);
        }

        [Test]
        public void FallsAfterCollapse_DoNotCostHearts()
        {
            for (int i = 0; i < 3; i++)
            {
                DropBesidePlatform();
                _game.Run(1.5f);
            }
            DropBesidePlatform();
            _game.Run(2f);
            Assert.That(_run.Hearts, Is.EqualTo(0));
        }

        [Test]
        public void StartRun_AfterResults_ResetsTowerAndHearts()
        {
            _game.Drop("cube", 0f, 3f);
            _game.Run(3f);
            for (int i = 0; i < 3; i++)
            {
                DropBesidePlatform();
                _game.Run(1.5f);
            }
            _game.Run(2f);

            _run.StartRun();
            Assert.That(_run.State, Is.EqualTo(RunState.Playing));
            Assert.That(_run.Hearts, Is.EqualTo(_game.Config.run.hearts));
            Assert.That(_game.Pieces.Active.Count, Is.EqualTo(0));
            Assert.That(_tower.HeightCm, Is.EqualTo(0));
        }

        private void DropBesidePlatform() => _game.Drop("cube", _game.Config.run.platformWidth, 3f);

        private void LoseAllHearts(int hearts = 0)
        {
            int count = hearts > 0 ? hearts : _run.Hearts;
            for (int i = 0; i < count; i++)
            {
                DropBesidePlatform();
                _game.Run(1.5f);
            }
        }
    }
}
