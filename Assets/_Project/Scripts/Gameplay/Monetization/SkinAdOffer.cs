using ChaosTower.Gameplay.Data;
using ChaosTower.Gameplay.Skins;

namespace ChaosTower.Gameplay.Monetization
{
    // «Реклама: Кубики (1 / 3)» in the skins screen: each watched ad adds one view, the last one opens the skin.
    public sealed class SkinAdOffer : IRewardedOffer
    {
        private readonly AdService _ads;
        private readonly SkinService _skins;
        private SkinData _skin;

        public SkinAdOffer(AdService ads, SkinService skins)
        {
            _ads = ads;
            _skins = skins;
        }

        public string Id => "skin_" + (_skin != null ? _skin.id : "");

        public void Request(SkinData skin)
        {
            if (skin == null || skin.unlock != SkinUnlock.Ads || _skins.IsOwned(skin) || _ads.IsBusy)
                return;
            _skin = skin;
            _ads.ShowRewarded(this);
        }

        public void Grant() => _skins.AddAdView(_skin);

        public void Fail()
        {
        }
    }
}
