using System;
using System.Collections.Generic;
using ChaosTower.Core.Platform;
using ChaosTower.Gameplay.Cards;
using ChaosTower.Gameplay.Economy;
using ChaosTower.Gameplay.Records;
using ChaosTower.Gameplay.Run;
using ChaosTower.Gameplay.Save;
using ChaosTower.Gameplay.Tower;
using ChaosTower.Gameplay.Wind;
using NUnit.Framework;

namespace ChaosTower.Tests.PlayMode
{
    // Ф6.5: the record goes to the table at a run end only for a logged-in player, a guest's record waits for the
    // login, the table is cached for a minute.
    public sealed class LeaderboardServiceTests
    {
        private GameHarness _game;
        private FakePlatform _platform;
        private GameProgress _progress;
        private RecordService _records;
        private TowerService _tower;
        private WindService _wind;
        private RunScore _score;
        private RunController _run;
        private LeaderboardService _leaderboard;
        private float _now;

        [SetUp]
        public void SetUp()
        {
            _game = new GameHarness();
            _platform = new FakePlatform();
            _progress = new GameProgress();
            _records = new RecordService(_progress);
            _tower = new TowerService(_game.Pieces, _game.Config.run);
            _wind = new WindService(_game.Physics, _game.Config.difficulty);
            _score = new RunScore(_game.Pieces, _tower, new EconomyService(_progress), _records, _game.Config.economy, _progress);
            _run = new RunController(_game.Pieces, _tower, _game.Physics, _game.Config.run,
                new CardDealer(_game.Config.difficulty, _game.Config.run), _wind, _score, _progress.stats);
            _leaderboard = new LeaderboardService(_platform, _records, _run, _progress, () => _now);
            _game.OnFrame += _tower.Tick;
            _game.OnFrame += _run.Tick;
        }

        [TearDown]
        public void TearDown()
        {
            _leaderboard.Dispose();
            _run.Dispose();
            _score.Dispose();
            _wind.Dispose();
            _game.Dispose();
        }

        [Test]
        public void RunEnd_SubmitsANewRecordOnlyWhenLoggedIn()
        {
            int submitted = 0;
            _leaderboard.Submitted += () => submitted++;

            _platform.Authorized = false;
            PlayRunWithRecord(1500);
            Assert.That(_platform.Scores, Is.Empty, "Гость ничего не отправляет");
            Assert.That(_progress.bestHeightCmSubmitted, Is.EqualTo(0));

            _platform.Authorized = true;
            _leaderboard.TrySubmit(); // the start after login
            Assert.That(_platform.Scores, Is.EqualTo(new[] { 1500 }));
            Assert.That(_progress.bestHeightCmSubmitted, Is.EqualTo(1500));

            PlayRunWithRecord(1500);
            Assert.That(_platform.Scores.Count, Is.EqualTo(1), "Тот же рекорд повторно не отправляется");

            PlayRunWithRecord(2100);
            Assert.That(_platform.Scores, Is.EqualTo(new[] { 1500, 2100 }));
            Assert.That(submitted, Is.EqualTo(2));
        }

        [Test]
        public void Table_IsCachedForAMinuteAndDroppedBySubmit()
        {
            LeaderboardPage page = null;
            _leaderboard.Load(p => page = p);
            Assert.That(page, Is.Not.Null);
            _leaderboard.Load(p => page = p);
            Assert.That(_platform.Loads, Is.EqualTo(1), "Повтор в течение минуты — из кэша");

            _now = LeaderboardService.CacheSeconds + 1f;
            _leaderboard.Load(p => page = p);
            Assert.That(_platform.Loads, Is.EqualTo(2));

            _platform.Authorized = true;
            _records.Submit(900);
            _leaderboard.TrySubmit();
            _leaderboard.Load(p => page = p);
            Assert.That(_platform.Loads, Is.EqualTo(3), "После отправки рекорда кэш сброшен");
        }

        [Test]
        public void FailedLoad_IsNotCached()
        {
            _platform.FailLoads = true;
            LeaderboardPage page = new LeaderboardPage();
            _leaderboard.Load(p => page = p);
            Assert.That(page, Is.Null);

            _platform.FailLoads = false;
            _leaderboard.Load(p => page = p);
            Assert.That(page, Is.Not.Null);
            Assert.That(_platform.Loads, Is.EqualTo(2));
        }

        // A run whose height reached heightCm (the record is reported as the tower would), then lost.
        private void PlayRunWithRecord(int heightCm)
        {
            _run.StartRun(7);
            _records.Submit(heightCm);
            for (int i = 0; i < _game.Config.run.hearts; i++)
            {
                _game.Drop("cube", _game.Config.run.platformWidth, 3f);
                _game.Run(1.5f);
            }
            _game.Run(_game.Config.run.collapseSeconds + 0.1f);
            _run.DeclineRevive();
            Assert.That(_run.State, Is.EqualTo(RunState.Results));
        }

        private sealed class FakePlatform : IPlatformService
        {
            public readonly List<int> Scores = new List<int>();
            public bool Authorized;
            public bool FailLoads;
            public int Loads;

            public event Action<bool> PlatformPauseChanged { add { } remove { } }
            public event Action AccountChanged { add { } remove { } }

            public bool IsReady => true;
            public PlatformDevice Device => PlatformDevice.Desktop;
            public string Language => "ru";
            public bool IsAuthorized => Authorized;

            public void Init(Action onReady) => onReady?.Invoke();
            public void NotifyGameReady() { }
            public void GameplayStart() { }
            public void GameplayStop() { }
            public void ShowInterstitial(Action<bool> onClosed) => onClosed?.Invoke(false);
            public void ShowRewarded(string rewardId, Action<RewardedResult> onDone) => onDone?.Invoke(RewardedResult.Failed);
            public void LoadCloud(Action<string> onLoaded) => onLoaded?.Invoke(null);
            public void SaveCloud(string json, bool flush, Action<bool> onDone) => onDone?.Invoke(true);
            public void RequestAuth(Action<bool> onDone) => onDone?.Invoke(Authorized);
            public void SubmitScore(string leaderboard, int score) => Scores.Add(score);
            public long GetServerTimeMs() => 0L;

            public void GetLeaderboard(string leaderboard, int top, int around, Action<LeaderboardPage> onLoaded)
            {
                Loads++;
                onLoaded?.Invoke(FailLoads ? null : new LeaderboardPage());
            }
        }
    }
}
