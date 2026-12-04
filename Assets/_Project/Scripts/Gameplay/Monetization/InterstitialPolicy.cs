using System;
using ChaosTower.Gameplay.Data;

namespace ChaosTower.Gameplay.Monetization
{
    // When an interstitial may be shown (Docs/GAME_DESIGN.md → «Монетизация»): only from the results screen
    // (callers), not before the results of the interstitialFromRun-th run of the session, at least
    // interstitialInterval after the last one and interstitialAfterRewarded after a rewarded ad, with the tutorial done.
    public sealed class InterstitialPolicy
    {
        private readonly AdsConfig _config;
        private readonly Func<bool> _tutorialDone;
        private readonly Func<int> _sessionRuns;
        private float _lastInterstitial = float.NegativeInfinity;
        private float _lastRewarded = float.NegativeInfinity;

        public InterstitialPolicy(AdsConfig config, Func<bool> tutorialDone, Func<int> sessionRuns)
        {
            _config = config;
            _tutorialDone = tutorialDone;
            _sessionRuns = sessionRuns;
        }

        public bool CanShow(float now) =>
            _sessionRuns() >= _config.interstitialFromRun
            && now - _lastInterstitial >= _config.interstitialInterval
            && now - _lastRewarded >= _config.interstitialAfterRewarded
            && _tutorialDone();

        public void OnInterstitialShown(float now) => _lastInterstitial = now;

        public void OnRewardedShown(float now) => _lastRewarded = now;
    }
}
