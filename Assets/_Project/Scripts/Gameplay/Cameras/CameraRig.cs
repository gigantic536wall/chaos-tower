using ChaosTower.Core.Interfaces;
using ChaosTower.Gameplay.Data;
using ChaosTower.Gameplay.Run;
using UnityEngine;

namespace ChaosTower.Gameplay.Cameras
{
    // Orthographic camera: frame size from the screen aspect (≥ 10 m wide in any orientation), smooth rise after the
    // tower top while playing; on the collapse it zooms out to show the whole tower and stays there until the next
    // run. Ticked in TickPhase.Camera; recomputes the size when the screen is resized or rotated. Shake() adds a short
    // decaying jitter on top (hard landings, falls, the collapse).
    public sealed class CameraRig : MonoBehaviour, ITickable
    {
        [SerializeField] private Camera targetCamera;

        private CameraConfig _config;
        private FxConfig _fx;
        private float _trauma;
        private float _shakeTime;
        private Vector2 _shake;
        private RunController _run;
        private float _towerTop;
        private float _baseSize;
        private float _velocityY;
        private float _velocitySize;
        private bool _wholeTower;
        private int _screenWidth;
        private int _screenHeight;

        public Camera Camera => targetCamera;

        public void Init(GameContext context)
        {
            _config = context.Config.camera;
            _fx = context.Config.fx;
            _run = context.Run;
            _run.StateChanged += OnRunStateChanged;
            targetCamera.orthographic = true;
            UpdateBaseSize();
            targetCamera.orthographicSize = _baseSize;
            SnapToTarget();
        }

        public void SetTowerTop(float top) => _towerTop = top;

        // Strength 0…1; the strongest recent shake wins and fades by FxConfig.shakeDecay per second.
        public void Shake(float strength) => _trauma = Mathf.Clamp01(Mathf.Max(_trauma, strength));

        public void Tick(float deltaTime)
        {
            if (_config == null)
                return;
            if (Screen.width != _screenWidth || Screen.height != _screenHeight)
                UpdateBaseSize();

            float targetSize = _wholeTower ? CameraMath.CollapseSize(_towerTop, _baseSize, _config) : _baseSize;
            float size = Mathf.SmoothDamp(targetCamera.orthographicSize, targetSize, ref _velocitySize,
                _config.followSmoothTime, Mathf.Infinity, deltaTime);
            targetCamera.orthographicSize = size;

            float targetY = _wholeTower
                ? CameraMath.PlatformAnchoredY(size, _config)
                : CameraMath.TargetY(_towerTop, size, _config);
            Vector3 position = transform.position - (Vector3)_shake; // follow without last frame's shake
            position.y = Mathf.SmoothDamp(position.y, targetY, ref _velocityY, _config.followSmoothTime, Mathf.Infinity, deltaTime);
            _shake = NextShake(deltaTime);
            transform.position = position + (Vector3)_shake;
        }

        public void SnapToTarget()
        {
            Vector3 position = transform.position - (Vector3)_shake;
            _shake = Vector2.zero;
            position.y = CameraMath.TargetY(_towerTop, targetCamera.orthographicSize, _config);
            transform.position = position;
            _velocityY = 0f;
            _velocitySize = 0f;
        }

        private void OnDestroy()
        {
            if (_run != null)
                _run.StateChanged -= OnRunStateChanged;
        }

        private void OnRunStateChanged(RunState state) => _wholeTower = state != RunState.Playing;

        // Perlin noise (not gameplay randomness): offset = trauma² × max offset.
        private Vector2 NextShake(float deltaTime)
        {
            if (_trauma <= 0f || _fx == null)
                return Vector2.zero;
            _trauma = Mathf.Max(0f, _trauma - _fx.shakeDecay * deltaTime);
            _shakeTime += deltaTime * _fx.shakeFrequency;
            float amount = _trauma * _trauma * _fx.shakeMaxOffset;
            return new Vector2(Mathf.PerlinNoise(_shakeTime, 0.3f) * 2f - 1f, Mathf.PerlinNoise(0.7f, _shakeTime) * 2f - 1f) * amount;
        }

        private void UpdateBaseSize()
        {
            _screenWidth = Screen.width;
            _screenHeight = Screen.height;
            float aspect = _screenHeight > 0 ? (float)_screenWidth / _screenHeight : 1f;
            _baseSize = CameraMath.OrthographicSize(aspect, _config);
        }
    }
}
