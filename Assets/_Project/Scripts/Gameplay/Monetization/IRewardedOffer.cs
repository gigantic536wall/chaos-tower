namespace ChaosTower.Gameplay.Monetization
{
    // A reward the player chose to watch an ad for. AdService calls exactly one of the two, once, after the ad closed.
    public interface IRewardedOffer
    {
        string Id { get; }

        void Grant();

        // Closed early, not available or an error: no reward.
        void Fail();
    }
}
