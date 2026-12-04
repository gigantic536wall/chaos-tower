using System.Collections;
using System.Collections.Generic;
using ChaosTower.Core;
using ChaosTower.Core.Logging;
using ChaosTower.Core.Physics;
using ChaosTower.Core.Platform;
using ChaosTower.Core.Ticking;
using ChaosTower.Gameplay;
using ChaosTower.Gameplay.Audio;
using ChaosTower.Gameplay.Aim;
using ChaosTower.Gameplay.Cameras;
using ChaosTower.Gameplay.Data;
using ChaosTower.Gameplay.Input;
using ChaosTower.Gameplay.Cards;
using ChaosTower.Gameplay.Economy;
using ChaosTower.Gameplay.Fx;
using ChaosTower.Gameplay.Monetization;
using ChaosTower.Gameplay.Pieces;
using ChaosTower.Gameplay.Quality;
using ChaosTower.Gameplay.Run;
using ChaosTower.Gameplay.Records;
using ChaosTower.Gameplay.Settings;
using ChaosTower.Gameplay.Skins;
using ChaosTower.Gameplay.Sky;
using ChaosTower.Gameplay.Save;
using ChaosTower.Gameplay.Wind;
using ChaosTower.Gameplay.Tower;
using ChaosTower.Platform.Simulation;
using ChaosTower.UI;
using ChaosTower.UI.Hud;
using ChaosTower.UI.Widgets;
#if DEBUG
using ChaosTower.Gameplay.DevTools;
using ChaosTower.UI.DevTools;
#endif
using UnityEngine;

namespace ChaosTower.App
{
    // Composition root in the order of Docs/ARCHITECTURE.md → «Порядок инициализации»: config → platform → save
    // (local copies, then the cloud for at most CloudWaitSeconds) → scene systems → UI → ready. Loading may finish
    // later than Awake (the cloud answers asynchronously); nothing ticks until then.
    // Does nothing after startup; scene objects are explicit references (no Find*).
    [DefaultExecutionOrder(-1000)]
    public sealed class GameBootstrap : MonoBehaviour
    {
        private const float CloudWaitSeconds = 5f;

        [SerializeField] private GameConfig config;
        [SerializeField] private TickRunner tickRunner;
        [SerializeField] private CameraRig cameraRig;
        [SerializeField] private AimController aimController;
        [Tooltip("Родитель пула фигур")]
        [SerializeField] private Transform piecesRoot;
        [SerializeField] private RotateButton rotateButton;
        [SerializeField] private UiPointerBlocker uiBlocker;
        [SerializeField] private UIRoot uiRoot;
        [SerializeField] private PlatformView platformView;
        [SerializeField] private SkyView skyView;
        [SerializeField] private AudioManager audioManager;
        [SerializeField] private FxDirector fxDirector;

        private IPlatformService _platform;
        private SaveService _save;
        private GameContext _context;
        private AutoSave _autoSave;
        private QualityService _quality;

        private void Awake()
        {
            // 1. Config.
            if (!HasAllReferences())
            {
                enabled = false;
                return;
            }
            // 2. Platform: the Yandex adapter registers itself (D14), otherwise the simulation.
            _platform = PlatformFactory.Create(() => new EditorPlatformService());
            _platform.Init(OnPlatformReady);
        }

        // 3. Save: main → backup → cloud, merged.
        private void OnPlatformReady()
        {
            _save = new SaveService(new PlayerPrefsSaveStorage(PlayerPrefsSaveStorage.MainKey),
                new PlayerPrefsSaveStorage(PlayerPrefsSaveStorage.BackupKey), new PlatformCloudStorage(_platform),
                new SaveMigrator(new List<ISaveMigration>()), new SaveSanitizer(SkinIds()),
                () => _platform.GetServerTimeMs());
            _save.Load(Compose);
            if (_save.IsWaitingForCloud)
                StartCoroutine(ExpireCloudWait());
        }

        private IEnumerator ExpireCloudWait()
        {
            yield return new WaitForSecondsRealtime(CloudWaitSeconds);
            _save.ExpireCloudWait();
        }

