using ChaosTower.Core;
using ChaosTower.Gameplay.Data;
using ChaosTower.Gameplay.Economy;
using ChaosTower.Gameplay.Pieces;
using ChaosTower.Gameplay.Records;
using ChaosTower.Gameplay.Run;
using ChaosTower.Gameplay.Settings;
using ChaosTower.Gameplay.Sky;
using UnityEngine;

namespace ChaosTower.Gameplay.Audio
{
    // All sounds, from the owners' events: a landing by impact strength, a fall, the collapse, the revive, a new
    // record, a new sky zone, coins (throttled), UI buttons (PlayButton). Music loops. Sound / music switches come from
    // SettingsService; an ad, a hidden tab or the platform's pause silence everything (AudioListener.pause), the pause
    // menu does not. A small round-robin pool of sources: no allocations while playing.
    public sealed class AudioManager : MonoBehaviour
    {
        private const PauseReason Silence = PauseReason.Ad | PauseReason.TabHidden | PauseReason.Platform;

        [SerializeField] private AudioSource music;
        [SerializeField] private AudioSource[] sfx;

        private AudioConfig _config;
        private PieceSystem _pieces;
        private RunController _run;
        private RecordService _records;
        private RunScore _score;
        private SkyView _sky;
        private SettingsService _settings;
        private PauseService _pause;
        private RunState _state;
        private int _nextSource;
        private int _nextImpact;
        private int _coins;
        private float _lastCoin = float.NegativeInfinity;

        public void Init(GameContext context)
        {
            _config = context.Config.audio;
            _pieces = context.Pieces;
            _run = context.Run;
            _records = context.Records;
            _score = context.Score;
            _sky = context.Sky;
            _settings = context.Settings;
            _pause = context.Pause;
            _state = _run.State;
            _pieces.PieceLanded += OnLanded;
            _pieces.PieceFallen += OnFallen;
            _run.StateChanged += OnStateChanged;
            _records.NewRecord += OnNewRecord;
            _score.RunCoinsChanged += OnRunCoins;
            _sky.ZoneEntered += OnZone;
            _settings.Changed += ApplySettings;
            _pause.ReasonsChanged += OnPauseReasons;

            music.clip = _config.music;
            music.loop = true;
            music.volume = _config.musicVolume;
            ApplySettings();
            music.Play();
        }

        private void OnDestroy()
        {
            if (_pieces == null)
                return;
            _pieces.PieceLanded -= OnLanded;
            _pieces.PieceFallen -= OnFallen;
            _run.StateChanged -= OnStateChanged;
            _records.NewRecord -= OnNewRecord;
            _score.RunCoinsChanged -= OnRunCoins;
            _sky.ZoneEntered -= OnZone;
            _settings.Changed -= ApplySettings;
            _pause.ReasonsChanged -= OnPauseReasons;
            AudioListener.pause = false;
        }

        public void PlayButton() => Play(_config.button, 0.6f, 1f);

        private void OnLanded(Piece piece)
        {
            float speed = piece.FirstImpactSpeed;
            if (speed < _config.impactMinSpeed || _config.impacts.Length == 0)
                return;
            float k = Mathf.InverseLerp(_config.impactMinSpeed, _config.impactMaxSpeed, speed);
            AudioClip clip = _config.impacts[_nextImpact++ % _config.impacts.Length];
            Play(clip, Mathf.Lerp(_config.impactMinVolume, 1f, k), Mathf.Lerp(_config.impactPitch.x, _config.impactPitch.y, k));
        }

        private void OnFallen(Piece piece)
        {
            if (_run.State != RunState.Menu)
                Play(_config.fall, 0.8f, 1f);
        }

        private void OnStateChanged(RunState state)
        {
            if (state == RunState.Collapse)
                Play(_config.collapse, 1f, 1f);
            else if (state == RunState.Playing && _state == RunState.ReviveOffer)
                Play(_config.revive, 0.9f, 1f);
            _state = state;
        }

        private void OnNewRecord(int heightCm) => Play(_config.record, 1f, 1f);

        private void OnZone(int zone) => Play(_config.zone, 0.9f, 1f);

        private void OnRunCoins(int coins)
        {
            bool earned = coins > _coins;
            _coins = coins;
            if (!earned || Time.unscaledTime - _lastCoin < _config.coinCooldown)
                return;
            _lastCoin = Time.unscaledTime;
            Play(_config.coin, 0.5f, 1f);
        }

        private void ApplySettings()
        {
            music.mute = !_settings.MusicOn;
            for (int i = 0; i < sfx.Length; i++)
                sfx[i].mute = !_settings.SoundOn;
        }

        private void OnPauseReasons(PauseReason reasons) => AudioListener.pause = (reasons & Silence) != 0;

        private void Play(AudioClip clip, float volume, float pitch)
        {
            if (clip == null || sfx.Length == 0)
                return;
            AudioSource source = sfx[_nextSource];
            _nextSource = (_nextSource + 1) % sfx.Length;
            source.pitch = pitch;
            source.PlayOneShot(clip, volume * _config.sfxVolume);
        }
    }
}
