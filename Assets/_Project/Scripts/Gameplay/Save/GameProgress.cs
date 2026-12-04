using System;
using System.Collections.Generic;

namespace ChaosTower.Gameplay.Save
{
    // Everything that is saved (Docs/ARCHITECTURE.md → «Сохранения»), version 1. Only owner services write it.
    // Lists instead of dictionaries: JsonUtility cannot serialize Dictionary. The current tower is never saved.
    [Serializable]
    public sealed class GameProgress
    {
        public const string StartSkin = "wood";
        public const int CurrentVersion = 1;

        public int version = CurrentVersion;
        public long saveCounter;
        public long savedAtUnixMs;
        public int bestHeightCm;
        public int bestHeightCmSubmitted;
        public int coins;
        public long totalCoinsEarned;
        public List<string> ownedSkins = new List<string> { StartSkin };
        public string selectedSkin = StartSkin;
        public List<SkinAdProgress> skinAdViews = new List<SkinAdProgress>();
        public bool tutorialDone;
        public ProgressStats stats = new ProgressStats();
        public SettingsData settings = new SettingsData();
    }

    [Serializable]
    public sealed class SkinAdProgress
    {
        public string skinId;
        public int views;
    }

    [Serializable]
    public sealed class ProgressStats
    {
        public int runs;
        public int piecesPlaced;
        public int riskyPlaced;
        public int rewardedWatched;
        public long playSeconds;
    }

    [Serializable]
    public sealed class SettingsData
    {
        public bool soundOn = true;
        public bool musicOn = true;
    }
}
