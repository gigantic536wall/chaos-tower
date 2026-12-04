using System;
using ChaosTower.Core.Interfaces;

namespace ChaosTower.Core.Physics
{
    // The only thing that advances 2D physics (D2): Physics2D.simulationMode = Script, fixed steps from accumulated
    // frame time, at most maxStepsPerFrame per frame. Time beyond the cap is dropped, so a slow frame slows the game
    // down instead of teleporting bodies. Pause = TickRunner stops ticking; slow motion = TimeScale < 1 (no Time.timeScale).
    public sealed class PhysicsStepper : ITickable
    {
        // Float error must not turn one step per 1/60 s frame into an alternating 0 / 2 pattern.
        private const float Epsilon = 1e-4f;

        private readonly float _stepSeconds;
        private readonly int _maxStepsPerFrame;
        private readonly Action<float> _simulate;
        private float _accumulator;
        private float _timeScale = 1f;

        public PhysicsStepper(float stepSeconds, int maxStepsPerFrame, Action<float> simulate)
        {
            if (stepSeconds <= 0f)
                throw new ArgumentOutOfRangeException(nameof(stepSeconds));
            if (maxStepsPerFrame < 1)
                throw new ArgumentOutOfRangeException(nameof(maxStepsPerFrame));
            _stepSeconds = stepSeconds;
            _maxStepsPerFrame = maxStepsPerFrame;
            _simulate = simulate ?? throw new ArgumentNullException(nameof(simulate));
        }

        // Before every step, with the step length: wind and other forces are applied only here.
        public event Action<float> BeforeStep;

        public float StepSeconds => _stepSeconds;

        public int StepsLastFrame { get; private set; }

        public long TotalSteps { get; private set; }

        public float SimulatedSeconds => TotalSteps * _stepSeconds;

        // 1 = real time, 0.4 = slow motion after a fall, 0 = frozen without pausing the rest of the game.
        public float TimeScale
        {
            get => _timeScale;
            set => _timeScale = value < 0f ? 0f : value > 1f ? 1f : value;
        }

        public void Tick(float deltaTime)
        {
            if (deltaTime > 0f)
                _accumulator += deltaTime * _timeScale;

            int steps = 0;
            float threshold = _stepSeconds * (1f - Epsilon);
            while (_accumulator >= threshold && steps < _maxStepsPerFrame)
            {
                BeforeStep?.Invoke(_stepSeconds);
                _simulate(_stepSeconds);
                _accumulator -= _stepSeconds;
                steps++;
            }

            if (_accumulator < 0f)
                _accumulator = 0f;
            else if (_accumulator >= threshold)
            {
                // Over the cap: drop whole steps, keep the fraction (float remainder can land just below one step).
                _accumulator %= _stepSeconds;
                if (_accumulator >= threshold)
                    _accumulator = 0f;
            }

            StepsLastFrame = steps;
            TotalSteps += steps;
        }

        // A new run or a resumed tab starts without a backlog.
        public void ResetAccumulator() => _accumulator = 0f;
    }
}
