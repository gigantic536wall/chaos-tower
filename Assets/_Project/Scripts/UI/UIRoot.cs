using ChaosTower.Gameplay;
using ChaosTower.Gameplay.Aim;
using ChaosTower.Gameplay.Monetization;
using ChaosTower.Gameplay.Records;
using ChaosTower.Gameplay.Run;
using ChaosTower.Gameplay.Sky;
using ChaosTower.UI.Hud;
using ChaosTower.UI.Localization;
using ChaosTower.UI.Popups;
using ChaosTower.UI.Screens;
using ChaosTower.UI.Widgets;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace ChaosTower.UI
{
    // Root of the UI: creates the localization, initialises the HUD, screens and popups, keeps the overlay screen stack
    // (pause → settings; Esc closes the top one) and re-lays the UI out whenever the screen changes: canvas scale by
    // the short side (1080 units), safe area, portrait / landscape placements. Rotating mid-run rebuilds nothing.
    public sealed class UIRoot : MonoBehaviour
    {
        private const float ShortSide = 1080f;
        private const float LongSide = 1920f;

        [SerializeField] private LocalizationTable localizationTable;
        [SerializeField] private CanvasScaler scaler;
        [SerializeField] private SafeAreaFitter safeArea;
        [SerializeField] private HudView hud;
        [SerializeField] private MenuScreen menu;
        [SerializeField] private ResultsScreen results;
        [SerializeField] private ReviveScreen revive;
        [SerializeField] private PauseScreen pause;
        [SerializeField] private SettingsScreen settings;
        [SerializeField] private LeaderboardScreen leaderboard;
        [SerializeField] private SkinsScreen skins;
        [SerializeField] private ToastView toast;
        [SerializeField] private FlashView flash;
        [Tooltip("Линия рекорда в мире (не на канвасе)")]
        [SerializeField] private RecordLineView recordLine;

        private readonly ScreenStack _overlays = new ScreenStack();
        private OrientationLayout[] _layouts;
        private RunController _run;
        private RecordService _records;
        private AdService _ads;
        private SkyView _sky;
        private Button[] _buttons;
        private UnityEngine.Events.UnityAction _click;
        private int _width;
        private int _height;

        public LocalizationService Localization { get; private set; }

        public void Init(GameContext context, AimController aim, string language)
        {
            Localization = new LocalizationService(localizationTable, language);
            _run = context.Run;
            _records = context.Records;
            _ads = context.Ads;
            _sky = context.Sky;
            _layouts = GetComponentsInChildren<OrientationLayout>(true);
            foreach (LocalizedText text in GetComponentsInChildren<LocalizedText>(true))
                text.Init(Localization);

            hud.Init(context, aim, Localization, this);
            menu.Init(context, Localization, this);
            results.Init(context, Localization);
            revive.Init(context);
            pause.Init(context, Localization, this);
            settings.Init(context, Localization, this);
            leaderboard.Init(context, Localization, this);
            skins.Init(context, Localization, this);
            toast.Init();
            flash.Init(context);
            recordLine.Init(context, Localization);
            pause.Hide();
            settings.Hide();
            leaderboard.Hide();
            skins.Hide();

            _run.StateChanged += OnRunStateChanged;
            _records.NewRecord += OnNewRecord;
            _ads.Unavailable += OnAdUnavailable;
            _sky.ZoneEntered += OnZoneEntered;
            _click = context.Audio.PlayButton;
            _buttons = GetComponentsInChildren<Button>(true);
            foreach (Button button in _buttons)
                button.onClick.AddListener(_click);
            ApplyLayout();
        }

        public void OpenPause()
        {
            if (_run.State == RunState.Playing)
                _overlays.Open(pause);
        }

        public void OpenSettings() => _overlays.Open(settings);

        public void OpenLeaderboard() => _overlays.Open(leaderboard);

        public void OpenSkins() => _overlays.Open(skins);

        public void CloseScreen(UiScreen screen) => _overlays.Close(screen);

        public void CloseAllScreens() => _overlays.CloseAll();

        private void Update()
        {
            if (_run == null)
                return; // the save is still loading (Init comes later)
            if (Screen.width != _width || Screen.height != _height)
                ApplyLayout();
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame && !_overlays.Back())
                OpenPause();
        }

        private void OnDestroy()
        {
            if (_run == null)
                return;
            _run.StateChanged -= OnRunStateChanged;
            _records.NewRecord -= OnNewRecord;
            _ads.Unavailable -= OnAdUnavailable;
            _sky.ZoneEntered -= OnZoneEntered;
            foreach (Button button in _buttons)
                if (button != null)
                    button.onClick.RemoveListener(_click);
        }

        private void OnRunStateChanged(RunState state)
        {
            if (state != RunState.Playing)
                _overlays.CloseAll();
        }

        private void OnNewRecord(int heightCm) => toast.Show(Localization.Get(UiKeys.NewRecord));

        private void OnAdUnavailable() => toast.Show(Localization.Get(UiKeys.AdUnavailable));

        private void OnZoneEntered(int zone) => toast.Show(Localization.Get(_sky.Config.zones[zone].nameKey));

        private void ApplyLayout()
        {
            _width = Screen.width;
            _height = Screen.height;
            bool portrait = _height >= _width;
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = portrait ? new Vector2(ShortSide, LongSide) : new Vector2(LongSide, ShortSide);
            scaler.matchWidthOrHeight = portrait ? 0f : 1f; // match the short side
            safeArea.Apply();
            for (int i = 0; i < _layouts.Length; i++)
                _layouts[i].Apply(portrait);
        }
    }
}
