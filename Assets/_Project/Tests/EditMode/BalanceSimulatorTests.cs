using System.Collections.Generic;
using ChaosTower.Gameplay.Balance;
using ChaosTower.Gameplay.Data;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace ChaosTower.Tests.EditMode
{
    // Ф4.6: the balance targets of the plan hold on the current data (Docs/GAME_DESIGN.md → «Цели баланса»).
    public sealed class BalanceSimulatorTests
    {
        private const int Players = 4000;

        private static List<BalanceReport> _reports;

        [OneTimeSetUp]
        public void Simulate()
        {
            var config = AssetDatabase.LoadAssetAtPath<GameConfig>("Assets/_Project/Data/Config/GameConfig.asset");
            var simulator = new BalanceSimulator(config.difficulty, config.economy, config.run, config.balanceModel);
            _reports = simulator.Run(seed: 2026, playersPerType: Players);
            Debug.Log("[Balance]\n" + string.Join("\n", _reports));
        }

        private static BalanceReport Novice => _reports[0];
        private static BalanceReport Average => _reports[1];
        private static BalanceReport Expert => _reports[2];

        [Test]
        public void AveragePlayer_MedianRunIs1_5To3Minutes() =>
            Assert.That(Average.MedianRunSeconds / 60f, Is.InRange(1.5f, 3f));

        [Test]
        public void AveragePlayer_GetsFirstSkinByFourthRun() =>
            Assert.That(Average.MedianFirstSkinRun, Is.LessThanOrEqualTo(4f));

        [Test]
        public void ExpertPlayer_ReachesSpaceIn2To10PercentOfRuns() =>
            Assert.That(Expert.SpaceRunShare, Is.InRange(0.02f, 0.10f));

        [Test]
        public void BetterPlayers_BuildHigherAndEarnMore()
        {
            Assert.That(Average.MeanRecordAfterRuns, Is.GreaterThan(Novice.MeanRecordAfterRuns));
            Assert.That(Expert.MeanRecordAfterRuns, Is.GreaterThan(Average.MeanRecordAfterRuns));
            Assert.That(Expert.MeanCoinsPerRun, Is.GreaterThan(Novice.MeanCoinsPerRun));
        }

        [Test]
        public void SameSeed_SameResult()
        {
            var config = AssetDatabase.LoadAssetAtPath<GameConfig>("Assets/_Project/Data/Config/GameConfig.asset");
            var simulator = new BalanceSimulator(config.difficulty, config.economy, config.run, config.balanceModel);
            List<BalanceReport> again = simulator.Run(seed: 2026, playersPerType: Players);
            Assert.That(again[1].MeanCoinsPerRun, Is.EqualTo(Average.MeanCoinsPerRun));
        }
    }
}
