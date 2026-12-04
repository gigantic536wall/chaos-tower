using System;
using ChaosTower.Core.Interfaces;
using ChaosTower.Gameplay.Data;
using ChaosTower.Gameplay.Run;
using ChaosTower.Gameplay.Tower;
using UnityEngine;

namespace ChaosTower.Gameplay.Sky
{
    // The sky behind everything: a fill in the bottom colour and a white-to-clear gradient tinted with the top colour,
    // both children of the camera, stretched over the view (Camera phase, after the rig). Colours follow the tower
    // height (SkyConfig, recomputed only when the height changes). Entering a higher zone for the first time in a run
    // raises ZoneEntered (UI shows a toast with its name). Clouds and stars are static world decor (SceneBuilder).
    public sealed class SkyView : MonoBehaviour, ITickable
    {
        private const float Margin = 1.1f;

        [SerializeField] private Camera targetCamera;
        [SerializeField] private SpriteRenderer fill;
        [SerializeField] private SpriteRenderer gradient;

        private SkyConfig _config;
        private TowerService _tower;
        private RunController _run;
        private float _size = -1f;
        private float _aspect = -1f;
        private int _zoneThisRun;

        // Index into SkyConfig.zones.
        public event Action<int> ZoneEntered;

        public SkyConfig Config => _config;

        public void Init(SkyConfig config, TowerService tower, RunController run)
        {
            _config = config;
            _tower = tower;
            _run = run;
            _tower.HeightChanged += OnHeightChanged;
            _run.StateChanged += OnRunStateChanged;
            OnHeightChanged(_tower.HeightCm);
        }

        private void OnDestroy()
        {
            if (_tower == null)
                return;
            _tower.HeightChanged -= OnHeightChanged;
            _run.StateChanged -= OnRunStateChanged;
        }

        public void Tick(float deltaTime)
        {
            float size = targetCamera.orthographicSize;
            float aspect = targetCamera.aspect;
            if (size == _size && aspect == _aspect)
                return;
            _size = size;
            _aspect = aspect;
            var scale = new Vector3(2f * size * aspect * Margin, 2f * size * Margin, 1f);
            fill.transform.localScale = scale;
            gradient.transform.localScale = scale;
        }

        private void OnRunStateChanged(RunState state)
        {
            if (state == RunState.Playing && _tower.Top < 0.01f)
                _zoneThisRun = 0; // a new run (a revive keeps the zones already announced)
        }

        private void OnHeightChanged(int heightCm)
        {
            float height = heightCm * 0.01f;
            _config.ColorsAt(height, out Color top, out Color bottom);
            fill.color = bottom;
            gradient.color = top;
            int zone = _config.ZoneAt(height);
            if (zone > _zoneThisRun && _run.State == RunState.Playing)
            {
                _zoneThisRun = zone;
                ZoneEntered?.Invoke(zone);
            }
        }
    }
}
