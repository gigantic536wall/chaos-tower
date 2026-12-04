using System.Collections.Generic;
using ChaosTower.Core.Interfaces;
using UnityEngine;

namespace ChaosTower.Gameplay.Input
{
    // Collects every source once per frame (TickPhase.Input) and turns the requests into aim state:
    // absolute target first, then relative movement, clamped to the limits; rotation wraps in quarter turns.
    public sealed class AimInputAggregator : IAimInput, ITickable
    {
        private readonly List<IAimInputSource> _sources = new List<IAimInputSource>(3);
        private float _minX = -3f;
        private float _maxX = 3f;
        private bool _enabled = true;
        private float _dropBlockedUntil = float.NegativeInfinity;

        // s: after the aim is switched on (a new move, back from a screen) a drop is ignored for this long — the click
        // or tap that pressed «Играть» / «Продолжить» must not also drop the first piece.
        public const float DropGuardSeconds = 0.2f;

        public float AimX { get; private set; }
        public int QuarterTurns { get; private set; }
        public int RotateThisFrame { get; private set; }
        public bool DropRequested { get; private set; }
        public int CardRequested { get; private set; } = -1;

        public bool Enabled
        {
            get => _enabled;
            set
            {
                if (value && !_enabled)
                    _dropBlockedUntil = Time.unscaledTime + DropGuardSeconds;
                _enabled = value;
                if (!value)
                    ClearRequests();
            }
        }

        public void Add(IAimInputSource source)
        {
            if (source != null && !_sources.Contains(source))
                _sources.Add(source);
        }

        public void SetLimits(float minX, float maxX)
        {
            _minX = Mathf.Min(minX, maxX);
            _maxX = Mathf.Max(minX, maxX);
            AimX = Mathf.Clamp(AimX, _minX, _maxX);
        }

        public void SetAim(float x, int quarterTurns)
        {
            AimX = Mathf.Clamp(x, _minX, _maxX);
            QuarterTurns = Wrap(quarterTurns);
        }

        public void Tick(float deltaTime)
        {
            AimInputFrame frame = AimInputFrame.Empty;
            for (int i = 0; i < _sources.Count; i++)
                _sources[i].Read(deltaTime, ref frame);

            if (!_enabled)
            {
                ClearRequests();
                return;
            }

            float x = frame.HasTargetX ? frame.TargetX : AimX;
            AimX = Mathf.Clamp(x + frame.DeltaX, _minX, _maxX);
            RotateThisFrame = frame.Rotate;
            QuarterTurns = Wrap(QuarterTurns + frame.Rotate);
            DropRequested = frame.Drop && Time.unscaledTime >= _dropBlockedUntil;
            CardRequested = frame.SelectCard;
        }

        private void ClearRequests()
        {
            RotateThisFrame = 0;
            DropRequested = false;
            CardRequested = -1;
        }

        private static int Wrap(int quarterTurns) => ((quarterTurns % 4) + 4) % 4;
    }
}