        private void Compose(GameProgress loaded)
        {
            GameProgress progress = loaded ?? new GameProgress();
            _save.Attach(progress);

            // 4. Scene systems: physics stepped only by PhysicsStepper (D2), input, prewarmed pools, camera, aim.
            config.physics.Apply();
            var pause = new PauseService();
            tickRunner.Init(pause);
            var physics = new PhysicsStepper(config.physics.StepSeconds, config.physics.maxStepsPerFrame,
                dt => Physics2D.Simulate(dt));
            var aimInput = new AimInputAggregator();
            aimInput.Add(new PointerAimSource(cameraRig.Camera, config.input.touchSensitivity, config.input.mouseIgnoreAfterTouch,
                uiBlocker.IsOverUi));
            aimInput.Add(rotateButton);
            aimInput.Add(new KeyboardAimSource(config.input.keyboardAimSpeed));
            var economy = new EconomyService(progress);
            var skins = new SkinService(config.skins, progress, economy);
            var piecePool = new PiecePool(config.pieceSet, piecesRoot);
            piecePool.UseSkins(skins); // before prewarm: instances are created in the selected skin
            piecePool.Prewarm(config.run.poolPrewarmPerPiece);
            var pieces = new PieceSystem(physics, piecePool, config.physics, config.run);
            var tower = new TowerService(pieces, config.run);
            var records = new RecordService(progress);
            var dealer = new CardDealer(config.difficulty, config.run);
            var wind = new WindService(physics, config.difficulty);
            var score = new RunScore(pieces, tower, economy, records, config.economy, progress);
            var run = new RunController(pieces, tower, physics, config.run, dealer, wind, score, progress.stats);
            var leaderboard = new LeaderboardService(_platform, records, run, progress, () => Time.realtimeSinceStartup);
            var context = _context = new GameContext
            {
                Config = config, Platform = _platform, Save = _save, Pause = pause, Ticks = tickRunner, Physics = physics,
                AimInput = aimInput, Progress = progress, Economy = economy, Records = records, Leaderboard = leaderboard,
                Skins = skins, PiecePool = piecePool,
                Pieces = pieces, Tower = tower, Dealer = dealer, Wind = wind, Score = score, Run = run,
                Settings = new SettingsService(progress), Tutorial = new TutorialService(progress, aimInput, dealer),
            };
            _autoSave = new AutoSave(_save, economy, records, leaderboard, skins, run, context.Settings, context.Tutorial,
                pause);
            leaderboard.TrySubmit(); // a record set as a guest goes out after login
            var policy = new InterstitialPolicy(config.ads, () => context.Tutorial.IsDone, () => run.SessionRuns);
            context.Ads = new AdService(_platform, pause, _save, policy, progress.stats, () => Time.realtimeSinceStartup);
            context.Revive = new ReviveOffer(context.Ads, run);
            context.DoubleCoins = new DoubleCoinsOffer(context.Ads, run, score, config.economy, config.ads);
            context.SkinAd = new SkinAdOffer(context.Ads, skins);

            cameraRig.Init(context);
            tickRunner.Register(aimInput, TickPhase.Input);
            tickRunner.Register(physics, TickPhase.Physics);
            tickRunner.Register(pieces, TickPhase.Logic); // before the aim: landings are known when it decides
            tickRunner.Register(tower, TickPhase.Logic);
            tickRunner.Register(run, TickPhase.Logic);
            tickRunner.Register(_save, TickPhase.Logic);
            _quality = new QualityService(config.quality, _platform.Device);
            tickRunner.Register(_quality, TickPhase.Logic);
            tickRunner.Register(cameraRig, TickPhase.Camera);
            tickRunner.Register(skyView, TickPhase.Camera); // after the rig: follows its zoom
            InitScene(context);

            // 5. Ready: LoadingAPI.ready, start ticking; the game opens in the menu.
            _platform.NotifyGameReady();
            tickRunner.StartTicking();
            run.GoToMenu();
            GameLog.Info($"Игра запущена. Фигур в пуле: {piecePool.CreatedCount}, сохранение: {(loaded != null ? "загружено" : "новое")}.");
        }

        private void OnDestroy()
        {
            if (_context == null)
                return;
            _autoSave.Dispose();
            _quality.Dispose();
            _context.Leaderboard.Dispose();
            _context.DoubleCoins.Dispose();
            _context.Tutorial.Dispose();
            _context.Run.Dispose();
            _context.Score.Dispose();
            _context.Wind.Dispose();
            _context.Pieces.Dispose();
            _context.PiecePool.Dispose();
        }

        // Scene objects: aim, tutorial, lifecycle, UI.
        private void InitScene(GameContext context)
        {
            aimController.Init(context, cameraRig);
            platformView.Init(context.Skins);
            skyView.Init(config.sky, context.Tower, context.Run);
            context.Sky = skyView;
            audioManager.Init(context);
            context.Audio = audioManager;
            fxDirector.Init(context, cameraRig);
            context.Ticks.Register(fxDirector, TickPhase.Logic);
            context.Tutorial.Attach(aimController, context.Run);
            context.Ticks.Register(context.Tutorial, TickPhase.Logic);
            gameObject.AddComponent<AppLifecycle>().Init(context.Pause, _platform, _save, context.Run);
            uiRoot.Init(context, aimController, _platform.Language);
#if DEBUG
            var hotkeys = gameObject.AddComponent<DevHotkeys>();
            hotkeys.Init(context);
            new GameObject("DevPanel").AddComponent<DevPanelView>().Build(uiRoot.transform, context, hotkeys.AddTower);
#endif
        }

        private string[] SkinIds()
        {
            var ids = new string[config.skins.Length];
            for (int i = 0; i < ids.Length; i++)
                ids[i] = config.skins[i].id;
            return ids;
        }

        private bool HasAllReferences()
        {
            string missing = config == null ? "config" : config.MissingReferences();
            if (tickRunner == null) missing += " tickRunner";
            if (cameraRig == null || cameraRig.Camera == null) missing += " cameraRig";
            if (aimController == null) missing += " aimController";
            if (piecesRoot == null) missing += " piecesRoot";
            if (rotateButton == null) missing += " rotateButton";
            if (uiBlocker == null) missing += " uiBlocker";
            if (uiRoot == null) missing += " uiRoot";
            if (platformView == null) missing += " platformView";
            if (skyView == null) missing += " skyView";
            if (audioManager == null) missing += " audioManager";
            if (fxDirector == null) missing += " fxDirector";
            if (missing.Length == 0)
                return true;
            GameLog.Error("GameBootstrap: не заданы ссылки: " + missing.Trim());
            return false;
        }
    }
}
