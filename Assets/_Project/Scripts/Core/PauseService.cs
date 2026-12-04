using System;

namespace ChaosTower.Core
{
    // The game is paused while at least one reason is set, so e.g. a closed ad cannot unpause a hidden tab.
    // While paused nothing ticks, so PhysicsStepper takes no steps and the tower cannot fall.
    public sealed class PauseService
    {
        private PauseReason _reasons;

        public event Action<bool> PausedChanged;

        // A reason that was not set before, even when the game was already paused for another one
        // (a hidden tab over the pause menu must still flush the save).
        public event Action<PauseReason> ReasonAdded;

        // The set of reasons changed (any add or remove), with the new set.
        public event Action<PauseReason> ReasonsChanged;

        public bool IsPaused => _reasons != PauseReason.None;

        public PauseReason Reasons => _reasons;

        public void Pause(PauseReason reason)
        {
            PauseReason added = reason & ~_reasons;
            SetReasons(_reasons | reason);
            if (added != PauseReason.None)
                ReasonAdded?.Invoke(added);
        }

        public void Resume(PauseReason reason) => SetReasons(_reasons & ~reason);

        private void SetReasons(PauseReason reasons)
        {
            bool wasPaused = IsPaused;
            bool changed = reasons != _reasons;
            _reasons = reasons;
            if (changed)
                ReasonsChanged?.Invoke(reasons);
            if (wasPaused != IsPaused)
                PausedChanged?.Invoke(IsPaused);
        }
    }
}
