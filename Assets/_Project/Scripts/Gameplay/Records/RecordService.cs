using System;
using ChaosTower.Gameplay.Save;

namespace ChaosTower.Gameplay.Records
{
    // Personal best height (contract 5: only here). NewRecord fires once per run, when the tower first rises above the
    // best the run started with — not in the very first run, when there is no record to beat yet. LeaderboardService
    // sends the record to the platform.
    public sealed class RecordService
    {
        private readonly GameProgress _progress;
        private bool _recordThisRun;

        public RecordService(GameProgress progress)
        {
            _progress = progress;
        }

        public event Action<int> NewRecord;
        public event Action<int> BestChanged;

        public int BestHeightCm => _progress.bestHeightCm;

        // The best at the start of the run: where the record line stands.
        public int RunStartBestCm { get; private set; }

        public bool IsNewRecordThisRun => _recordThisRun;

        public void StartRun()
        {
            RunStartBestCm = _progress.bestHeightCm;
            _recordThisRun = false;
        }

        public void Submit(int heightCm)
        {
            if (heightCm <= _progress.bestHeightCm)
                return;
            _progress.bestHeightCm = heightCm;
            BestChanged?.Invoke(heightCm);
            if (_recordThisRun || RunStartBestCm <= 0)
                return;
            _recordThisRun = true;
            NewRecord?.Invoke(heightCm);
        }
    }
}
