using ChaosTower.Gameplay.Data;
using ChaosTower.Gameplay.Economy;
using ChaosTower.Gameplay.Pieces;
using ChaosTower.Gameplay.Records;
using ChaosTower.Gameplay.Save;
using ChaosTower.Gameplay.Tower;
using NUnit.Framework;
using UnityEngine;

namespace ChaosTower.Tests.PlayMode
{
    // Ф4.4: coins per settled piece by card, exactly once even if the piece moves and settles again; record bonus.
    public sealed class RunScoreTests
    {
        private GameHarness _game;
        private GameProgress _progress;
        private EconomyService _economy;
        private RecordService _records;
        private TowerService _tower;
        private RunScore _score;

        [SetUp]
        public void SetUp()
        {
            _game = new GameHarness();
            _progress = new GameProgress();
            _economy = new EconomyService(_progress);
            _records = new RecordService(_progress);
            _tower = new TowerService(_game.Pieces, _game.Config.run);
            _score = new RunScore(_game.Pieces, _tower, _economy, _records, _game.Config.economy, _progress);
            _game.OnFrame += _tower.Tick;
        }

        [TearDown]
        public void TearDown()
        {
            _score.Dispose();
            _game.Dispose();
        }

        [Test]
        public void SafeAndRiskyCards_Earn1And3()
        {
            _score.StartRun();
            DropOnCard("cube", PieceClass.Safe, 0f);
            _game.Run(2f);
            DropOnCard("plate", PieceClass.Risky, 1f + 0.1f);
            _game.Run(2f);

            Assert.That(_score.RunCoins, Is.EqualTo(_game.Config.economy.safeCoins + _game.Config.economy.riskyCoins));
            Assert.That(_economy.Coins, Is.EqualTo(_score.RunCoins));
            Assert.That(_progress.stats.riskyPlaced, Is.EqualTo(1));
        }

        [Test]
        public void PieceThatMovesAndSettlesAgain_IsPaidOnce()
        {
            _score.StartRun();
            Piece piece = DropOnCard("cube", PieceClass.Safe, 0f);
            _game.Run(2f);
            piece.Body.linearVelocity = new Vector2(1.5f, 0f); // pushed: unsettles, then settles again
            _game.Run(3f);

            Assert.That(piece.State, Is.EqualTo(PieceState.Settled));
            Assert.That(_score.RunCoins, Is.EqualTo(_game.Config.economy.safeCoins));
        }

        [Test]
        public void BeatingTheRecord_AddsBonusOnce()
        {
            _progress.bestHeightCm = 150;
            _score.StartRun();
            DropOnCard("cube", PieceClass.Safe, 0f);
            _game.Run(2f);
            DropOnCard("cube", PieceClass.Safe, 1.05f);
            _game.Run(2f);
            DropOnCard("cube", PieceClass.Safe, 2.1f);
            _game.Run(2f);

            int expected = 3 * _game.Config.economy.safeCoins + _game.Config.economy.recordBonus;
            Assert.That(_score.RunCoins, Is.EqualTo(expected));
            Assert.That(_records.BestHeightCm, Is.GreaterThan(290));
        }

        [Test]
        public void AfterStopRun_NothingIsEarned()
        {
            _score.StartRun();
            _score.StopRun();
            DropOnCard("cube", PieceClass.Risky, 0f);
            _game.Run(2f);
            Assert.That(_economy.Coins, Is.EqualTo(0));
        }

        private Piece DropOnCard(string id, PieceClass card, float bottomY)
        {
            Piece piece = _game.Drop(id, 0f, bottomY);
            piece.SetCard(card);
            return piece;
        }
    }
}
