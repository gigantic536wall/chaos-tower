using System;

namespace ChaosTower.Gameplay.Data
{
    // A piece in a card pool with its relative chance.
    [Serializable]
    public struct WeightedPiece
    {
        public PieceData piece;
        public int weight;
    }
}
