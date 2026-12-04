using System;
using System.Collections.Generic;
using ChaosTower.Core.Interfaces;
using ChaosTower.Core.Physics;
using ChaosTower.Gameplay.Data;
using UnityEngine;

namespace ChaosTower.Gameplay.Pieces
{
    // Released pieces (Docs/GAME_DESIGN.md → «Физика башни»): limits the fall speed before every physics step,
    // first contact → Landed, still for settleTime → Settled (moving again → Landed), centre of mass below the platform
    // top by fallMargin → Fallen (once). Fallen pieces go back to the pool after fallenRecycleAfter or far below.
    // Frozen pieces are skipped: TowerService freezes them. Ticked in TickPhase.Logic, before the tower and the aim.
    public sealed class PieceSystem : ITickable, IDisposable
    {
        private const float LostBelowY = -30f;

        private readonly List<Piece> _active = new List<Piece>(256);
        private readonly List<float> _fallenFor = new List<float>(256);
        private readonly PhysicsStepper _physics;
        private readonly PiecePool _pool;
        private readonly PhysicsConfig _config;
        private readonly RunConfig _run;

        public PieceSystem(PhysicsStepper physics, PiecePool pool, PhysicsConfig config, RunConfig run)
        {
            _physics = physics;
            _pool = pool;
            _config = config;
            _run = run;
            _physics.BeforeStep += OnBeforeStep;
        }

        public event Action<Piece> PieceLanded;
        public event Action<Piece> PieceSettled;
        public event Action<Piece> PieceFallen;

        public IReadOnlyList<Piece> Active => _active;

        // Highest top of the pieces that touched the tower (not falling, not fallen); where the next piece is held.
        public float HighestTop { get; private set; }

        // Bodies the physics still simulates as dynamic (everything that is not frozen). D3 keeps this ≤ 30.
        public int DynamicCount { get; private set; }

        public void Add(Piece piece)
        {
            _active.Add(piece);
            _fallenFor.Add(0f);
        }

        public void Tick(float deltaTime)
        {
            float top = 0f;
            int dynamic = 0;
            float settleSpeedSqr = _config.settleSpeed * _config.settleSpeed;

            for (int i = _active.Count - 1; i >= 0; i--)
            {
                Piece piece = _active[i];
                PieceState state = piece.State;
                if (state == PieceState.Frozen)
                {
                    top = Mathf.Max(top, piece.FrozenTop);
                    continue;
                }
                dynamic++;

                Rigidbody2D body = piece.Body;
                if (state == PieceState.Fallen)
                {
                    _fallenFor[i] += deltaTime;
                    if (_fallenFor[i] >= _run.fallenRecycleAfter || body.position.y < LostBelowY)
                        Recycle(i);
                    continue;
                }

                if (body.worldCenterOfMass.y < -_run.fallMargin)
                {
                    piece.MarkFallen();
                    PieceFallen?.Invoke(piece);
                    continue;
                }

                if (state == PieceState.Falling)
                {
                    if (!piece.HasTouched)
                        continue;
                    piece.MarkLanded();
                    state = PieceState.Landed;
                    PieceLanded?.Invoke(piece);
                }

                bool still = body.linearVelocity.sqrMagnitude < settleSpeedSqr
                             && Mathf.Abs(body.angularVelocity) < _config.settleAngularDeg;
                piece.UpdateStill(still, deltaTime);
                if (state == PieceState.Landed && piece.StillTime >= _config.settleTime)
                {
                    piece.MarkSettled();
                    PieceSettled?.Invoke(piece);
                }
                else if (state == PieceState.Settled && !still)
                {
                    piece.MarkUnsettled();
                }

                top = Mathf.Max(top, piece.WorldBounds.max.y);
            }

            HighestTop = top;
            DynamicCount = dynamic;
        }

        public void ReleaseAll()
        {
            for (int i = 0; i < _active.Count; i++)
                _pool.Release(_active[i]);
            _active.Clear();
            _fallenFor.Clear();
            HighestTop = 0f;
            DynamicCount = 0;
        }

        public void Dispose() => _physics.BeforeStep -= OnBeforeStep;

        private void Recycle(int index)
        {
            _pool.Release(_active[index]);
            int last = _active.Count - 1;
            _active[index] = _active[last];
            _fallenFor[index] = _fallenFor[last];
            _active.RemoveAt(last);
            _fallenFor.RemoveAt(last);
        }

        private void OnBeforeStep(float stepSeconds)
        {
            for (int i = 0; i < _active.Count; i++)
                if (_active[i].State == PieceState.Falling)
                    _active[i].LimitFallSpeed(_config.maxFallSpeed);
        }
    }
}
