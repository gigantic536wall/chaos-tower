using System;
using System.Collections.Generic;
using ChaosTower.Core;
using ChaosTower.Core.Platform;
using ChaosTower.Gameplay.Data;
using ChaosTower.Gameplay.Monetization;
using ChaosTower.Gameplay.Save;
using NUnit.Framework;
using UnityEngine;

namespace ChaosTower.Tests.EditMode
{
    // Ф7.1–7.2: one ad at a time, save + pause around it, the reward exactly once after the close; interstitial rules.
    public sealed class AdServiceTests
    {
        private AdsPlatform _platform;
        private PauseService _pause;
        private MemoryStorage _cloud;
        private ProgressStats _stats;
        private AdsConfig _config;
        private AdService _ads;
        private float _now;
        private bool _tutorialDone;
        private int _sessionRuns;

        [SetUp]
        public void SetUp()
        {
            _platform = new AdsPlatform();
            _pause = new PauseService();
            _cloud = new MemoryStorage();
            var save = new SaveService(new MemoryStorage(), new MemoryStorage(), _cloud,
                new SaveMigrator(new List<ISaveMigration>()), new SaveSanitizer(), () => 0L);
            var progress = new GameProgress();
            save.Attach(progress);
            _stats = progress.stats;
            _config = ScriptableObject.CreateInstance<AdsConfig>();
            _tutorialDone = true;
            _sessionRuns = 2;
            _now = 1000f;
            var policy = new InterstitialPolicy(_config, () => _tutorialDone, () => _sessionRuns);
            _ads = new AdService(_platform, _pause, save, policy, _stats, () => _now);
        }

        [TearDown]
        public void TearDown() => UnityEngine.Object.DestroyImmediate(_config);

        [Test]
        public void Rewarded_PausesFlushes_GrantsOnceAfterClose()
        {
            var offer = new Offer();

            Assert.That(_ads.ShowRewarded(offer), Is.True);
            Assert.That(_pause.Reasons & PauseReason.Ad, Is.EqualTo(PauseReason.Ad));
            Assert.That(_cloud.Writes, Is.EqualTo(1), "Сохранение перед рекламой");
            Assert.That(_cloud.LastFlush, Is.True);
            Assert.That(_ads.ShowRewarded(new Offer()), Is.False, "Второй запрос, пока идёт первый");
            Assert.That(offer.Granted, Is.EqualTo(0), "Награда только после закрытия");

            _platform.AnswerRewarded(RewardedResult.Rewarded);
            _platform.AnswerRewarded(RewardedResult.Rewarded); // a duplicate answer

            Assert.That(offer.Granted, Is.EqualTo(1));
            Assert.That(offer.Failed, Is.EqualTo(0));
            Assert.That(_pause.IsPaused, Is.False);
            Assert.That(_stats.rewardedWatched, Is.EqualTo(1));
            Assert.That(_ads.IsBusy, Is.False);
        }

        [Test]
        public void ClosedEarly_FailsWithoutToast_ErrorRaisesUnavailable()
        {
            int unavailable = 0;
            _ads.Unavailable += () => unavailable++;
            var closed = new Offer();
            _ads.ShowRewarded(closed);
            _platform.AnswerRewarded(RewardedResult.Closed);
            var failed = new Offer();
            _ads.ShowRewarded(failed);
            _platform.AnswerRewarded(RewardedResult.Failed);

            Assert.That(closed.Granted + failed.Granted, Is.EqualTo(0));
            Assert.That(closed.Failed, Is.EqualTo(1));
            Assert.That(failed.Failed, Is.EqualTo(1));
            Assert.That(unavailable, Is.EqualTo(1), "Тост только когда реклама не показалась");
            Assert.That(_pause.IsPaused, Is.False);
        }

