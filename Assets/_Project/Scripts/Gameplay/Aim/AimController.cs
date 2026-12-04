using System;
using ChaosTower.Core.Interfaces;
using ChaosTower.Core.Ticking;
using ChaosTower.Gameplay.Cameras;
using ChaosTower.Gameplay.Cards;
using ChaosTower.Gameplay.Data;
using ChaosTower.Gameplay.Pieces;
using ChaosTower.Gameplay.Run;
using ChaosTower.Gameplay.Wind;
using UnityEngine;

namespace ChaosTower.Gameplay.Aim
{
    // The move: deals two cards and rolls the wind, holds the selected card's piece dropHeight above the tower, follows
    // the aim X, rotates in 90° steps (animated), swaps the piece in place when the card changes, drops on request.
    // The next move starts nextPieceDelay after the first contact of the dropped piece, or nextPieceMaxWait after the drop.
    public sealed class AimController : MonoBehaviour, ITickable
    {
        [SerializeField] private AimGuideView guide;

        private IAimInput _aim;
        private PiecePool _pool;
        private PieceSystem _pieces;
        private RunConfig _run;
        private InputConfig _input;
        private CameraRig _camera;
        private RunController _runController;
        private CardDealer _dealer;
        private WindService _wind;

        private Piece _held;
        private Piece _dropped;
        private float _visualAngle;
        private float _sinceDrop;
        private float _sinceLanded;

        // The cards changed: a new move was dealt or the selection switched.
        public event Action<Hand> HandChanged;

        // A new move: cards dealt, wind rolled, piece in hand.
        public event Action<Hand> MoveStarted;

        public event Action<Piece> PieceDropped;

        public Piece Held => _held;
        public Hand Hand => _dealer.Hand;

        public void Init(GameContext context, CameraRig cameraRig)
        {
            _aim = context.AimInput;
            _pool = context.PiecePool;
            _pieces = context.Pieces;
            _run = context.Config.run;
            _input = context.Config.input;
            _dealer = context.Dealer;
            _wind = context.Wind;
            _camera = cameraRig;

            float limit = _run.platformWidth * 0.5f + _run.aimOverhang;
            _aim.SetLimits(-limit, limit);
            guide.Init(LayerMask.GetMask(ProjectLayers.Piece, ProjectLayers.Platform));

            _runController = context.Run;
            _runController.StateChanged += OnRunStateChanged;
            context.Ticks.Register(this, TickPhase.Logic);
        }

        // 0 = safe, 1 = risky; from the card buttons or the keyboard. Ignored without a piece in hand.
        public void SelectCard(int index)
        {
            if (_held == null || !_dealer.Select(index))
                return;
            Vector3 position = _held.transform.position;
            _pool.Release(_held);
            _held = _pool.Get(_dealer.Hand.SelectedPiece);
            _held.BeginAiming(position, _visualAngle);
            HandChanged?.Invoke(_dealer.Hand);
        }

        public void Tick(float deltaTime)
        {
            _camera.SetTowerTop(_pieces.HighestTop);
            if (_runController.State != RunState.Playing)
                return;
            if (_held != null)
                TickHeld(deltaTime);
            else
                TickWaiting(deltaTime);
        }

        private void OnDestroy()
        {
            if (_runController != null)
                _runController.StateChanged -= OnRunStateChanged;
        }

        // Pieces are dealt only while playing; leaving Playing returns the piece in hand to the pool.
        private void OnRunStateChanged(RunState state)
        {
            if (_held != null)
            {
                _pool.Release(_held);
                _held = null;
            }
            _dropped = null;
            guide.Hide();
            _aim.Enabled = state == RunState.Playing;
            if (state == RunState.Playing)
                StartMove();
        }

        private void TickHeld(float deltaTime)
        {
            if (_aim.CardRequested >= 0)
                SelectCard(_aim.CardRequested);

            int turns = _aim.QuarterTurns;
            float target = turns * 90f;
            float speed = 90f / Mathf.Max(0.01f, _input.rotateAnimSeconds);
            _visualAngle = Mathf.MoveTowardsAngle(_visualAngle, target, speed * deltaTime);

            float baseY = _pieces.HighestTop + _run.dropHeight;
            var position = new Vector2(_aim.AimX, baseY + _held.BottomOffset(turns));
            _held.SetPose(position, _visualAngle);

            Vector2 center = position + Piece.RotateQuarter(_held.LocalCenter, turns);
            guide.Show(center, _held.RotatedSize(turns));

            if (!_aim.DropRequested)
                return;
            _held.Drop(position, target);
            _held.SetCard(_dealer.Hand.IsRiskySelected ? PieceClass.Risky : PieceClass.Safe);
            _pieces.Add(_held);
            _wind.SetTarget(_held);
            _dropped = _held;
            PieceDropped?.Invoke(_held);
            _held = null;
            _sinceDrop = 0f;
            _sinceLanded = -1f;
            guide.Hide();
        }

        private void TickWaiting(float deltaTime)
        {
            _sinceDrop += deltaTime;
            bool landed = _dropped == null || _dropped.State != PieceState.Falling;
            if (landed)
                _sinceLanded = _sinceLanded < 0f ? 0f : _sinceLanded + deltaTime;

            if ((landed && _sinceLanded >= _run.nextPieceDelay) || _sinceDrop >= _run.nextPieceMaxWait)
                StartMove();
        }

        // Deal → wind → piece in hand: the order is fixed, so a seed replays the same moves.
        private void StartMove()
        {
            Hand hand = _dealer.Deal(_pieces.HighestTop, _runController.Random);
            _wind.Roll(hand.BandIndex, _runController.Random);
            _held = _pool.Get(hand.SelectedPiece);
            _dropped = null;
            _aim.SetAim(_aim.AimX, 0);
            _visualAngle = 0f;
            float baseY = _pieces.HighestTop + _run.dropHeight;
            _held.BeginAiming(new Vector2(_aim.AimX, baseY + _held.BottomOffset(0)), 0f);
            HandChanged?.Invoke(hand);
            MoveStarted?.Invoke(hand);
        }
    }
}
