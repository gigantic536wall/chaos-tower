using ChaosTower.Gameplay;
using ChaosTower.Gameplay.Records;
using ChaosTower.Gameplay.Run;
using ChaosTower.UI.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChaosTower.UI.Screens
{
    // Main menu: title, personal best, «Играть», «Скины», «Рекорды», settings.
    public sealed class MenuScreen : UiScreen
    {
        [SerializeField] private Button playButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button leaderboardButton;
        [SerializeField] private Button skinsButton;
        [SerializeField] private TMP_Text bestLabel;

        private RunController _run;
        private RecordService _records;
        private LocalizationService _localization;
        private UIRoot _root;

        public override bool CanClose => false;

        public void Init(GameContext context, LocalizationService localization, UIRoot root)
        {
            _run = context.Run;
            _records = context.Records;
            _localization = localization;
            _root = root;
            _run.StateChanged += OnStateChanged;
            _localization.LanguageChanged += Refresh;
            playButton.onClick.AddListener(_run.StartRun);
            settingsButton.onClick.AddListener(_root.OpenSettings);
            leaderboardButton.onClick.AddListener(_root.OpenLeaderboard);
            skinsButton.onClick.AddListener(_root.OpenSkins);
            OnStateChanged(_run.State);
        }

        private void OnDestroy()
        {
            if (_run == null)
                return;
            _run.StateChanged -= OnStateChanged;
            _localization.LanguageChanged -= Refresh;
            playButton.onClick.RemoveListener(_run.StartRun);
            settingsButton.onClick.RemoveListener(_root.OpenSettings);
            leaderboardButton.onClick.RemoveListener(_root.OpenLeaderboard);
            skinsButton.onClick.RemoveListener(_root.OpenSkins);
        }

        private void OnStateChanged(RunState state)
        {
            if (state == RunState.Menu)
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
            int best = _records.BestHeightCm;
            bestLabel.text = best > 0 ? UiFormat.Record(_localization, best) : "";
        }
    }
}
