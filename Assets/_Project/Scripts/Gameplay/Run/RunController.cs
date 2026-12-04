using System;
using ChaosTower.Core.Interfaces;
using ChaosTower.Core.Logging;
using ChaosTower.Core.Physics;
using ChaosTower.Core.Random;
using ChaosTower.Gameplay.Cards;
using ChaosTower.Gameplay.Data;
using ChaosTower.Gameplay.Economy;
using ChaosTower.Gameplay.Pieces;
using ChaosTower.Gameplay.Save;
using ChaosTower.Gameplay.Tower;
using ChaosTower.Gameplay.Wind;

namespace ChaosTower.Gameplay.Run
{
    // One run (Docs/GAME_DESIGN.md → «Забег»): Menu → Playing → Collapse → ReviveOffer (once per run) → Results. Owns the run seed
    // and its SeededRandom (D6), the hearts, a short physics slow-down after every fallen piece and the slow-motion
    // collapse. The aim, camera and HUD react to StateChanged / HeartsChanged. Slow motion is PhysicsStepper.TimeScale.
    public sealed class RunController : ITickable, IDisposable
    {
        private readonly PieceSystem _pieces;
        private readonly TowerService _tower;
        private readonly PhysicsStepper _physics;
        private readonly RunConfig _run;
        private readonly CardDealer _dealer;
        private readonly WindService _wind;
        private readonly RunScore _score;
        private readonly ProgressStats _stats;
        private float _slowMoLeft;
        private float _collapseTime;
        private bool _reviveUsed;
        private bool _offerHeld;

        public RunController(PieceSystem pieces, TowerService tower, PhysicsStepper physics, RunConfig run,
            CardDealer dealer, WindService wind, RunScore score, ProgressStats stats)
        {
            _pieces = pieces;
            _tower = tower;
            _physics = physics;
            _run = run;
            _dealer = dealer;
            _wind = wind;
            _score = score;
            _stats = stats;
            _pieces.PieceFallen += OnPieceFallen;
        }

        public event Action<RunState> StateChanged;
        public event Action<int> HeartsChanged;

        public RunState State { get; private set; } = RunState.Menu;
        public int Hearts { get; private set; }
        public int MaxHearts => _run.hearts;
        public ulong Seed { get; private set; }

        // Runs started in this session (the interstitial is not shown after the first one).
        public int SessionRuns { get; private set; }

        // Seconds left to accept the revive; stands still while the ad for it runs.
        public float ReviveTimeLeft { get; private set; }

        // Randomness of the current run: cards and wind (D6).
        public SeededRandom Random { get; private set; } = new SeededRandom(0);

        public void GoToMenu()
        {
            ClearTable();
            SetState(RunState.Menu);
        }

        public void StartRun() => StartRun((ulong)DateTime.UtcNow.Ticks);

        // A fixed seed replays the same cards and wind (bug reports, the v1.1 daily challenge).
        public void StartRun(ulong seed)
        {
            ClearTable();
            Seed = seed;
            Random = new SeededRandom(seed);
            GameLog.Info("Забег, seed " + seed);
            _dealer.StartRun();
            _score.StartRun();
            _stats.runs++;
            SessionRuns++;
            _reviveUsed = false;
            SetHearts(_run.hearts);
            SetState(RunState.Playing);
        }

        // Real (unscaled) frame time: slow motion must end on time however slow the physics runs.
        public void Tick(float deltaTime)
        {
            if (State == RunState.Playing && _slowMoLeft > 0f)
            {
                _slowMoLeft -= deltaTime;
                if (_slowMoLeft <= 0f)
                    _physics.TimeScale = 1f;
            }
            else if (State == RunState.Collapse)
            {
                _collapseTime += deltaTime;
                if (_collapseTime >= _run.collapseSeconds)
                {
                    _physics.TimeScale = 1f;
                    if (_reviveUsed)
                    {
                        SetState(RunState.Results);
                        return;
                    }
                    ReviveTimeLeft = _run.reviveOfferSeconds;
                    _offerHeld = false;
                    SetState(RunState.ReviveOffer);
                }
            }
            else if (State == RunState.ReviveOffer && !_offerHeld)
            {
                ReviveTimeLeft -= deltaTime;
                if (ReviveTimeLeft <= 0f)
                    DeclineRevive();
            }
        }

        // The player asked for the revive ad: the offer waits for its answer instead of timing out.
        public void HoldReviveOffer()
        {
            if (State == RunState.ReviveOffer)
                _offerHeld = true;
        }

        // The ad was watched: what stands on the platform freezes, +reviveHearts, the run goes on (once per run).
        public void Revive()
        {
            if (State != RunState.ReviveOffer)
                return;
            _reviveUsed = true;
            _tower.FreezeForRevive();
            _physics.TimeScale = 1f;
            _slowMoLeft = 0f;
            _score.ResumeRun();
            SetHearts(_run.reviveHearts);
            SetState(RunState.Playing);
        }

        // «Нет, спасибо», the timer or a failed ad.
        public void DeclineRevive()
        {
            if (State != RunState.ReviveOffer)
                return;
            _reviveUsed = true;
            SetState(RunState.Results);
        }

        public void Dispose() => _pieces.PieceFallen -= OnPieceFallen;

        private void OnPieceFallen(Piece piece)
        {
            if (State != RunState.Playing)
                return;
            SetHearts(Hearts - 1);
            if (Hearts > 0)
            {
                _slowMoLeft = _run.fallSlowMo;
                _physics.TimeScale = _run.fallSlowMoScale;
                return;
            }
            _collapseTime = 0f;
            _physics.TimeScale = _run.collapseSlowMoScale;
            _score.StopRun();
            _wind.Calm();
            SetState(RunState.Collapse);
        }

        private void ClearTable()
        {
            _score.StopRun();
            _pieces.ReleaseAll();
            _tower.ResetRun();
            _wind.Calm();
            _physics.TimeScale = 1f;
            _physics.ResetAccumulator();
            _slowMoLeft = 0f;
        }

        private void SetHearts(int hearts)
        {
            Hearts = hearts < 0 ? 0 : hearts;
            HeartsChanged?.Invoke(Hearts);
        }

        private void SetState(RunState state)
        {
            State = state;
            StateChanged?.Invoke(state);
        }
    }
}