        [Test]
        public void Interstitial_ShowsThenRunsTheNextStep()
        {
            int next = 0;
            _ads.ShowInterstitialThen(() => next++);

            Assert.That(_platform.Interstitials, Is.EqualTo(1));
            Assert.That(_pause.IsPaused, Is.True);
            Assert.That(next, Is.EqualTo(0), "Следующий шаг — после закрытия");
            _platform.AnswerInterstitial(true);
            Assert.That(next, Is.EqualTo(1));
            Assert.That(_pause.IsPaused, Is.False);

            _now += _config.interstitialInterval - 1f;
            _ads.ShowInterstitialThen(() => next++);
            Assert.That(_platform.Interstitials, Is.EqualTo(1), "Не чаще interstitialInterval");
            Assert.That(next, Is.EqualTo(2), "Без рекламы шаг выполняется сразу");

            _now += 2f;
            _ads.ShowInterstitialThen(() => next++);
            Assert.That(_platform.Interstitials, Is.EqualTo(2));
        }

        [Test]
        public void Interstitial_RespectsFirstRunTutorialAndRewarded()
        {
            int next = 0;
            _sessionRuns = 1;
            _ads.ShowInterstitialThen(() => next++);
            Assert.That(_platform.Interstitials, Is.EqualTo(0), "Не после первого забега сессии");

            _sessionRuns = 2;
            _tutorialDone = false;
            _ads.ShowInterstitialThen(() => next++);
            Assert.That(_platform.Interstitials, Is.EqualTo(0), "Не до конца туториала");

            _tutorialDone = true;
            _ads.ShowRewarded(new Offer());
            _platform.AnswerRewarded(RewardedResult.Rewarded);
            _now += _config.interstitialAfterRewarded - 1f;
            _ads.ShowInterstitialThen(() => next++);
            Assert.That(_platform.Interstitials, Is.EqualTo(0), "Не сразу после rewarded");

            _now += 2f;
            _ads.ShowInterstitialThen(() => next++);
            Assert.That(_platform.Interstitials, Is.EqualTo(1));
            Assert.That(next, Is.EqualTo(3));
        }

        [Test]
        public void InterstitialNotShown_DoesNotStartTheInterval()
        {
            _ads.ShowInterstitialThen(null);
            _platform.AnswerInterstitial(false);
            _ads.ShowInterstitialThen(null);
            Assert.That(_platform.Interstitials, Is.EqualTo(2));
        }

        private sealed class Offer : IRewardedOffer
        {
            public int Granted;
            public int Failed;

            public string Id => "test";
            public void Grant() => Granted++;
            public void Fail() => Failed++;
        }

        private sealed class AdsPlatform : IPlatformService
        {
            private Action<RewardedResult> _rewarded;
            private Action<bool> _interstitial;

            public int Interstitials;

            public event Action<bool> PlatformPauseChanged { add { } remove { } }
            public event Action AccountChanged { add { } remove { } }

            public bool IsReady => true;
            public PlatformDevice Device => PlatformDevice.Desktop;
            public string Language => "ru";
            public bool IsAuthorized => false;

            public void AnswerRewarded(RewardedResult result) => _rewarded?.Invoke(result);
            public void AnswerInterstitial(bool shown) => _interstitial?.Invoke(shown);

            public void Init(Action onReady) => onReady?.Invoke();
            public void NotifyGameReady() { }
            public void GameplayStart() { }
            public void GameplayStop() { }

            public void ShowInterstitial(Action<bool> onClosed)
            {
                Interstitials++;
                _interstitial = onClosed;
            }

            public void ShowRewarded(string rewardId, Action<RewardedResult> onDone) => _rewarded = onDone;
            public void LoadCloud(Action<string> onLoaded) => onLoaded?.Invoke(null);
            public void SaveCloud(string json, bool flush, Action<bool> onDone) => onDone?.Invoke(true);
            public void RequestAuth(Action<bool> onDone) => onDone?.Invoke(false);
            public void SubmitScore(string leaderboard, int score) { }
            public void GetLeaderboard(string leaderboard, int top, int around, Action<LeaderboardPage> onLoaded) => onLoaded?.Invoke(null);
            public long GetServerTimeMs() => 0L;
        }
    }
}
