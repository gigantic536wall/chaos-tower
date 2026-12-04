using System;
using System.Collections.Generic;
using ChaosTower.Core.Interfaces;
using ChaosTower.Gameplay.Data;
using ChaosTower.Gameplay.Pieces;
using UnityEngine;

namespace ChaosTower.Gameplay.Tower
{
    // Tower height and the chaos zone. 5 times a second: Top = highest piece that has settled at least once (or froze) (the platform top is 0),
    // height in centimetres, best height of the run. 4 times a second: freezes settled pieces below the chaos floor (D3),
    // so the number of dynamic bodies does not grow with the tower. Ticked after PieceSystem.
    public sealed class TowerService : ITickable
    {
        private const float HeightInterval = 0.2f;
        private const float FreezeInterval = 0.25f;

        private readonly PieceSystem _pieces;
        private readonly RunConfig _run;
        private float _heightTimer;
        private float _freezeTimer;

        public TowerService(PieceSystem pieces, RunConfig run)
        {
            _pieces = pieces;
            _run = run;
        }

        // Fires with the new height in centimetres.
        public event Action<int> HeightChanged;

        public float Top { get; private set; }
        public int HeightCm { get; private set; }
        public int BestHeightCm { get; private set; }
        public float ChaosFloor => Top - _run.chaosZone;

        public void Tick(float deltaTime)
        {
            _heightTimer += deltaTime;
            if (_heightTimer >= HeightInterval)
            {
                _heightTimer = 0f;
                UpdateHeight();
            }

            _freezeTimer += deltaTime;
            if (_freezeTimer >= FreezeInterval)
            {
                _freezeTimer = 0f;
                FreezeBelowChaosZone();
            }
        }

        // The whole current tower stops moving at once (the debug tower).
        public void FreezeAll()
        {
            IReadOnlyList<Piece> pieces = _pieces.Active;
            for (int i = 0; i < pieces.Count; i++)
            {
                PieceState state = pieces[i].State;
                if (state == PieceState.Landed || state == PieceState.Settled)
                    pieces[i].Freeze(_run.frozenBrightness);
            }
            UpdateHeight();
        }

        // Revive: what stands over the platform stops at once; collapse debris beside or below it is dropped (it is
        // marked fallen without costing a heart and goes back to the pool), otherwise it would hang in the air.
        public void FreezeForRevive()
        {
            float half = _run.platformWidth * 0.5f;
            IReadOnlyList<Piece> pieces = _pieces.Active;
            for (int i = 0; i < pieces.Count; i++)
            {
                Piece piece = pieces[i];
                if (piece.State != PieceState.Landed && piece.State != PieceState.Settled)
                    continue;
                Vector3 center = piece.WorldBounds.center;
                if (center.y > 0f && Mathf.Abs(center.x) <= half)
                    piece.Freeze(_run.frozenBrightness);
                else
                    piece.MarkFallen();
            }
            UpdateHeight();
        }

        public void ResetRun()
        {
            _heightTimer = 0f;
            _freezeTimer = 0f;
            Top = 0f;
            BestHeightCm = 0;
            SetHeight(0);
        }

        // Exposed for tests and the debug tower; the timers call it otherwise.
        public void UpdateHeight()
        {
            float top = 0f;
            IReadOnlyList<Piece> pieces = _pieces.Active;
            for (int i = 0; i < pieces.Count; i++)
            {
                Piece piece = pieces[i];
                if (piece.State == PieceState.Frozen)
                    top = Mathf.Max(top, piece.FrozenTop);
                else if (piece.HasSettled && piece.State != PieceState.Fallen)
                    top = Mathf.Max(top, piece.WorldBounds.max.y); // wobbling after a hit still counts
            }
            Top = top;
            SetHeight(Mathf.FloorToInt(top * 100f));
        }

        public void FreezeBelowChaosZone()
        {
            float floor = ChaosFloor;
            if (floor <= 0f)
                return;
            IReadOnlyList<Piece> pieces = _pieces.Active;
            for (int i = 0; i < pieces.Count; i++)
            {
                Piece piece = pieces[i];
                if (piece.State != PieceState.Settled)
                    continue;
                if (FreezeRule.ShouldFreeze(piece.State, piece.WorldBounds.max.y, piece.StillTime, floor, _run.freezeAfter))
                    piece.Freeze(_run.frozenBrightness);
            }
        }

        private void SetHeight(int centimeters)
        {
            if (centimeters > BestHeightCm)
                BestHeightCm = centimeters;
            if (centimeters == HeightCm)
                return;
            HeightCm = centimeters;
            HeightChanged?.Invoke(centimeters);
        }
    }
}
