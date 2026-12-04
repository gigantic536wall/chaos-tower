using System.Collections.Generic;
using ChaosTower.Core.Interfaces;
using ChaosTower.Gameplay.Cameras;
using ChaosTower.Gameplay.Data;
using ChaosTower.Gameplay.Pieces;
using ChaosTower.Gameplay.Run;
using UnityEngine;

namespace ChaosTower.Gameplay.Fx
{
    // Game feel from the owners' events: a puff of dust under a landing piece (more for harder hits, one particle
    // system, Emit — nothing is instantiated), camera shake on hard landings, falls and the collapse, and a pulsing red
    // tint on pieces that settled once and now rotate again — the tower is about to lose them. Ticked in Logic.
    public sealed class FxDirector : MonoBehaviour, ITickable
    {
        [SerializeField] private ParticleSystem dust;

        private FxConfig _config;
        private PieceSystem _pieces;
        private RunController _run;
        private CameraRig _camera;
        private float _time;

        public void Init(GameContext context, CameraRig cameraRig)
        {
            _config = context.Config.fx;
            _pieces = context.Pieces;
            _run = context.Run;
            _camera = cameraRig;
            _pieces.PieceLanded += OnLanded;
            _pieces.PieceFallen += OnFallen;
            _run.StateChanged += OnStateChanged;
        }

        private void OnDestroy()
        {
            if (_pieces == null)
                return;
            _pieces.PieceLanded -= OnLanded;
            _pieces.PieceFallen -= OnFallen;
            _run.StateChanged -= OnStateChanged;
        }

        public void Tick(float deltaTime)
        {
            _time += deltaTime;
            float pulse = 0.5f + 0.5f * Mathf.Sin(_time * _config.wobblePulse * 2f * Mathf.PI);
            Color tint = Color.Lerp(Color.white, _config.wobbleColor, pulse);
            IReadOnlyList<Piece> active = _pieces.Active;
            for (int i = 0; i < active.Count; i++)
            {
                Piece piece = active[i];
                bool wobbling = piece.HasSettled && piece.State == PieceState.Landed
                                && Mathf.Abs(piece.Body.angularVelocity) > _config.wobbleAngularSpeed;
                if (wobbling)
                    piece.SetTint(tint);
                else
                    piece.ClearTint();
            }
        }

        private void OnLanded(Piece piece)
        {
            float speed = piece.FirstImpactSpeed;
            if (speed >= _config.shakeImpactSpeed && _run.State == RunState.Playing)
                _camera.Shake(_config.shakeImpact);
            if (speed < _config.dustMinSpeed)
                return;
            float k = Mathf.InverseLerp(_config.dustMinSpeed, _config.dustFullSpeed, speed);
            Bounds bounds = piece.WorldBounds;
            var emit = new ParticleSystem.EmitParams
            {
                position = new Vector3(bounds.center.x, bounds.min.y, 0f),
                applyShapeToPosition = true,
            };
            dust.Emit(emit, Mathf.Max(2, Mathf.RoundToInt(_config.dustMaxParticles * k)));
        }

        private void OnFallen(Piece piece)
        {
            if (_run.State == RunState.Playing)
                _camera.Shake(_config.shakeFall);
        }

        private void OnStateChanged(RunState state)
        {
            if (state == RunState.Collapse)
                _camera.Shake(_config.shakeCollapse);
        }
    }
}
