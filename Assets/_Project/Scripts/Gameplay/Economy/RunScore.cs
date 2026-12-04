using System;
using ChaosTower.Gameplay.Data;
using ChaosTower.Gameplay.Pieces;
using ChaosTower.Gameplay.Records;
using ChaosTower.Gameplay.Save;
using ChaosTower.Gameplay.Tower;

namespace ChaosTower.Gameplay.Economy
{
    // Coins of a run (Docs/GAME_DESIGN.md → формулы): +1 for a settled safe card, +3 for a risky one, once per piece;
    // +10 when the tower first beats the record. The tower height goes to RecordService. Active between StartRun and
    // StopRun only, so pieces settling after the collapse earn nothing.
    public sealed class RunScore : IDisposable
    {
        private readonly PieceSystem _pieces;
        private readonly TowerService _tower;
        private readonly EconomyService _economy;
        private readonly RecordService _records;
        private readonly EconomyConfig _config;
        private readonly ProgressStats _stats;
        private bool _active;

        public RunScore(PieceSystem pieces, TowerService tower, EconomyService economy, RecordService records,
            EconomyConfig config, GameProgress progress)
        {
            _pieces = pieces;
            _tower = tower;
            _economy = economy;
            _records = records;
            _config = config;
            _stats = progress.stats;
            _pieces.PieceSettled += OnPieceSettled;
            _tower.HeightChanged += OnHeightChanged;
            _records.NewRecord += OnNewRecord;
        }

        // Fires with the coins earned in this run so far.
        public event Action<int> RunCoinsChanged;

        public int RunCoins { get; private set; }
        public int SafePlaced { get; private set; }
        public int RiskyPlaced { get; private set; }

        public void StartRun()
        {
            RunCoins = 0;
            SafePlaced = 0;
            RiskyPlaced = 0;
            _records.StartRun();
            _active = true;
            RunCoinsChanged?.Invoke(0);
        }

        public void StopRun() => _active = false;

        // After a revive: the same run goes on, its coins and counters are kept.
        public void ResumeRun() => _active = true;

        // Coins ×2 for an ad on the results: the run's coins are earned once more (multiplier 2 → +RunCoins).
        public void MultiplyRunCoins(int multiplier)
        {
            if (multiplier > 1 && RunCoins > 0)
                Earn(RunCoins * (multiplier - 1));
        }

        public void Dispose()
        {
            _pieces.PieceSettled -= OnPieceSettled;
            _tower.HeightChanged -= OnHeightChanged;
            _records.NewRecord -= OnNewRecord;
        }

        private void OnPieceSettled(Piece piece)
        {
            if (!_active || piece.Scored)
                return;
            piece.MarkScored();
            bool risky = piece.Card == PieceClass.Risky;
            if (risky)
                RiskyPlaced++;
            else
                SafePlaced++;
            _stats.piecesPlaced++;
            if (risky)
                _stats.riskyPlaced++;
            Earn(risky ? _config.riskyCoins : _config.safeCoins);
        }

        private void OnHeightChanged(int heightCm)
        {
            if (_active)
                _records.Submit(heightCm);
        }

        private void OnNewRecord(int heightCm)
        {
            if (_active)
                Earn(_config.recordBonus);
        }

        private void Earn(int coins)
        {
            _economy.Add(coins);
            RunCoins += coins;
            RunCoinsChanged?.Invoke(RunCoins);
        }
    }
}
