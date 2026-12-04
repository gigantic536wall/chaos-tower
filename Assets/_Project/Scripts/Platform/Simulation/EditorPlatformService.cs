using System;
using ChaosTower.Core.Logging;
using ChaosTower.Core.Platform;
using UnityEngine;

namespace ChaosTower.Platform.Simulation
{
    // Platform simulation for the editor and for builds without the Yandex adapter: ready at once, the cloud is a
    // separate PlayerPrefs key, time is the device clock, an ad "plays" for AdSeconds of real time and ends with
    // RewardedOutcome (rewarded / closed early / failed). Login is a PlayerPrefs flag (it survives the scene reload
    // that AccountChanged causes); the leaderboard is a fixed list of bots plus the player's submitted best.
    // The whole game, ads, login and save merges included, runs without Yandex.
    public sealed class EditorPlatformService : IPlatformService
    {
        public const string CloudKey = "ct_cloud";
        public const string AuthKey = "ct_sim_auth";
        public const string ScoreKey = "ct_sim_score";
        public const float AdSeconds = 1.5f;

        private static readonly string[] BotNames =
        {
            "Архитектор", "Kirpich", "Башенник", "Stacker", "Мастер Тетриса", "Wobbly", "Прораб", "Gravity",
            "Небоскрёб", "Tilt", "Монтажник", "Balance", "Кран", "Leaning", "Каменщик", "Jenga",
        };

        private readonly string _language;
        private AdSimulationRunner _runner;

        public EditorPlatformService(string language = "ru")
        {
            _language = language;
        }

        public event Action<bool> PlatformPauseChanged
        {
            add { }
            remove { }
        }

        public event Action AccountChanged;

        public bool IsReady { get; private set; }
        public PlatformDevice Device => Application.isMobilePlatform ? PlatformDevice.Mobile : PlatformDevice.Desktop;
        public string Language => _language;
        public bool IsAuthorized => PlayerPrefs.GetInt(AuthKey, 0) == 1;
        public RewardedResult RewardedOutcome { get; set; } = RewardedResult.Rewarded;

        public void Init(Action onReady)
        {
            IsReady = true;
            if (_runner == null)
                _runner = AdSimulationRunner.Create();
            onReady?.Invoke();
        }

        public void NotifyGameReady() => GameLog.Info("[Platform] LoadingAPI.ready (симуляция).");

        public void GameplayStart() => GameLog.Info("[Platform] GameplayAPI.start (симуляция).");

        public void GameplayStop() => GameLog.Info("[Platform] GameplayAPI.stop (симуляция).");

        public void ShowInterstitial(Action<bool> onClosed)
        {
            GameLog.Info("[Platform] Interstitial (симуляция).");
            _runner.After(AdSeconds, () => onClosed?.Invoke(true));
        }

        public void ShowRewarded(string rewardId, Action<RewardedResult> onDone)
        {
            RewardedResult outcome = RewardedOutcome;
            GameLog.Info($"[Platform] Rewarded «{rewardId}» (симуляция) → {outcome}.");
            _runner.After(AdSeconds, () => onDone?.Invoke(outcome));
        }

        public void LoadCloud(Action<string> onLoaded) =>
            onLoaded?.Invoke(PlayerPrefs.HasKey(CloudKey) ? PlayerPrefs.GetString(CloudKey) : null);

        public void SaveCloud(string json, bool flush, Action<bool> onDone)
        {
            PlayerPrefs.SetString(CloudKey, json);
            PlayerPrefs.Save();
            onDone?.Invoke(true);
        }

        public void RequestAuth(Action<bool> onDone)
        {
            GameLog.Info("[Platform] Авторизация (симуляция).");
            _runner.After(AdSeconds, () =>
            {
                bool changed = !IsAuthorized;
                PlayerPrefs.SetInt(AuthKey, 1);
                PlayerPrefs.Save();
                onDone?.Invoke(true);
                if (changed)
                    AccountChanged?.Invoke();
            });
        }

        public void SubmitScore(string leaderboard, int score)
        {
            if (!IsAuthorized || score <= PlayerPrefs.GetInt(ScoreKey, 0))
                return;
            PlayerPrefs.SetInt(ScoreKey, score);
            PlayerPrefs.Save();
            GameLog.Info($"[Platform] Лидерборд «{leaderboard}»: {score} (симуляция).");
        }

        // Bots score 6000, 5650, … 750 cm; the player is placed by the submitted score. Top + neighbours ± around.
        public void GetLeaderboard(string leaderboard, int top, int around, Action<LeaderboardPage> onLoaded)
        {
            int playerScore = IsAuthorized ? PlayerPrefs.GetInt(ScoreKey, 0) : 0;
            int total = BotNames.Length + (playerScore > 0 ? 1 : 0);
            int playerRank = 0;
            var page = new LeaderboardPage();
            for (int rank = 1, bot = 0; rank <= total; rank++)
            {
                int botScore = bot < BotNames.Length ? 6000 - bot * 350 : 0;
                bool isPlayer = playerRank == 0 && playerScore > 0 && playerScore >= botScore;
                if (isPlayer)
                    playerRank = rank;
                page.Entries.Add(new LeaderboardEntry
                {
                    Rank = rank,
                    Name = isPlayer ? "Вы (симуляция)" : BotNames[bot],
                    Score = isPlayer ? playerScore : botScore,
                    IsPlayer = isPlayer,
                });
                if (!isPlayer)
                    bot++;
            }
            page.PlayerRank = playerRank;
            page.Entries.RemoveAll(e => e.Rank > top && (playerRank == 0 || Math.Abs(e.Rank - playerRank) > around));
            _runner.After(0.3f, () => onLoaded?.Invoke(page));
        }

        public long GetServerTimeMs() => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
    }
}
