using System;
using ChaosTower.Core.Interfaces;
using ChaosTower.Gameplay.Aim;
using ChaosTower.Gameplay.Cards;
using ChaosTower.Gameplay.Pieces;
using ChaosTower.Gameplay.Save;

namespace ChaosTower.Gameplay.Run
{
    // Four hints, each shown once, driven by what the player does (no walls of text):
    // «move» until the aim moved → «release» until the first drop → «safe or ×3?» on the first move with a risky card
    // until the drop → «rotate» two moves later until a rotation or the drop. Then tutorialDone is saved.
    // The steps survive a lost run within the session; a finished tutorial never shows again.
    public sealed class TutorialService : ITickable, IDisposable
    {
        private const float DragDistance = 0.6f;
        private const int MovesBeforeRotateHint = 2;

        private readonly GameProgress _progress;
        private readonly IAimInput _aim;
        private readonly CardDealer _dealer;
        private bool _dragDone;
        private bool _releaseDone;
        private bool _cardsDone;
        private int _cardsMove = -1;
        private float _startX;
        private AimController _aimController;
        private RunController _run;

        public TutorialService(GameProgress progress, IAimInput aim, CardDealer dealer)
        {
            _progress = progress;
            _aim = aim;
            _dealer = dealer;
        }

        public event Action<TutorialHint> HintChanged;
        public event Action Completed;

        public TutorialHint Hint { get; private set; }
        public bool IsDone => _progress.tutorialDone;

        public void Attach(AimController aimController, RunController run)
        {
            _aimController = aimController;
            _run = run;
            _aimController.MoveStarted += OnMoveStarted;
            _aimController.PieceDropped += OnPieceDropped;
            _run.StateChanged += OnRunStateChanged;
        }

        public void Dispose()
        {
            if (_aimController != null)
            {
                _aimController.MoveStarted -= OnMoveStarted;
                _aimController.PieceDropped -= OnPieceDropped;
            }
            if (_run != null)
                _run.StateChanged -= OnRunStateChanged;
        }

        public void Tick(float deltaTime)
        {
            if (Hint == TutorialHint.Drag && Math.Abs(_aim.AimX - _startX) >= DragDistance)
            {
                _dragDone = true;
                SetHint(TutorialHint.Release);
            }
            else if (Hint == TutorialHint.Rotate && _aim.RotateThisFrame != 0)
            {
                Finish();
            }
        }

        private void OnRunStateChanged(RunState state)
        {
            if (state != RunState.Playing)
                SetHint(TutorialHint.None);
        }

        // A new move was dealt (card switches do not count). Moves start only while playing; the aim may hear Playing
        // before this service does, so the run state is not checked here.
        private void OnMoveStarted(Hand hand)
        {
            if (IsDone || Hint != TutorialHint.None)
                return;
            if (!_dragDone)
            {
                _startX = _aim.AimX;
                SetHint(TutorialHint.Drag);
            }
            else if (!_releaseDone)
                SetHint(TutorialHint.Release);
            else if (!_cardsDone && hand.HasRisky)
                SetHint(TutorialHint.Cards);
            else if (_cardsDone && _dealer.MoveIndex - _cardsMove >= MovesBeforeRotateHint)
                SetHint(TutorialHint.Rotate);
        }

        private void OnPieceDropped(Piece piece)
        {
            switch (Hint)
            {
                case TutorialHint.Drag:
                case TutorialHint.Release:
                    _dragDone = true;
                    _releaseDone = true;
                    SetHint(TutorialHint.None);
                    break;
                case TutorialHint.Cards:
                    _cardsDone = true;
                    _cardsMove = _dealer.MoveIndex;
                    SetHint(TutorialHint.None);
                    break;
                case TutorialHint.Rotate:
                    Finish();
                    break;
            }
        }

        private void Finish()
        {
            _progress.tutorialDone = true;
            SetHint(TutorialHint.None);
            Completed?.Invoke();
        }

        private void SetHint(TutorialHint hint)
        {
            if (Hint == hint)
                return;
            Hint = hint;
            HintChanged?.Invoke(hint);
        }
    }
}
