using ChaosTower.Gameplay.Data;

namespace ChaosTower.Gameplay.Quality
{
    // Measures FPS over one-second windows and reports when it stayed below lowFps for lowFpsSeconds in a row.
    // Ignores the warm-up after start and single long frames (a tab coming back, the end of an ad).
    public sealed class FpsWatchdog
    {
        private const float Window = 1f;

        private readonly QualityConfig _config;
        private float _warmupLeft;
        private float _windowTime;
        private int _windowFrames;
        private float _lowTime;

        public FpsWatchdog(QualityConfig config)
        {
            _config = config;
            _warmupLeft = config.warmupSeconds;
        }

        // True once per slow stretch; the count starts again after that.
        public bool AddFrame(float unscaledDeltaTime)
        {
            if (unscaledDeltaTime <= 0f || unscaledDeltaTime > _config.maxFrameSeconds)
                return false;
            if (_warmupLeft > 0f)
            {
                _warmupLeft -= unscaledDeltaTime;
                return false;
            }
            _windowTime += unscaledDeltaTime;
            _windowFrames++;
            if (_windowTime < Window)
                return false;

            float fps = _windowFrames / _windowTime;
            _lowTime = fps < _config.lowFps ? _lowTime + _windowTime : 0f;
            _windowTime = 0f;
            _windowFrames = 0;
            if (_lowTime < _config.lowFpsSeconds)
                return false;
            _lowTime = 0f;
            return true;
        }
    }
}
