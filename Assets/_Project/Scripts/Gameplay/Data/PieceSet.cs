using UnityEngine;

namespace ChaosTower.Gameplay.Data
{
    // All pieces of the game (MVP: 12). Cards and the pool take their pieces from here.
    [CreateAssetMenu(menuName = "ChaosTower/Piece Set", fileName = "PieceSet_")]
    public sealed class PieceSet : ScriptableObject
    {
        public PieceData[] pieces;
    }
}
