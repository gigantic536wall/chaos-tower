using ChaosTower.Gameplay.Pieces;
using UnityEngine;

namespace ChaosTower.Gameplay.Data
{
    // One piece shape: prefab (Rigidbody2D + colliders + Piece, visual child), card class and material.
    [CreateAssetMenu(menuName = "ChaosTower/Piece", fileName = "Piece_")]
    public sealed class PieceData : ScriptableObject
    {
        [Tooltip("Уникальный и неизменный после релиза: на него ссылаются скины")]
        public string id;
        public string nameKey;
        public Piece prefab;
        public Sprite cardIcon;
        public PieceClass pieceClass;
        public MaterialData material;
    }
}
