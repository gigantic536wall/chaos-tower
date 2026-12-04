namespace ChaosTower.UI.Localization
{
    // Keys used by UI code. All is checked by the data validator against the table (both languages).
    public static class UiKeys
    {
        public const string Title = "ui.title";
        public const string Play = "ui.play";
        public const string Record = "ui.record";             // "Рекорд" / "Best" (+ height)
        public const string NewRecord = "ui.record.new";
        public const string Again = "ui.again";
        public const string Menu = "ui.menu";
        public const string CoinsEarned = "ui.coins.earned";  // "+{0} монет" / "+{0} coins"
        public const string Calm = "ui.wind.calm";
        public const string Wind = "ui.wind";
        public const string Meter = "ui.unit.meter";          // "м" / "m"
        public const string DecimalSeparator = "ui.decimal";  // "," / "."
        public const string RiskyMark = "ui.card.risky";       // "×3"
        public const string Settings = "ui.settings";
        public const string Sound = "ui.settings.sound";
        public const string Music = "ui.settings.music";
        public const string Language = "ui.settings.language";
        public const string On = "ui.on";
        public const string Off = "ui.off";
        public const string Close = "ui.close";
        public const string Pause = "ui.pause";
        public const string Resume = "ui.resume";
        public const string TutorialDrag = "tutorial.drag";
        public const string TutorialRelease = "tutorial.release";
        public const string TutorialCards = "tutorial.cards";
        public const string TutorialRotate = "tutorial.rotate";
        public const string ReviveOffer = "ui.revive.offer";
        public const string ReviveButton = "ui.revive.button";
        public const string NoThanks = "ui.no.thanks";
        public const string Leaderboard = "ui.leaderboard";
        public const string LeaderboardLoading = "ui.leaderboard.loading";
        public const string LeaderboardError = "ui.leaderboard.error";
        public const string LeaderboardLoginHint = "ui.leaderboard.login.hint";
        public const string LogIn = "ui.login";
        public const string AnonymousPlayer = "ui.player.anonymous";
        public const string DoubleCoins = "ui.ad.double";        // "Реклама: забрать {0}"
        public const string AdUnavailable = "ui.ad.unavailable";
        public const string Skins = "ui.skins";
        public const string SkinSelected = "ui.skin.selected";
        public const string SkinSelect = "ui.skin.select";
        public const string SkinPrice = "ui.skin.price";        // "{0} монет"
        public const string SkinAds = "ui.skin.ads";            // "Реклама: {0} / {1}"
        public const string Coins = "ui.coins";                 // "Монеты: {0}"

        public static readonly string[] All =
        {
            Title, Play, Record, NewRecord, Again, Menu, CoinsEarned, Calm, Wind, Meter, DecimalSeparator, RiskyMark,
            Settings, Sound, Music, Language, On, Off, Close, Pause, Resume,
            TutorialDrag, TutorialRelease, TutorialCards, TutorialRotate, ReviveOffer, ReviveButton, NoThanks,
            Leaderboard, LeaderboardLoading, LeaderboardError, LeaderboardLoginHint, LogIn, AnonymousPlayer, DoubleCoins,
            AdUnavailable, Skins, SkinSelected, SkinSelect, SkinPrice, SkinAds, Coins,
        };
    }
}
