using System;
using ChaosTower.Gameplay.Data;
using ChaosTower.Gameplay.Economy;
using ChaosTower.Gameplay.Run;

namespace ChaosTower.Gameplay.Monetization
{
    // «Реклама: забрать 108» on the results: once per run, when the run earned at least doubleCoinsMinimum; the run's
    // coins are earned once more (EconomyConfig.doubleCoinsMultiplier).
    public sealed class DoubleCoinsOffer : IRewardedOffer, IDisposable
    {
        private readonly AdService _ads;
        private readonly RunController _run;
        private readonly RunScore _score;
        private readonly EconomyConfig _economy;
        private readonly AdsConfig _config;
        private bool _taken;

        public DoubleCoinsOffer(AdService ads, RunController run, RunScore score, EconomyConfig economy, AdsConfig config)
        {
            _ads = ads;
            _run = run;
            _score = score;
            _economy = economy;
            _config = config;
            _run.StateChanged += OnRunStateChanged;
        }

        // Availability changed (taken, or a new run).
        public event Action Changed;

        public string Id => "double_coins";

        public bool IsAvailable =>
            _run.State == RunState.Results && !_taken && _score.RunCoins >= _config.doubleCoinsMinimum;

        // What the run brings with the ad: shown on the button.
        public int RewardTotal => _score.RunCoins * _economy.doubleCoinsMultiplier;

        public void Dispose() => _run.StateChanged -= OnRunStateChanged;

        public void Request()
        {
            if (IsAvailable && !_ads.IsBusy)
                _ads.ShowRewarded(this);
        }

        public void Grant()
        {
            if (_taken)
                return;
            _taken = true;
            _score.MultiplyRunCoins(_economy.doubleCoinsMultiplier);
            Changed?.Invoke();
        }

        public void Fail() => Changed?.Invoke();

        private void OnRunStateChanged(RunState state)
        {
            if (state == RunState.Playing && _taken)
            {
                _taken = false;
                Changed?.Invoke();
            }
        }
    }
}
