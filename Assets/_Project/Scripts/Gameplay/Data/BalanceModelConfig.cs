using System;
using UnityEngine;

namespace ChaosTower.Gameplay.Data
{
    // Player model for the balance simulator (Docs/GAME_DESIGN.md → «Типы игроков»). Not used by the game itself:
    // the fall chances are calibrated against real fall rates after playtests.
    [CreateAssetMenu(menuName = "ChaosTower/Balance Model", fileName = "BalanceModelConfig")]
    public sealed class BalanceModelConfig : ScriptableObject
    {
        [Serializable]
        public sealed class PlayerType
        {
            public string name;
            [Range(0f, 1f)] public float fallSafe;
            [Range(0f, 1f)] public float fallRisky;
            [Range(0f, 1f)] public float riskChoice;
            public float secondsPerMove;
        }

        public PlayerType[] players =
        {
            new PlayerType { name = "Новичок", fallSafe = 0.07f, fallRisky = 0.16f, riskChoice = 0.25f, secondsPerMove = 4.5f },
            new PlayerType { name = "Средний", fallSafe = 0.042f, fallRisky = 0.10f, riskChoice = 0.40f, secondsPerMove = 3.8f },
            new PlayerType { name = "Опытный", fallSafe = 0.024f, fallRisky = 0.06f, riskChoice = 0.50f, secondsPerMove = 3.2f },
        };

        [Header("Высота за ход, м")]
        public Vector2 safeGain = new Vector2(0.25f, 0.5f);
        public Vector2 riskyGain = new Vector2(0.45f, 0.85f);

        [Header("Обвал")]
        [Tooltip("Доля падений, когда фигура увлекает ещё одну (− 2 сердца)")]
        [Range(0f, 1f)] public float dragChance = 0.2f;
        [Tooltip("м: на сколько башня ниже после падения с увлечением")]
        public float dragHeightLoss = 0.5f;

        [Header("Монеты")]
        [Tooltip("Доля забегов, где игрок берёт «монеты ×2» за рекламу")]
        [Range(0f, 1f)] public float doubleCoinsShare = 0.3f;
        [Tooltip("Цена первого скина до появления скинов (Ф8)")]
        public int firstSkinPrice = 150;

        [Header("Прогон")]
        [Min(1)] public int playersPerType = 20000;
        [Min(1)] public int runsPerPlayer = 10;
        public float spaceHeight = 40f;
    }
}
