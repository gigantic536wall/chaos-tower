namespace ChaosTower.Gameplay.Balance
{
    // Results of one player type (Docs/GAME_DESIGN.md → «Цели баланса»).
    public sealed class BalanceReport
    {
        public string PlayerType;
        public float MedianRunSeconds;
        public float MeanRunHeight;
        public float MeanCoinsPerRun;
        public float MeanRecordAfterRuns;
        public float MedianFirstSkinRun;   // 1-based; runsPerPlayer + 1 = not reached
        public float SpaceRunShare;        // runs that reached spaceHeight
        public float RiskyShare;           // risky cards among placed pieces

        public override string ToString() =>
            $"{PlayerType}: забег {MedianRunSeconds / 60f:0.00} мин (медиана), высота {MeanRunHeight:0.0} м, " +
            $"монет {MeanCoinsPerRun:0} за забег, рекорд {MeanRecordAfterRuns:0.0} м, первый скин — забег {MedianFirstSkinRun:0}, " +
            $"до космоса {SpaceRunShare * 100f:0.0}% забегов, риск {RiskyShare * 100f:0}%";
    }
}
