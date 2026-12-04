using UnityEngine;

namespace ChaosTower.Gameplay.Data
{
    // Run rules (Docs/ARCHITECTURE.md → ScriptableObjects). Values are the plan's starting numbers.
    [CreateAssetMenu(menuName = "ChaosTower/Run Config", fileName = "RunConfig")]
    public sealed class RunConfig : ScriptableObject
    {
        [Min(1)] public int hearts = 3;
        [Tooltip("м: высота сброса над вершиной башни")]
        public float dropHeight = 3f;
        [Tooltip("с: следующая фигура после первого касания предыдущей")]
        public float nextPieceDelay = 0.5f;
        [Tooltip("с: следующая фигура не позже этого времени после сброса")]
        public float nextPieceMaxWait = 2.5f;
        [Min(0)] public int safeOnlyMoves = 5;
        [Tooltip("м: динамичны только фигуры в этой зоне от вершины (D3)")]
        public float chaosZone = 6f;
        [Tooltip("с покоя, после которых фигура ниже зоны хаоса застывает")]
        public float freezeAfter = 2f;
        [Tooltip("м: фигура упала, когда её центр ниже верха платформы на столько")]
        public float fallMargin = 1f;
        [Min(1)] public int reviveHearts = 2;
        [Tooltip("с: сколько висит предложение возродиться (таймер стоит, пока идёт реклама)")]
        public float reviveOfferSeconds = 5f;
        [Tooltip("с: замедление после падения фигуры")]
        public float fallSlowMo = 0.4f;
        [Tooltip("Скорость физики во время замедления после падения фигуры")]
        [Range(0.05f, 1f)] public float fallSlowMoScale = 0.35f;
        [Tooltip("с: обвал (замедление и отъезд камеры) перед итогом забега")]
        public float collapseSeconds = 1.5f;
        [Tooltip("Скорость физики во время обвала")]
        [Range(0.05f, 1f)] public float collapseSlowMoScale = 0.4f;
        [Tooltip("Яркость застывшей фигуры (0,85 = темнее на 15%)")]
        [Range(0.3f, 1f)] public float frozenBrightness = 0.85f;
        [Tooltip("с: упавшая фигура возвращается в пул через это время")]
        public float fallenRecycleAfter = 3f;
        [Tooltip("м: ширина платформы; верх платформы — y = 0")]
        public float platformWidth = 6f;
        [Tooltip("м: насколько прицел может выходить за край платформы")]
        public float aimOverhang = 1f;
        [Tooltip("Экземпляров каждой фигуры, создаваемых до старта (пул)")]
        [Min(1)] public int poolPrewarmPerPiece = 20;
    }
}
