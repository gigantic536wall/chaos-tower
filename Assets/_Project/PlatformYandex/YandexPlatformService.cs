using System;
using ChaosTower.Core.Logging;
using ChaosTower.Core.Platform;
using YG;

namespace ChaosTower.PlatformYandex
{
    // IPlatformService over PluginYG2 (v2.0092): the only place with `using YG` (Architecture Contract 1, D14).
    // Names checked against the plugin sources: YG2.isSDKEnabled / onGetSDKData, GameReadyAPI, GameplayStart /
    // GameplayStop, InterstitialAdvShow + onCloseInterAdvWasShow / onErrorInterAdv, RewardedAdvShow(id, reward) +
    // onCloseRewardedAdv / onErrorRewardedAdv, saves + SaveProgress (cloud), ServerTime, envir, lang, onPauseGame,
    // player.auth + OpenAuthDialog. The leaderboard waits for the plugin's Leaderboard module (D23): until then a
    // score is not sent and the table does not load (the screen shows its error state).
    public sealed class YandexPlatformService : IPlatformService
    {
        private Action _onReady;
        private Action<bool> _onInterstitialClosed;
        private Action<RewardedResult> _onRewarded;
        private bool _rewardGranted;
        private bool _dataReceived;
        private bool _subscribed;

        public event Action<bool> PlatformPauseChanged;
        public event Action AccountChanged;

        public bool IsReady => YG2.isSDKEnabled;

        public PlatformDevice Device =>
            YG2.envir.isMobile ? PlatformDevice.Mobile
            : YG2.envir.isTablet ? PlatformDevice.Tablet
            : YG2.envir.isTV ? PlatformDevice.TV
            : PlatformDevice.Desktop;

        public string Language => YG2.lang;

        public bool IsAuthorized => YG2.player.auth;

        // One instance lives for the whole session (YandexPlatformRegistration): after a scene restart Init is
        // called again and answers at once.
        public void Init(Action onReady)
        {
            if (_dataReceived)
            {
                onReady?.Invoke();
                return;
            }
            _onReady = onReady;
            if (!_subscribed)
            {
                _subscribed = true;
                YG2.onGetSDKData += OnSdkData;
                YG2.onPauseGame += OnPauseGame;
            }
            if (YG2.isSDKEnabled)
                OnSdkData();
        }

        public void NotifyGameReady() => YG2.GameReadyAPI();

        public void GameplayStart() => YG2.GameplayStart();

        public void GameplayStop() => YG2.GameplayStop();

        public void ShowInterstitial(Action<bool> onClosed)
        {
            _onInterstitialClosed = onClosed;
            YG2.onCloseInterAdvWasShow += OnInterstitialClosed;
            YG2.onErrorInterAdv += OnInterstitialError;
            YG2.InterstitialAdvShow();
        }

        public void ShowRewarded(string rewardId, Action<RewardedResult> onDone)
        {
            _onRewarded = onDone;
            _rewardGranted = false;
            YG2.onCloseRewardedAdv += OnRewardedClosed;
            YG2.onErrorRewardedAdv += OnRewardedError;
            YG2.RewardedAdvShow(rewardId, OnRewardGranted);
        }

        // The plugin loads player data before onGetSDKData; null = no save yet.
        public void LoadCloud(Action<string> onLoaded)
        {
            string data = YG2.saves.chaosTowerSave;
            onLoaded?.Invoke(string.IsNullOrEmpty(data) ? null : data);
        }

        // The plugin decides how often it reaches the server; our SaveService already throttles to 1 per 15 s.
        public void SaveCloud(string json, bool flush, Action<bool> onDone)
        {
            YG2.saves.chaosTowerSave = json;
            YG2.SaveProgress();
            onDone?.Invoke(true);
        }

        // The dialog's success reloads the player data, which arrives as AccountChanged (OnSdkData); onDone only
        // reports that the dialog was opened.
        public void RequestAuth(Action<bool> onDone)
        {
            if (IsAuthorized)
            {
                onDone?.Invoke(true);
                return;
            }
            YG2.OpenAuthDialog();
            onDone?.Invoke(false);
        }

        public void SubmitScore(string leaderboard, int score) =>
            GameLog.Info($"[Platform] Лидерборд «{leaderboard}»: {score} — модуль Leaderboard не установлен.");

        public void GetLeaderboard(string leaderboard, int top, int around, Action<LeaderboardPage> onLoaded) =>
            onLoaded?.Invoke(null);

        public long GetServerTimeMs() => YG2.ServerTime();

        // First call: the SDK is ready. Later calls: the data was reloaded (the player logged in) — the game
        // restarts on the new account's progress.
        private void OnSdkData()
        {
            if (_dataReceived)
            {
                AccountChanged?.Invoke();
                return;
            }
            _dataReceived = true;
            Action onReady = _onReady;
            _onReady = null;
            onReady?.Invoke();
        }

        private void OnPauseGame(bool paused) => PlatformPauseChanged?.Invoke(paused);

        private void OnInterstitialClosed(bool wasShown) => FinishInterstitial(wasShown);

        private void OnInterstitialError() => FinishInterstitial(false);

        private void FinishInterstitial(bool wasShown)
        {
            YG2.onCloseInterAdvWasShow -= OnInterstitialClosed;
            YG2.onErrorInterAdv -= OnInterstitialError;
            Action<bool> callback = _onInterstitialClosed;
            _onInterstitialClosed = null;
            callback?.Invoke(wasShown);
        }

        private void OnRewardGranted() => _rewardGranted = true;

        private void OnRewardedClosed() => FinishRewarded(_rewardGranted ? RewardedResult.Rewarded : RewardedResult.Closed);

        private void OnRewardedError() => FinishRewarded(RewardedResult.Failed);

        private void FinishRewarded(RewardedResult result)
        {
            YG2.onCloseRewardedAdv -= OnRewardedClosed;
            YG2.onErrorRewardedAdv -= OnRewardedError;
            Action<RewardedResult> callback = _onRewarded;
            _onRewarded = null;
            callback?.Invoke(result);
        }
    }
}
