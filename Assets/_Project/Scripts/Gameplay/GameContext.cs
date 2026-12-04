using ChaosTower.Core;
using ChaosTower.Core.Interfaces;
using ChaosTower.Core.Physics;
using ChaosTower.Core.Platform;
using ChaosTower.Core.Ticking;
using ChaosTower.Gameplay.Audio;
using ChaosTower.Gameplay.Cards;
using ChaosTower.Gameplay.Data;
using ChaosTower.Gameplay.Economy;
using ChaosTower.Gameplay.Monetization;
using ChaosTower.Gameplay.Pieces;
using ChaosTower.Gameplay.Records;
using ChaosTower.Gameplay.Run;
using ChaosTower.Gameplay.Save;
using ChaosTower.Gameplay.Settings;
using ChaosTower.Gameplay.Skins;
using ChaosTower.Gameplay.Sky;
using ChaosTower.Gameplay.Tower;
using ChaosTower.Gameplay.Wind;

namespace ChaosTower.Gameplay
{
    // Services created by GameBootstrap, handed to scene objects in Init(context). No logic.
    public sealed class GameContext
    {
        public GameConfig Config { get; set; }
        public IPlatformService Platform { get; set; }
        public SaveService Save { get; set; }
        public PauseService Pause { get; set; }
        public TickRunner Ticks { get; set; }
        public PhysicsStepper Physics { get; set; }
        public IAimInput AimInput { get; set; }
        public GameProgress Progress { get; set; }
        public EconomyService Economy { get; set; }
        public RecordService Records { get; set; }
        public LeaderboardService Leaderboard { get; set; }
        public PiecePool PiecePool { get; set; }
        public PieceSystem Pieces { get; set; }
        public TowerService Tower { get; set; }
        public CardDealer Dealer { get; set; }
        public WindService Wind { get; set; }
        public RunScore Score { get; set; }
        public RunController Run { get; set; }
        public SettingsService Settings { get; set; }
        public TutorialService Tutorial { get; set; }
        public AdService Ads { get; set; }
        public ReviveOffer Revive { get; set; }
        public DoubleCoinsOffer DoubleCoins { get; set; }
        public SkinService Skins { get; set; }
        public SkinAdOffer SkinAd { get; set; }
        public SkyView Sky { get; set; }
        public AudioManager Audio { get; set; }
    }
}
