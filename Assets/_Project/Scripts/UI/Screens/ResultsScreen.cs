using ChaosTower.Gameplay;
using ChaosTower.Gameplay.Economy;
using ChaosTower.Gameplay.Monetization;
using ChaosTower.Gameplay.Records;
using ChaosTower.Gameplay.Run;
using ChaosTower.Gameplay.Tower;
using ChaosTower.UI.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChaosTower.UI.Screens
{
    // Results: height of the run, «Новый рекорд!» or the record, coins earned, «Реклама: забрать 108» (once, when
    // the run earned enough), «Ещё раз» and «Меню» — both may show an interstitial first (AdService decides).
    // Texts are built once per change, not per frame.
    public sealed class ResultsScreen : UiScreen
    {
        [SerializeField] private TMP_Text heightLabel;
        [SerializeField] private TMP_Text recordLabel;
        [SerializeField] private TMP_Text coinsLabel;
        [SerializeField] private Button doubleButton;
        [SerializeField] private TMP_Text doubleLabel;
        [SerializeField] private Button againButton;
        [SerializeField] private Button menuButton;

        private RunController _run;
        private TowerService _tower;
        private RecordService _records;
        private RunScore _score;
        private AdService _ads;
        private DoubleCoinsOffer _double;
        private LocalizationService _localization;

        public override bool CanClose => false;

        public void Init(GameContext context, LocalizationService localization)
        {
            _run = context.Run;
            _tower = context.Tower;
            _records = context.Records;
            _score = context.Score;
            _ads = context.Ads;
            _double = context.DoubleCoins;
            _localization = localization;
            _run.StateChanged += OnStateChanged;
            _localization.LanguageChanged += Refresh;
            _double.Changed += Refresh;
            doubleButton.onClick.AddListener(_double.Request);
            againButton.onClick.AddListener(Again);
            menuButton.onClick.AddListener(Menu);
            OnStateChanged(_run.State);
        }

        private void OnDestroy()
        {
            if (_run == null)
                return;
            _run.StateChanged -= OnStateChanged;
            _localization.LanguageChanged -= Refresh;
            _double.Changed -= Refresh;
            doubleButton.onClick.RemoveListener(_double.Request);
            againButton.onClick.RemoveListener(Again);
            menuButton.onClick.RemoveListener(Menu);
        }

        private void Again() => _ads.ShowInterstitialThen(_run.StartRun);

        private void Menu() => _ads.ShowInterstitialThen(_run.GoToMenu);

        private void OnStateChanged(RunState state)
        {
            if (state == RunState.Results)
            {
                Show();
                Refresh();
            }
            else
            {
                Hide();
            }
        }

        private void Refresh()
        {
            if (!IsOpen)
                return;
            heightLabel.text = UiFormat.Height(_localization, _tower.BestHeightCm);
            recordLabel.text = _records.IsNewRecordThisRun
                ? "<color=#FFC93C>" + _localization.Get(UiKeys.NewRecord) + "</color>"
                : _records.BestHeightCm > 0 ? UiFormat.Record(_localization, _records.BestHeightCm) : "";
            coinsLabel.text = string.Format(_localization.Get(UiKeys.CoinsEarned), _score.RunCoins);
            bool offer = _double.IsAvailable;
            doubleButton.gameObject.SetActive(offer);
            if (offer)
                doubleLabel.text = string.Format(_localization.Get(UiKeys.DoubleCoins), _double.RewardTotal);
        }
    }
}
