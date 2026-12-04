using System;
using UnityEngine;

namespace ChaosTower.Gameplay.Data
{
    // Difficulty curve by tower height (Docs/GAME_DESIGN.md → «Кривая сложности»): card pools and wind per band.
    // The model fields are read only by the balance simulator; the game gets the same difficulty from real physics.
    [CreateAssetMenu(menuName = "ChaosTower/Difficulty Config", fileName = "DifficultyConfig")]
    public sealed class DifficultyConfig : ScriptableObject
    {
        [Serializable]
        public sealed class Band
        {
            [Tooltip("м; полосы отсортированы по возрастанию, первая — с 0")]
            public float fromHeight;
            [Range(0, 3)] public int windLevel;
            public WeightedPiece[] safePool;
            public WeightedPiece[] riskyPool;

            [Header("Модель баланса")]
            [Tooltip("Во сколько раз чаще падают фигуры (ветер)")]
            public float fallRiskMultiplier = 1f;
            [Tooltip("Дополнительный множитель для надёжной карточки (неудобные фигуры)")]
            public float safeAwkwardMultiplier = 1f;
        }

        public Band[] bands;
        [Tooltip("м/с²: максимум бокового ускорения на уровень ветра")]
        public float windAccelPerLevel = 1.5f;
        [Tooltip("Минимальная сила ветра как доля максимума уровня")]
        [Range(0f, 1f)] public float windRandomMin = 0.5f;

        public int BandIndexFor(float height)
        {
            int result = 0;
            for (int i = 1; i < bands.Length; i++)
                if (height >= bands[i].fromHeight)
                    result = i;
            return result;
        }

        public Band BandFor(float height) => bands[BandIndexFor(height)];

        // Wind acceleration of this band for a random roll in [0, 1): level × perLevel × lerp(min, 1, roll).
        public float WindAccel(Band band, float roll01) =>
            band.windLevel * windAccelPerLevel * Mathf.Lerp(windRandomMin, 1f, roll01);
    }
}
