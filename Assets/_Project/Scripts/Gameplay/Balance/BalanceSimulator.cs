using System;
using System.Collections.Generic;
using ChaosTower.Core.Random;
using ChaosTower.Gameplay.Data;

namespace ChaosTower.Gameplay.Balance
{
    // Monte-Carlo model of runs on the same DifficultyConfig, EconomyConfig and RunConfig as the game (Docs/GAME_DESIGN.md
    // → «Формулы»): every move picks a card, falls with p = base(player, card) × wind(h) × awkward(h) or gains height.
    // A fall costs a heart, in dragChance of the cases two hearts and some height. Revive is not modelled (Ф7).
    public sealed class BalanceSimulator
    {
        private readonly DifficultyConfig _difficulty;
        private readonly EconomyConfig _economy;
        private readonly RunConfig _run;
        private readonly BalanceModelConfig _model;

        public BalanceSimulator(DifficultyConfig difficulty, EconomyConfig economy, RunConfig run, BalanceModelConfig model)
        {
            _difficulty = difficulty;
            _economy = economy;
            _run = run;
            _model = model;
        }

        public List<BalanceReport> Run(ulong seed = 1, int playersPerType = 0)
        {
            int players = playersPerType > 0 ? playersPerType : _model.playersPerType;
            var reports = new List<BalanceReport>();
            for (int t = 0; t < _model.players.Length; t++)
                reports.Add(Simulate(_model.players[t], players, new SeededRandom(seed + (ulong)t * 7919UL)));
            return reports;
        }

        private BalanceReport Simulate(BalanceModelConfig.PlayerType type, int players, SeededRandom random)
        {
            int runs = _model.runsPerPlayer;
            var runSeconds = new float[players * runs];
            var firstSkin = new float[players];
            double heightSum = 0, coinsSum = 0, recordSum = 0;
            long spaceRuns = 0, safePlaced = 0, riskyPlaced = 0;

            for (int p = 0; p < players; p++)
            {
                float best = 0f;
                long wallet = 0;
                firstSkin[p] = runs + 1;
                for (int r = 0; r < runs; r++)
                {
                    RunOutcome outcome = PlayRun(type, best, random);
                    int coins = outcome.Coins;
                    if (random.Chance(_model.doubleCoinsShare))
                        coins *= _economy.doubleCoinsMultiplier;
                    wallet += coins;
                    if (firstSkin[p] > runs && wallet >= _model.firstSkinPrice)
                        firstSkin[p] = r + 1;
                    best = Math.Max(best, outcome.Height);

                    runSeconds[p * runs + r] = outcome.Moves * type.secondsPerMove;
                    heightSum += outcome.Height;
                    coinsSum += coins;
                    safePlaced += outcome.Safe;
                    riskyPlaced += outcome.Risky;
                    if (outcome.Height >= _model.spaceHeight)
                        spaceRuns++;
                }
                recordSum += best;
            }

            int total = players * runs;
            return new BalanceReport
            {
                PlayerType = type.name,
                MedianRunSeconds = Median(runSeconds),
                MeanRunHeight = (float)(heightSum / total),
                MeanCoinsPerRun = (float)(coinsSum / total),
                MeanRecordAfterRuns = (float)(recordSum / players),
                MedianFirstSkinRun = Median(firstSkin),
                SpaceRunShare = spaceRuns / (float)total,
                RiskyShare = riskyPlaced / (float)Math.Max(1, safePlaced + riskyPlaced),
            };
        }

        private struct RunOutcome
        {
            public float Height;
            public int Moves;
            public int Coins;
            public int Safe;
            public int Risky;
        }

        private RunOutcome PlayRun(BalanceModelConfig.PlayerType type, float previousBest, SeededRandom random)
        {
            var outcome = new RunOutcome();
            int hearts = _run.hearts;
            bool recordPaid = false;
            while (hearts > 0)
            {
                DifficultyConfig.Band band = _difficulty.BandFor(outcome.Height);
                bool risky = outcome.Moves >= _run.safeOnlyMoves && random.Chance(type.riskChoice);
                outcome.Moves++;
                float fall = (risky ? type.fallRisky : type.fallSafe * band.safeAwkwardMultiplier) * band.fallRiskMultiplier;
                if (random.Chance(fall))
                {
                    hearts--;
                    if (random.Chance(_model.dragChance))
                    {
                        hearts--;
                        outcome.Height = Math.Max(0f, outcome.Height - _model.dragHeightLoss);
                    }
                    continue;
                }

                if (risky)
                {
                    outcome.Height += random.Range(_model.riskyGain.x, _model.riskyGain.y);
                    outcome.Risky++;
                    outcome.Coins += _economy.riskyCoins;
                }
                else
                {
                    outcome.Height += random.Range(_model.safeGain.x, _model.safeGain.y);
                    outcome.Safe++;
                    outcome.Coins += _economy.safeCoins;
                }
                if (!recordPaid && previousBest > 0f && outcome.Height > previousBest)
                {
                    recordPaid = true;
                    outcome.Coins += _economy.recordBonus;
                }
            }
            return outcome;
        }

        private static float Median(float[] values)
        {
            var copy = (float[])values.Clone();
            Array.Sort(copy);
            int middle = copy.Length / 2;
            return copy.Length % 2 == 1 ? copy[middle] : 0.5f * (copy[middle - 1] + copy[middle]);
        }
    }
}
