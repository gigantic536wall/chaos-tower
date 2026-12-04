using System;
using ChaosTower.Core.Physics;
using ChaosTower.Core.Random;
using ChaosTower.Gameplay.Data;
using ChaosTower.Gameplay.Pieces;

namespace ChaosTower.Gameplay.Wind
{
    // Wind of the current move: rolled from the run's seed by the difficulty band, shown before the drop, and applied
    // as a sideways force m × a before every physics step — only to the released piece and only until its first
    // contact. Pieces already on the tower are never pushed, otherwise the tower would fall «by itself».
    public sealed class WindService : IDisposable
    {
        private readonly PhysicsStepper _physics;
        private readonly DifficultyConfig _difficulty;
        private Piece _target;

        public WindService(PhysicsStepper physics, DifficultyConfig difficulty)
        {
            _physics = physics;
            _difficulty = difficulty;
            _physics.BeforeStep += OnBeforeStep;
        }

        public event Action WindChanged;

        // 0 = calm, 1–3 = wind levels of the bands.
        public int Level { get; private set; }

        // m/s², positive = to the right.
        public float Acceleration { get; private set; }

        public void Roll(int bandIndex, SeededRandom random)
        {
            DifficultyConfig.Band band = _difficulty.bands[bandIndex];
            float strength = _difficulty.WindAccel(band, random.NextFloat());
            bool toTheRight = (random.NextUInt() & 1u) == 0u; // drawn even when calm: the card sequence stays the same
            Set(band.windLevel, toTheRight ? strength : -strength);
        }

        // Direct setting for tests and debug tools.
        public void Set(int level, float acceleration)
        {
            Level = level;
            Acceleration = level == 0 ? 0f : acceleration;
            WindChanged?.Invoke();
        }

        public void Calm()
        {
            _target = null;
            Set(0, 0f);
        }

        public void SetTarget(Piece piece) => _target = piece;

        public void Dispose() => _physics.BeforeStep -= OnBeforeStep;

        private void OnBeforeStep(float stepSeconds)
        {
            if (_target == null)
                return;
            if (_target.State != PieceState.Falling || _target.HasTouched)
            {
                _target = null;
                return;
            }
            if (Acceleration != 0f)
                _target.Body.AddForce(new UnityEngine.Vector2(Acceleration * _target.Body.mass, 0f));
        }
    }
}
