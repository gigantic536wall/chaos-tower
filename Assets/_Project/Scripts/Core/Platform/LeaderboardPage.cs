using System.Collections.Generic;

namespace ChaosTower.Core.Platform
{
    // One loaded leaderboard: the top and the player's neighbours in rank order (gaps allowed), the player's rank
    // (0 = not in the table). Loaded at most once per minute, so plain classes are fine.
    public sealed class LeaderboardPage
    {
        public readonly List<LeaderboardEntry> Entries = new List<LeaderboardEntry>();
        public int PlayerRank;
    }

    public sealed class LeaderboardEntry
    {
        public int Rank;
        public string Name;
        public int Score;
        public bool IsPlayer;
    }
}
