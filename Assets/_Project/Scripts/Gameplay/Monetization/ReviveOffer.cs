using ChaosTower.Gameplay.Run;

namespace ChaosTower.Gameplay.Monetization
{
    // «Реклама: +2 сердца» in the revive popup: the offer timer stops while the ad runs; watched → the run goes on,
    // anything else → results.
    public sealed class ReviveOffer : IRewardedOffer
    {
        private readonly AdService _ads;
        private readonly RunController _run;

        public ReviveOffer(AdService ads, RunController run)
        {
            _ads = ads;
            _run = run;
        }

        public string Id => "revive";

        public bool IsAvailable => _run.State == RunState.ReviveOffer && !_ads.IsBusy;

        public void Request()
        {
            if (!IsAvailable)
                return;
            _run.HoldReviveOffer();
            _ads.ShowRewarded(this);
        }

        public void Grant() => _run.Revive();

        public void Fail() => _run.DeclineRevive();
    }
}
