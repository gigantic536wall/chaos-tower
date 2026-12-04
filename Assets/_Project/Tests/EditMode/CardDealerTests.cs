using ChaosTower.Core.Random;
using ChaosTower.Gameplay.Cards;
using ChaosTower.Gameplay.Data;
using NUnit.Framework;
using UnityEditor;

namespace ChaosTower.Tests.EditMode
{
    public sealed class CardDealerTests
    {
        private GameConfig _config;
        private CardDealer _dealer;

        [SetUp]
        public void SetUp()
        {
            _config = AssetDatabase.LoadAssetAtPath<GameConfig>("Assets/_Project/Data/Config/GameConfig.asset");
            _dealer = new CardDealer(_config.difficulty, _config.run);
            _dealer.StartRun();
        }

        [Test]
        public void FirstMoves_AreSafeOnly_ThenRiskyAppears()
        {
            var random = new SeededRandom(1);
            for (int i = 0; i < _config.run.safeOnlyMoves; i++)
                Assert.That(_dealer.Deal(0f, random).HasRisky, Is.False, "ход " + (i + 1));
            Hand hand = _dealer.Deal(0f, random);
            Assert.That(hand.HasRisky, Is.True);
            Assert.That(hand.Risky.pieceClass, Is.EqualTo(PieceClass.Risky));
        }

        [Test]
        public void SafeCard_IsSelectedByDefault()
        {
            var random = new SeededRandom(2);
            for (int i = 0; i < 8; i++)
            {
                Hand hand = _dealer.Deal(0f, random);
                Assert.That(hand.Selected, Is.EqualTo(0));
                Assert.That(hand.SelectedPiece, Is.SameAs(hand.Safe));
            }
        }

        [Test]
        public void Select_SwitchesOnlyToExistingCard()
        {
            var random = new SeededRandom(3);
            _dealer.Deal(0f, random);
            Assert.That(_dealer.Select(1), Is.False, "рискованной ещё нет");

            for (int i = 0; i < _config.run.safeOnlyMoves; i++)
                _dealer.Deal(0f, random);
            Assert.That(_dealer.Select(1), Is.True);
            Assert.That(_dealer.Hand.SelectedPiece, Is.SameAs(_dealer.Hand.Risky));
            Assert.That(_dealer.Select(0), Is.True);
            Assert.That(_dealer.Hand.IsRiskySelected, Is.False);
        }

        [Test]
        public void SameSeed_DealsTheSameSequence()
        {
            string a = Sequence(42), b = Sequence(42), c = Sequence(43);
            Assert.That(a, Is.EqualTo(b));
            Assert.That(a, Is.Not.EqualTo(c));
        }

        [Test]
        public void SafeCards_At25m_Are15PercentAwkward_Within2Percent()
        {
            var random = new SeededRandom(2026);
            for (int i = 0; i < _config.run.safeOnlyMoves; i++)
                _dealer.Deal(0f, random);
            int awkward = 0;
            const int count = 10000;
            for (int i = 0; i < count; i++)
                if (_dealer.Deal(30f, random).Safe.pieceClass == PieceClass.Risky)
                    awkward++;
            Assert.That(awkward / (float)count, Is.EqualTo(0.15f).Within(0.02f));
        }

        [Test]
        public void Hand_ReportsTheBandOfTheHeight()
        {
            var random = new SeededRandom(5);
            Assert.That(_dealer.Deal(13f, random).BandIndex, Is.EqualTo(1));
            Assert.That(_dealer.Deal(41f, random).BandIndex, Is.EqualTo(3));
        }

        private string Sequence(ulong seed)
        {
            var dealer = new CardDealer(_config.difficulty, _config.run);
            dealer.StartRun();
            var random = new SeededRandom(seed);
            var result = new System.Text.StringBuilder();
            for (int i = 0; i < 40; i++)
            {
                Hand hand = dealer.Deal(i * 1.2f, random);
                result.Append(hand.Safe.id).Append('/').Append(hand.Risky != null ? hand.Risky.id : "-").Append(' ');
            }
            return result.ToString();
        }
    }
}
