#if DEBUG
using ChaosTower.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ChaosTower.Gameplay.DevTools
{
    // Debug only: P toggles the Menu pause, T adds 30 m of tower, R restarts the run. Own Update because TickRunner stops while paused.
    public sealed class DevHotkeys : MonoBehaviour
    {
        private const int TowerMeters = 30;

        private PauseService _pause;
        private DevTowerSpawner _tower;
        private Run.RunController _run;

        public void Init(GameContext context)
        {
            _pause = context.Pause;
            _tower = new DevTowerSpawner(context);
            _run = context.Run;
        }

        public void AddTower() => _tower?.AddMeters(TowerMeters);

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (_pause == null || keyboard == null)
                return;
            if (keyboard.pKey.wasPressedThisFrame)
            {
                if ((_pause.Reasons & PauseReason.Menu) != 0)
                    _pause.Resume(PauseReason.Menu);
                else
                    _pause.Pause(PauseReason.Menu);
            }
            if (keyboard.tKey.wasPressedThisFrame)
                AddTower();
            if (keyboard.rKey.wasPressedThisFrame)
                _run.StartRun();
        }
    }
}
#endif
