using System;
using UnityEngine;

namespace ChaosTower.Gameplay.Data
{
    // One look of the tower (Docs/GAME_DESIGN.md → «Скины»): a sprite for every piece id and the platform. Generated
    // by Tools → Setup → Rebuild Skins; the price and the unlock way are tuned here.
    [CreateAssetMenu(menuName = "ChaosTower/Skin", fileName = "Skin_")]
    public sealed class SkinData : ScriptableObject
    {
        [Serializable]
        public struct PieceSprite
        {
            public string pieceId;
            public Sprite sprite;
        }

        [Tooltip("Уникальный и неизменный после релиза: хранится в сохранении")]
        public string id;
        public string nameKey;
        public SkinUnlock unlock;
        [Tooltip("Монет (unlock = Coins)")]
        [Min(0)] public int price;
        [Tooltip("Просмотров rewarded (unlock = Ads)")]
        [Min(1)] public int adViews = 3;
        public PieceSprite[] sprites;
        public Sprite platformSprite;
        [Tooltip("Картинка в магазине")]
        public Sprite preview;

        // Null when the skin has no sprite for the piece (the validator reports it).
        public Sprite SpriteFor(string pieceId)
        {
            if (sprites == null)
                return null;
            for (int i = 0; i < sprites.Length; i++)
                if (sprites[i].pieceId == pieceId)
                    return sprites[i].sprite;
            return null;
        }
    }
}
