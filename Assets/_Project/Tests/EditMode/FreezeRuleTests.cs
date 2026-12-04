using ChaosTower.Gameplay.Pieces;
using ChaosTower.Gameplay.Tower;
using NUnit.Framework;

namespace ChaosTower.Tests.EditMode
{
    public sealed class FreezeRuleTests
    {
        [Test]
        public void SettledStillPieceBelowFloor_Freezes() =>
            Assert.That(FreezeRule.ShouldFreeze(PieceState.Settled, 3.9f, 2f, 4f, 2f), Is.True);

        [Test]
        public void PieceReachingIntoTheChaosZone_StaysDynamic() =>
            Assert.That(FreezeRule.ShouldFreeze(PieceState.Settled, 4.1f, 5f, 4f, 2f), Is.False);

        [Test]
        public void NotStillLongEnough_StaysDynamic() =>
            Assert.That(FreezeRule.ShouldFreeze(PieceState.Settled, 1f, 1.9f, 4f, 2f), Is.False);

        [TestCase(PieceState.Landed)]
        [TestCase(PieceState.Falling)]
        [TestCase(PieceState.Fallen)]
        [TestCase(PieceState.Frozen)]
        public void OnlySettledPiecesFreeze(PieceState state) =>
            Assert.That(FreezeRule.ShouldFreeze(state, 1f, 10f, 4f, 2f), Is.False);
    }
}
