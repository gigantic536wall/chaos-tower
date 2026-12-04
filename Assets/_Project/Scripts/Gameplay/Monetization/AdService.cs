using System;
using ChaosTower.Core;
using ChaosTower.Core.Platform;
using ChaosTower.Gameplay.Save;

namespace ChaosTower.Gameplay.Monetization
{
    // The only way to show ads. Rewarded: one request at a time; the game is saved and paused before the ad,
    // resumed after it; the offer is granted exactly once, after the ad closed and only when the platform confirmed
    // the reward, then the game is saved again. A failed ad (not shown at all) also raises Unavailable (a toast).
    // Interstitial: only when InterstitialPolicy allows; saved and paused the same way; the next step runs after it.
    public sealed class AdService
    {
        private readonly IPlatformService _platform;
        private readonly PauseService _pause;
        private readonly SaveService _save;
        private readonly InterstitialPolicy _policy;
        private readonly ProgressStats _stats;
        private readonly Func<float> _clock;
        private IRewardedOffer _offer;
        private Action _afterInterstitial;

        public AdService(IPlatformService platform, PauseService pause, SaveService save, InterstitialPolicy policy,
            ProgressStats stats, Func<float> clock)
        {
            _platform = platform;
            _pause = pause;
            _save = save;
            _policy = policy;
            _stats = stats;
            _clock = clock;
        }

        // A rewarded ad could not be shown.
        public event Action Unavailable;

        public bool IsBusy { get; private set; }

        // False when another ad is running (the offer gets no answer then).
        public bool ShowRewarded(IRewardedOffer offer)
        {
            if (IsBusy || offer == null)
                return false;
            IsBusy = true;
            _offer = offer;
            _save.Flush();
            _pause.Pause(PauseReason.Ad);
            _platform.ShowRewarded(offer.Id, OnRewardedDone);
            return true;
        }

        // From the results screen: an interstitial when the rules allow, then next; otherwise next at once.
        public void ShowInterstitialThen(Action next)
        {
            if (IsBusy || !_policy.CanShow(_clock()))
            {
                next?.Invoke();
                return;
            }
            IsBusy = true;
            _afterInterstitial = next;
            _save.Flush();
            _pause.Pause(PauseReason.Ad);
            _platform.ShowInterstitial(OnInterstitialDone);
        }

        private void OnRewardedDone(RewardedResult result)
        {
            if (!IsBusy || _offer == null)
                return; // a second answer from the platform
            IRewardedOffer offer = _offer;
            _offer = null;
            IsBusy = false;
            _pause.Resume(PauseReason.Ad);
            _policy.OnRewardedShown(_clock());
            if (result == RewardedResult.Rewarded)
            {
                _stats.rewardedWatched++;
                offer.Grant();
                _save.SaveImportant();
                return;
            }
            offer.Fail();
            if (result == RewardedResult.Failed)
                Unavailable?.Invoke();
        }

        private void OnInterstitialDone(bool wasShown)
        {
            if (!IsBusy || _offer != null)
                return;
            IsBusy = false;
            _pause.Resume(PauseReason.Ad);
            if (wasShown)
                _policy.OnInterstitialShown(_clock());
            Action next = _afterInterstitial;
            _afterInterstitial = null;
            next?.Invoke();
        }
    }
}
