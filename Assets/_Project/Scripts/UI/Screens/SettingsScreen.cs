using ChaosTower.Gameplay;
using ChaosTower.Gameplay.Settings;
using ChaosTower.UI.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChaosTower.UI.Screens
{
    // Settings: sound and music switches, language (until the SDK gives it in Ф6 the player can switch here), close.
    public sealed class SettingsScreen : UiScreen
    {
        [SerializeField] private TMP_Text title;
        [SerializeField] private Button soundButton;
        [SerializeField] private TMP_Text soundLabel;
        [SerializeField] private Button musicButton;
        [SerializeField] private TMP_Text musicLabel;
        [SerializeField] private Button languageButton;
        [SerializeField] private TMP_Text languageLabel;
        [SerializeField] private Button closeButton;
        [SerializeField] private TMP_Text closeLabel;

        private SettingsService _settings;
        private LocalizationService _localization;
        private UIRoot _root;

        public void Init(GameContext context, LocalizationService localization, UIRoot root)
        {
            _settings = context.Settings;
            _localization = localization;
            _root = root;
            soundButton.onClick.AddListener(ToggleSound);
            musicButton.onClick.AddListener(ToggleMusic);
            languageButton.onClick.AddListener(ToggleLanguage);
            closeButton.onClick.AddListener(Close);
            _settings.Changed += Refresh;
            _localization.LanguageChanged += Refresh;
            Refresh();
        }

        private void OnDestroy()
        {
            if (_settings == null)
                return;
            _settings.Changed -= Refresh;
            _localization.LanguageChanged -= Refresh;
        }

        private void ToggleSound() => _settings.SoundOn = !_settings.SoundOn;

        private void ToggleMusic() => _settings.MusicOn = !_settings.MusicOn;

        private void ToggleLanguage() =>
            _localization.SetLanguage(_localization.Language == LocalizationService.Russian
                ? LocalizationService.English
                : LocalizationService.Russian);

        private void Close() => _root.CloseScreen(this);

        private void Refresh()
        {
            title.text = _localization.Get(UiKeys.Settings);
            soundLabel.text = Switch(UiKeys.Sound, _settings.SoundOn);
            musicLabel.text = Switch(UiKeys.Music, _settings.MusicOn);
            languageLabel.text = _localization.Get(UiKeys.Language) + ": " +
                                 (_localization.Language == LocalizationService.Russian ? "Русский" : "English");
            closeLabel.text = _localization.Get(UiKeys.Close);
        }

        private string Switch(string key, bool on) =>
            _localization.Get(key) + ": " + _localization.Get(on ? UiKeys.On : UiKeys.Off);
    }
}
