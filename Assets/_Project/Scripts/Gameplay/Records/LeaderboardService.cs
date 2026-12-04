using System;
using ChaosTower.Core.Platform;
using ChaosTower.Gameplay.Run;
using ChaosTower.Gameplay.Save;

namespace ChaosTower.Gameplay.Records
{
    // The «height» leaderboard (score = best height in cm). A record goes to the platform at the end of a run and
    // only for a logged-in player; a guest's record waits in progress (bestHeightCmSubmitted < bestHeightCm) and is
    // sent on the first start after login (the login restarts the scene). The table is cached for CacheSeconds;
    // a submit drops the cache.
    public sealed class LeaderboardService : IDisposable
    {
        public const string Board = "height";
        public const int Top = 10;
        public const int Around = 1;
        public const float CacheSeconds = 60f;

        private readonly IPlatformService _platform;
        private readonly RecordService _records;
        private readonly RunController _run;
        private readonly GameProgress _progress;
        private readonly Func<float> _now;
        private LeaderboardPage _cache;
        private float _cachedAt;
        private bool _loading;
        private Action<LeaderboardPage> _onLoaded;

        public LeaderboardService(IPlatformService platform, RecordService records, RunController run,
            GameProgress progress, Func<float> now)
        {
            _platform = platform;
            _records = records;
            _run = run;
            _progress = progress;
            _now = now;
            _run.StateChanged += OnRunStateChanged;
        }

        // The submitted record changed (progress must be saved).
        public event Action Submitted;

        public bool IsAuthorized => _platform.IsAuthorized;

        public void Dispose() => _run.StateChanged -= OnRunStateChanged;

        // Sends the record if it is new for the table. Called at startup (deferred after login) and at a run end.
        public void TrySubmit()
        {
            int best = _records.BestHeightCm;
            if (!_platform.IsAuthorized || best <= _progress.bestHeightCmSubmitted)
                return;
            _platform.SubmitScore(Board, best);
            _progress.bestHeightCmSubmitted = best;
            _cache = null;
            Submitted?.Invoke();
        }

        // Answers once: the cached page, a fresh one, or null on an error. A second call while loading replaces
        // the first callback (only the open screen waits).
        public void Load(Action<LeaderboardPage> onLoaded)
        {
            if (_cache != null && _now() - _cachedAt < CacheSeconds)
            {
                onLoaded?.Invoke(_cache);
                return;
            }
            _onLoaded = onLoaded;
            if (_loading)
                return;
            _loading = true;
            _platform.GetLeaderboard(Board, Top, Around, OnPageLoaded);
        }

        public void CancelLoad() => _onLoaded = null;

        // Opens the platform's login; success restarts the game on the account (AccountChanged).
        public void RequestAuth() => _platform.RequestAuth(null);

        private void OnPageLoaded(LeaderboardPage page)
        {
            _loading = false;
            if (page != null)
            {
                _cache = page;
                _cachedAt = _now();
            }
            Action<LeaderboardPage> onLoaded = _onLoaded;
            _onLoaded = null;
            onLoaded?.Invoke(page);
        }

        private void OnRunStateChanged(RunState state)
        {
            if (state == RunState.Results)
                TrySubmit();
        }
    }
}
