using ChaosTower.Core;
using ChaosTower.Gameplay;
using ChaosTower.Gameplay.Run;
using ChaosTower.UI.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChaosTower.UI.Screens
{
    // Pause during a run: the Menu pause reason stops ticking (physics included, the tower cannot fall), the platform
    // gameplay stops (Ф6). «Продолжить», settings, or back to the main menu (the run is abandoned).
    public sealed class PauseScreen : UiScreen
    {
        [SerializeField] private TMP_Text title;
        [SerializeField] private Button resumeButton;
        [SerializeField] private TMP_Text resumeLabel;
        [SerializeField] private Button settingsButton;
        [SerializeField] private TMP_Text settingsLabel;
        [SerializeField] private Button menuButton;
        [SerializeField] private TMP_Text menuLabel;

        private PauseService _pause;
        private RunController _run;
        private LocalizationService _localization;
        private UIRoot _root;

        public void Init(GameContext context, LocalizationService localization, UIRoot root)
        {
            _pause = context.Pause;
            _run = context.Run;
            _localization = localization;
            _root = root;
            resumeButton.onClick.AddListener(Resume);
            settingsButton.onClick.AddListener(_root.OpenSettings);
            menuButton.onClick.AddListener(ToMenu);
            _localization.LanguageChanged += Refresh;
            Refresh();
        }

        private void OnDestroy()
        {
            if (_localization != null)
                _localization.LanguageChanged -= Refresh;
        }

        public override void Show()
        {
            base.Show();
            _pause.Pause(PauseReason.Menu);
        }

        public override void Hide()
        {
            base.Hide();
            _pause?.Resume(PauseReason.Menu);
        }

        private void Resume() => _root.CloseScreen(this);

        private void ToMenu()
        {
            _root.CloseAllScreens();
            _run.GoToMenu();
        }

        private void Refresh()
        {
            title.text = _localization.Get(UiKeys.Pause);
            resumeLabel.text = _localization.Get(UiKeys.Resume);
            settingsLabel.text = _localization.Get(UiKeys.Settings);
            menuLabel.text = _localization.Get(UiKeys.Menu);
        }
    }
}
