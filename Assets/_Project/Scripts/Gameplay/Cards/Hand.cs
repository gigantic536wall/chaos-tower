using ChaosTower.Gameplay.Data;

namespace ChaosTower.Gameplay.Cards
{
    // The two cards of the current move. Risky is null on the first safe-only moves. Safe is selected by default (D5).
    public sealed class Hand
    {
        public PieceData Safe { get; internal set; }
        public PieceData Risky { get; internal set; }
        public int BandIndex { get; internal set; }

        // 0 = safe, 1 = risky.
        public int Selected { get; internal set; }

        public bool HasRisky => Risky != null;
        public bool IsRiskySelected => Selected == 1 && Risky != null;
        public PieceData SelectedPiece => IsRiskySelected ? Risky : Safe;
    }
}
