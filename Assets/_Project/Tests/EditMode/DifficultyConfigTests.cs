using ChaosTower.Gameplay.Data;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace ChaosTower.Tests.EditMode
{
    public sealed class DifficultyConfigTests
    {
        private DifficultyConfig _difficulty;

        [SetUp]
        public void SetUp() =>
            _difficulty = AssetDatabase.LoadAssetAtPath<GameConfig>("Assets/_Project/Data/Config/GameConfig.asset").difficulty;

        [TestCase(0f, 0)]
        [TestCase(11.99f, 0)]
        [TestCase(12f, 1)]
        [TestCase(24.9f, 1)]
        [TestCase(25f, 2)]
        [TestCase(40f, 3)]
        [TestCase(250f, 3)]
        public void BandFor_PicksBandByHeight(float height, int expected) =>
            Assert.That(_difficulty.BandIndexFor(height), Is.EqualTo(expected));

        [Test]
        public void Wind_StartsAt12m_AndGrowsByLevel()
        {
            Assert.That(_difficulty.BandFor(5f).windLevel, Is.EqualTo(0));
            Assert.That(_difficulty.BandFor(12f).windLevel, Is.EqualTo(1));
            Assert.That(_difficulty.BandFor(25f).windLevel, Is.EqualTo(2));
            Assert.That(_difficulty.BandFor(40f).windLevel, Is.EqualTo(3));
        }

        [Test]
        public void WindAccel_IsBetweenMinAndMaxOfTheLevel()
        {
            DifficultyConfig.Band band = _difficulty.BandFor(25f); // level 2 → up to 3 m/s²
            Assert.That(_difficulty.WindAccel(band, 0f), Is.EqualTo(1.5f).Within(1e-4f));
            Assert.That(_difficulty.WindAccel(band, 0.999f), Is.EqualTo(3f).Within(0.01f));
            Assert.That(_difficulty.WindAccel(_difficulty.BandFor(0f), 0.5f), Is.EqualTo(0f));
        }

        [TestCase(0f, 0f)]
        [TestCase(12f, 0f)]
        [TestCase(25f, 0.15f)]
        [TestCase(40f, 0.30f)]
        public void SafePool_AwkwardShareMatchesThePlan(float height, float expected)
        {
            int total = 0, awkward = 0;
            foreach (WeightedPiece entry in _difficulty.BandFor(height).safePool)
            {
                total += entry.weight;
                if (entry.piece.pieceClass == PieceClass.Risky)
                    awkward += entry.weight;
            }
            Assert.That(awkward / (float)total, Is.EqualTo(expected).Within(0.01f));
        }

        [Test]
        public void RiskyPool_HasOnlyRiskyPieces()
        {
            foreach (DifficultyConfig.Band band in _difficulty.bands)
                foreach (WeightedPiece entry in band.riskyPool)
                    Assert.That(entry.piece.pieceClass, Is.EqualTo(PieceClass.Risky), entry.piece.id);
        }
    }
}
