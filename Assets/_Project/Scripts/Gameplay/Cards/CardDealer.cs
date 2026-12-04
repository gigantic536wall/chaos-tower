using ChaosTower.Core.Random;
using ChaosTower.Gameplay.Data;

namespace ChaosTower.Gameplay.Cards
{
    // Deals two cards per move from the difficulty band of the current tower height: a weighted safe piece and, after
    // the first safeOnlyMoves moves, a weighted risky one. All randomness comes from the run's SeededRandom (D6), so a
    // seed replays the same cards. Pool weights are prepared once; dealing allocates nothing.
    public sealed class CardDealer
    {
        private readonly DifficultyConfig _difficulty;
        private readonly RunConfig _run;
        private readonly int[][] _safeWeights;
        private readonly int[][] _riskyWeights;

        public CardDealer(DifficultyConfig difficulty, RunConfig run)
        {
            _difficulty = difficulty;
            _run = run;
            int bands = difficulty.bands.Length;
            _safeWeights = new int[bands][];
            _riskyWeights = new int[bands][];
            for (int i = 0; i < bands; i++)
            {
                _safeWeights[i] = Weights(difficulty.bands[i].safePool);
                _riskyWeights[i] = Weights(difficulty.bands[i].riskyPool);
            }
        }

        public Hand Hand { get; } = new Hand();

        // Moves dealt in this run (the next move's index).
        public int MoveIndex { get; private set; }

        public void StartRun() => MoveIndex = 0;

        public Hand Deal(float towerHeight, SeededRandom random)
        {
            int band = _difficulty.BandIndexFor(towerHeight);
            DifficultyConfig.Band data = _difficulty.bands[band];
            Hand.BandIndex = band;
            Hand.Safe = data.safePool[random.WeightedIndex(_safeWeights[band])].piece;
            Hand.Risky = MoveIndex < _run.safeOnlyMoves ? null : data.riskyPool[random.WeightedIndex(_riskyWeights[band])].piece;
            Hand.Selected = 0;
            MoveIndex++;
            return Hand;
        }

        // Switches the card before the drop; false if there is no such card.
        public bool Select(int index)
        {
            if (index < 0 || index > 1 || (index == 1 && !Hand.HasRisky) || index == Hand.Selected)
                return false;
            Hand.Selected = index;
            return true;
        }

        private static int[] Weights(WeightedPiece[] pool)
        {
            var weights = new int[pool.Length];
            for (int i = 0; i < pool.Length; i++)
                weights[i] = pool[i].weight;
            return weights;
        }
    }
}
