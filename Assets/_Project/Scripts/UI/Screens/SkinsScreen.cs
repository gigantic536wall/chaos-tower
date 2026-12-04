using ChaosTower.Gameplay;
using ChaosTower.Gameplay.Data;
using ChaosTower.Gameplay.Economy;
using ChaosTower.Gameplay.Monetization;
using ChaosTower.Gameplay.Skins;
using ChaosTower.UI.Localization;
using ChaosTower.UI.Widgets;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChaosTower.UI.Screens
{
    // «Скины» from the menu: a card per skin with its state — selected, «Выбрать», a price (grey while unaffordable)
    // or «Реклама: 1 / 3» — and the player's coins. Buying or opening a skin selects it at once (SkinService).
    public sealed class SkinsScreen : UiScreen
    {
        private static readonly Color Selected = new Color(0.3f, 0.6f, 0.35f, 1f);
        private static readonly Color Choose = new Color(0.3f, 0.55f, 0.9f, 1f);
        private static readonly Color Price = new Color(0.95f, 0.65f, 0.15f, 1f);
        private static readonly Color Locked = new Color(0.45f, 0.5f, 0.6f, 1f);
        private static readonly Color Ad = new Color(0.62f, 0.4f, 0.9f, 1f);

        [SerializeField] private SkinCardView[] cards;
        [SerializeField] private TMP_Text coinsLabel;
        [SerializeField] private Button closeButton;

        private SkinService _skins;
        private EconomyService _economy;
        private SkinAdOffer _adOffer;
        private LocalizationService _localization;
        private UIRoot _root;

        public void Init(GameContext context, LocalizationService localization, UIRoot root)
        {
            _skins = context.Skins;
            _economy = context.Economy;
            _adOffer = context.SkinAd;
            _localization = localization;
            _root = root;
            for (int i = 0; i < cards.Length; i++)
            {
                int index = i;
                cards[i].Button.onClick.AddListener(() => OnCard(index));
            }
            closeButton.onClick.AddListener(Close);
            _skins.Changed += Refresh;
            _economy.CoinsChanged += OnCoinsChanged;
            _localization.LanguageChanged += Refresh;
        }

        private void OnDestroy()
        {
            if (_skins == null)
                return;
            _skins.Changed -= Refresh;
            _economy.CoinsChanged -= OnCoinsChanged;
            _localization.LanguageChanged -= Refresh;
        }

        public override void Show()
        {
            base.Show();
            Refresh();
        }

        private void Close() => _root.CloseScreen(this);

        private void OnCoinsChanged(int coins) => Refresh();

        private void OnCard(int index)
        {
            if (index >= _skins.Skins.Count)
                return;
            SkinData skin = _skins.Skins[index];
            if (_skins.IsOwned(skin))
                _skins.Select(skin);
            else if (skin.unlock == SkinUnlock.Coins)
                _skins.TryBuy(skin);
            else if (skin.unlock == SkinUnlock.Ads)
                _adOffer.Request(skin);
        }

        private void Refresh()
        {
            if (!IsOpen)
                return;
            coinsLabel.text = string.Format(_localization.Get(UiKeys.Coins), _economy.Coins);
            for (int i = 0; i < cards.Length; i++)
            {
                bool exists = i < _skins.Skins.Count;
                cards[i].gameObject.SetActive(exists);
                if (exists)
                    Fill(cards[i], _skins.Skins[i]);
            }
        }

        private void Fill(SkinCardView card, SkinData skin)
        {
            string name = _localization.Get(skin.nameKey);
            if (_skins.IsSelected(skin))
                card.Set(skin.preview, name, _localization.Get(UiKeys.SkinSelected), Selected, false, true);
            else if (_skins.IsOwned(skin))
                card.Set(skin.preview, name, _localization.Get(UiKeys.SkinSelect), Choose, true, false);
            else if (skin.unlock == SkinUnlock.Ads)
                card.Set(skin.preview, name, string.Format(_localization.Get(UiKeys.SkinAds), _skins.AdViews(skin), skin.adViews),
                    Ad, true, false);
            else
            {
                bool affordable = _skins.CanAfford(skin);
                card.Set(skin.preview, name, string.Format(_localization.Get(UiKeys.SkinPrice), skin.price),
                    affordable ? Price : Locked, affordable, false);
            }
        }
    }
}
