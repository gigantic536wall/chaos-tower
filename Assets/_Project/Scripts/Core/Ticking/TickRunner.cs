using ChaosTower.Core.Interfaces;
using UnityEngine;

namespace ChaosTower.Core.Ticking
{
    // The single Update for game logic: ticks registered ITickables unless the game is paused.
    public sealed class TickRunner : MonoBehaviour
    {
        private readonly TickScheduler _scheduler = new TickScheduler();
        private PauseService _pause;
        private bool _running;

        public void Init(PauseService pause) => _pause = pause;

        // Called by GameBootstrap once the game is ready (last initialization step).
        public void StartTicking() => _running = true;

        public void Register(ITickable tickable, TickPhase phase = TickPhase.Logic) => _scheduler.Register(tickable, phase);

        public void Unregister(ITickable tickable) => _scheduler.Unregister(tickable);

        private void Update()
        {
            if (!_running || _pause.IsPaused)
                return;
            _scheduler.TickAll(Time.deltaTime);
        }
    }
}
