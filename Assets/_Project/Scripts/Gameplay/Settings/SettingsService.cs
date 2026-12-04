using System;
using ChaosTower.Gameplay.Save;

namespace ChaosTower.Gameplay.Settings
{
    // Sound and music switches (saved in GameProgress.settings). The audio manager (Ф8) and the auto-save (Ф6) listen.
    public sealed class SettingsService
    {
        private readonly SettingsData _settings;

        public SettingsService(GameProgress progress)
        {
            _settings = progress.settings;
        }

        public event Action Changed;

        public bool SoundOn
        {
            get => _settings.soundOn;
            set
            {
                if (_settings.soundOn == value)
                    return;
                _settings.soundOn = value;
                Changed?.Invoke();
            }
        }

        public bool MusicOn
        {
            get => _settings.musicOn;
            set
            {
                if (_settings.musicOn == value)
                    return;
                _settings.musicOn = value;
                Changed?.Invoke();
            }
        }
    }
}
