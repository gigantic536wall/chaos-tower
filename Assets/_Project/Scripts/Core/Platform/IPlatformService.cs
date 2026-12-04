using System;

namespace ChaosTower.Core.Platform
{
    // The game's only door to the hosting platform (Architecture Contract 1). Yandex Games: YandexPlatformService
    // in Assembly-CSharp (D14); in the editor and without the adapter — EditorPlatformService (simulation).
    public interface IPlatformService
    {
        bool IsReady { get; }
        PlatformDevice Device { get; }
        string Language { get; } // "ru", "en", …
        bool IsAuthorized { get; }

        void Init(Action onReady);
        void NotifyGameReady(); // LoadingAPI.ready()
        void GameplayStart(); // GameplayAPI.start()
        void GameplayStop(); // GameplayAPI.stop()

        void ShowInterstitial(Action<bool> onClosed); // was shown
        void ShowRewarded(string rewardId, Action<RewardedResult> onDone);

        void LoadCloud(Action<string> onLoaded); // null = no data or an error
        void SaveCloud(string json, bool flush, Action<bool> onDone);

        // The platform's login dialog; success also raises AccountChanged.
        void RequestAuth(Action<bool> onDone);
        void SubmitScore(string leaderboard, int score);
        void GetLeaderboard(string leaderboard, int top, int around, Action<LeaderboardPage> onLoaded); // null = error

        // Server time when the platform provides it, device time otherwise.
        long GetServerTimeMs();

        event Action<bool> PlatformPauseChanged; // game_api_pause / resume
        event Action AccountChanged;
    }
}
