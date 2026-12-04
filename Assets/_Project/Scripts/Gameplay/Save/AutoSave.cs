using System;
using ChaosTower.Core;
using ChaosTower.Gameplay.Economy;
using ChaosTower.Gameplay.Records;
using ChaosTower.Gameplay.Run;
using ChaosTower.Gameplay.Settings;
using ChaosTower.Gameplay.Skins;

namespace ChaosTower.Gameplay.Save
{
    // When to save, from the owners' events: coins, the record or the submitted record changed → dirty (written at
    // most once per second); the run ended, a skin was bought / chosen / advanced, settings changed, the tutorial
    // finished → at once; the game paused by a hidden tab or an ad → flush. Owners stay unaware of saving.
    public sealed class AutoSave : IDisposable
    {
        private readonly SaveService _save;
        private readonly EconomyService _economy;
        private readonly RecordService _records;
        private readonly LeaderboardService _leaderboard;
        private readonly SkinService _skins;
        private readonly RunController _run;
        private readonly SettingsService _settings;
        private readonly TutorialService _tutorial;
        private readonly PauseService _pause;

        public AutoSave(SaveService save, EconomyService economy, RecordService records, LeaderboardService leaderboard,
            SkinService skins, RunController run, SettingsService settings, TutorialService tutorial, PauseService pause)
        {
            _save = save;
            _economy = economy;
            _records = records;
            _leaderboard = leaderboard;
            _skins = skins;
            _run = run;
            _settings = settings;
            _tutorial = tutorial;
            _pause = pause;
            _economy.CoinsChanged += OnCoinsChanged;
            _records.BestChanged += OnBestChanged;
            _leaderboard.Submitted += OnSubmitted;
            _skins.Changed += OnSkinsChanged;
            _run.StateChanged += OnRunStateChanged;
            _settings.Changed += OnSettingsChanged;
            _tutorial.Completed += OnTutorialCompleted;
            _pause.ReasonAdded += OnPauseReasonAdded;
        }

        public void Dispose()
        {
            _economy.CoinsChanged -= OnCoinsChanged;
            _records.BestChanged -= OnBestChanged;
            _leaderboard.Submitted -= OnSubmitted;
            _skins.Changed -= OnSkinsChanged;
            _run.StateChanged -= OnRunStateChanged;
            _settings.Changed -= OnSettingsChanged;
            _tutorial.Completed -= OnTutorialCompleted;
            _pause.ReasonAdded -= OnPauseReasonAdded;
        }

        private void OnCoinsChanged(int coins) => _save.MarkDirty();

        private void OnBestChanged(int heightCm) => _save.MarkDirty();

        private void OnSubmitted() => _save.MarkDirty();

        private void OnSettingsChanged() => _save.SaveImportant();

        private void OnSkinsChanged() => _save.SaveImportant();

        private void OnTutorialCompleted() => _save.SaveImportant();

        private void OnRunStateChanged(RunState state)
        {
            if (state == RunState.Results)
                _save.SaveImportant();
        }

        private void OnPauseReasonAdded(PauseReason reason)
        {
            if ((reason & (PauseReason.TabHidden | PauseReason.Ad)) != 0)
                _save.Flush();
        }
    }
}
