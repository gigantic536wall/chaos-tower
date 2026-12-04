using ChaosTower.Core;
using ChaosTower.Core.Platform;
using ChaosTower.Gameplay.Run;
using ChaosTower.Gameplay.Save;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ChaosTower.App
{
    // A hidden tab or lost focus (browser) and the platform's own pause pause the game (the hidden-tab pause also
    // flushes the save, AutoSave). The platform's gameplay (GameplayAPI) runs only while a run is played and nothing
    // pauses it: start / stop are sent on changes only. Focus is ignored in the editor, where it moves to other
    // windows all the time. An account change (guest → logged in) stops saving and restarts the scene, which loads
    // and merges that account's progress. No flush there: the cloud already belongs to the new account, and the
    // local copy is at most a second behind.
    public sealed class AppLifecycle : MonoBehaviour
    {
        private PauseService _pause;
        private IPlatformService _platform;
        private SaveService _save;
        private RunController _run;
        private bool _gameplay;

        public void Init(PauseService pause, IPlatformService platform, SaveService save, RunController run)
        {
            _pause = pause;
            _platform = platform;
            _save = save;
            _run = run;
            _platform.PlatformPauseChanged += OnPlatformPause;
            _platform.AccountChanged += OnAccountChanged;
            _pause.PausedChanged += OnPausedChanged;
            _run.StateChanged += OnRunStateChanged;
            RefreshGameplay();
        }

        private void OnDestroy()
        {
            if (_platform == null)
                return;
            _platform.PlatformPauseChanged -= OnPlatformPause;
            _platform.AccountChanged -= OnAccountChanged;
            _pause.PausedChanged -= OnPausedChanged;
            _run.StateChanged -= OnRunStateChanged;
            if (_gameplay)
                _platform.GameplayStop();
        }

        private void OnApplicationFocus(bool hasFocus) => SetHidden(!hasFocus);

        private void OnApplicationPause(bool paused) => SetHidden(paused);

        private void SetHidden(bool hidden)
        {
            if (Application.isEditor || _pause == null || hidden == ((_pause.Reasons & PauseReason.TabHidden) != 0))
                return;
            if (hidden)
                _pause.Pause(PauseReason.TabHidden);
            else
                _pause.Resume(PauseReason.TabHidden);
        }

        private void OnPausedChanged(bool paused) => RefreshGameplay();

        private void OnRunStateChanged(RunState state) => RefreshGameplay();

        private void RefreshGameplay()
        {
            bool gameplay = _run.State == RunState.Playing && !_pause.IsPaused;
            if (gameplay == _gameplay)
                return;
            _gameplay = gameplay;
            if (gameplay)
                _platform.GameplayStart();
            else
                _platform.GameplayStop();
        }

        private void OnAccountChanged()
        {
            _save.Suspend();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        private void OnPlatformPause(bool paused)
        {
            if (paused)
                _pause.Pause(PauseReason.Platform);
            else
                _pause.Resume(PauseReason.Platform);
        }
    }
}
