using ChaosTower.UI.Localization;
using ChaosTower.UI.Popups;
using ChaosTower.UI.Screens;
using ChaosTower.UI.Widgets;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static ChaosTower.EditorTools.Setup.UiFactory;

namespace ChaosTower.EditorTools.Setup
{
    // Full-screen panels of the canvas: a dimmed backdrop and a centred column. Static labels are LocalizedText (keys),
    // changing ones are filled by the screens.
    public static class ScreensBuilder
    {
        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
        private static readonly Color Green = new Color(0.3f, 0.75f, 0.4f, 1f);
        private static readonly Color Blue = new Color(0.3f, 0.55f, 0.9f, 1f);
        private static readonly Color Grey = new Color(0.45f, 0.5f, 0.6f, 1f);
        private static readonly Color Gold = new Color(0.95f, 0.65f, 0.15f, 1f);
        private static readonly Color Backdrop = new Color(0.05f, 0.07f, 0.12f, 0.6f);
        private static readonly Color Panel = new Color(0.1f, 0.12f, 0.2f, 1f); // opaque: the menu must not show through

        public static MenuScreen Menu(Transform canvas, UiIcons icons)
        {
            RectTransform panel = Screen("Menu", canvas, new Color(0.05f, 0.07f, 0.12f, 0.18f)); // the scenery shows through
            TextMeshProUGUI title = AddText(NewRect("Title", panel, Center, new Vector2(1000f, 170f), new Vector2(0f, 400f)), "", 130f);
            title.enableVertexGradient = true;
            title.colorGradient = new VertexGradient(new Color(1f, 0.97f, 0.7f), new Color(1f, 0.97f, 0.7f),
                new Color(1f, 0.62f, 0.2f), new Color(1f, 0.62f, 0.2f));
            Localized(title, UiKeys.Title);
            TextMeshProUGUI best = AddText(NewRect("Best", panel, Center, new Vector2(900f, 100f), new Vector2(0f, 260f)), "", 64f);
            Button play = Button(panel, icons, "Play", new Vector2(0f, 60f), new Vector2(600f, 190f), Green, UiKeys.Play, 88f);
            Button skins = Button(panel, icons, "Skins", new Vector2(0f, -150f), new Vector2(600f, 140f), Gold, UiKeys.Skins, 64f);
            Button records = Button(panel, icons, "Leaderboard", new Vector2(-255f, -330f), new Vector2(480f, 140f), Blue, UiKeys.Leaderboard, 60f);
            Button settings = Button(panel, icons, "Settings", new Vector2(255f, -330f), new Vector2(480f, 140f), Grey, UiKeys.Settings, 60f);
            var view = panel.gameObject.AddComponent<MenuScreen>();
            Set(view, "playButton", play);
            Set(view, "settingsButton", settings);
            Set(view, "leaderboardButton", records);
            Set(view, "skinsButton", skins);
            Set(view, "bestLabel", best);
            return view;
        }

        public static ResultsScreen Results(Transform canvas, UiIcons icons)
        {
            RectTransform panel = Screen("Results", canvas);
            TextMeshProUGUI height = AddText(NewRect("Height", panel, Center, new Vector2(900f, 170f), new Vector2(0f, 380f)), "", 140f);
            TextMeshProUGUI record = AddText(NewRect("Record", panel, Center, new Vector2(900f, 100f), new Vector2(0f, 250f)), "", 64f);
            TextMeshProUGUI coins = AddText(NewRect("RunCoins", panel, Center, new Vector2(900f, 100f), new Vector2(0f, 140f)), "", 64f);
            Button doubleCoins = Button(panel, icons, "DoubleCoins", new Vector2(0f, 10f), new Vector2(700f, 140f), Gold, null, 60f, out TextMeshProUGUI doubleLabel);
            Button again = Button(panel, icons, "Again", new Vector2(0f, -180f), new Vector2(600f, 180f), Green, UiKeys.Again, 84f);
            Button menu = Button(panel, icons, "Menu", new Vector2(0f, -390f), new Vector2(440f, 140f), Grey, UiKeys.Menu, 60f);
            var view = panel.gameObject.AddComponent<ResultsScreen>();
            Set(view, "heightLabel", height);
            Set(view, "recordLabel", record);
            Set(view, "coinsLabel", coins);
            Set(view, "doubleButton", doubleCoins);
            Set(view, "doubleLabel", doubleLabel);
            Set(view, "againButton", again);
            Set(view, "menuButton", menu);
            return view;
        }

        public static ReviveScreen Revive(Transform canvas, UiIcons icons)
        {
            RectTransform panel = Screen("Revive", canvas);
            RectTransform box = NewRect("Box", panel, Center, new Vector2(860f, 780f), Vector2.zero);
            AddImage(box, icons.RoundedRect, Panel, sliced: true);
            Localized(AddText(NewRect("Title", box, Center, new Vector2(800f, 120f), new Vector2(0f, 290f)), "", 90f), UiKeys.ReviveOffer);
            RectTransform timer = NewRect("Timer", box, Center, new Vector2(190f, 190f), new Vector2(0f, 110f));
            AddImage(timer, icons.Circle, new Color(1f, 1f, 1f, 0.15f));
            Image fill = AddImage(NewStretch("Fill", timer), icons.Circle, Gold);
            fill.type = UnityEngine.UI.Image.Type.Filled;
            fill.fillMethod = UnityEngine.UI.Image.FillMethod.Radial360;
            fill.fillOrigin = (int)UnityEngine.UI.Image.Origin360.Top;
            fill.fillClockwise = false;
            fill.raycastTarget = false;
            TextMeshProUGUI seconds = AddText(timer, "5", 96f);
            Button revive = Button(box, icons, "ReviveButton", new Vector2(0f, -110f), new Vector2(720f, 170f), Green, UiKeys.ReviveButton, 64f);
            Button noThanks = Button(box, icons, "NoThanks", new Vector2(0f, -295f), new Vector2(440f, 110f), Grey, UiKeys.NoThanks, 52f);
            var view = panel.gameObject.AddComponent<ReviveScreen>();
            Set(view, "reviveButton", revive);
            Set(view, "noThanksButton", noThanks);
            Set(view, "timerLabel", seconds);
            Set(view, "timerFill", fill);
            return view;
        }

        public static PauseScreen Pause(Transform canvas, UiIcons icons)
        {
            RectTransform panel = Screen("Pause", canvas);
            TextMeshProUGUI title = AddText(NewRect("Title", panel, Center, new Vector2(900f, 140f), new Vector2(0f, 330f)), "", 100f);
            Button resume = Button(panel, icons, "Resume", new Vector2(0f, 110f), new Vector2(600f, 180f), Green, null, 72f, out TextMeshProUGUI resumeLabel);
            Button settings = Button(panel, icons, "Settings", new Vector2(0f, -110f), new Vector2(520f, 150f), Blue, null, 60f, out TextMeshProUGUI settingsLabel);
            Button menu = Button(panel, icons, "Menu", new Vector2(0f, -300f), new Vector2(440f, 140f), Grey, null, 60f, out TextMeshProUGUI menuLabel);
            var view = panel.gameObject.AddComponent<PauseScreen>();
            Set(view, "title", title);
            Set(view, "resumeButton", resume);
            Set(view, "resumeLabel", resumeLabel);
            Set(view, "settingsButton", settings);
            Set(view, "settingsLabel", settingsLabel);
            Set(view, "menuButton", menu);
            Set(view, "menuLabel", menuLabel);
            return view;
        }

        public static SettingsScreen Settings(Transform canvas, UiIcons icons)
        {
            RectTransform panel = Screen("Settings", canvas);
            RectTransform box = NewRect("Box", panel, Center, new Vector2(860f, 1000f), Vector2.zero);
            AddImage(box, icons.RoundedRect, Panel, sliced: true);
            TextMeshProUGUI title = AddText(NewRect("Title", box, Center, new Vector2(800f, 120f), new Vector2(0f, 380f)), "", 84f);
            Button sound = Button(box, icons, "Sound", new Vector2(0f, 170f), new Vector2(700f, 150f), Blue, null, 60f, out TextMeshProUGUI soundLabel);
            Button music = Button(box, icons, "Music", new Vector2(0f, -10f), new Vector2(700f, 150f), Blue, null, 60f, out TextMeshProUGUI musicLabel);
            Button language = Button(box, icons, "Language", new Vector2(0f, -190f), new Vector2(700f, 150f), Blue, null, 60f, out TextMeshProUGUI languageLabel);
            Button close = Button(box, icons, "Close", new Vector2(0f, -380f), new Vector2(440f, 130f), Grey, null, 56f, out TextMeshProUGUI closeLabel);
            var view = panel.gameObject.AddComponent<SettingsScreen>();
            Set(view, "title", title);
            Set(view, "soundButton", sound);
            Set(view, "soundLabel", soundLabel);
            Set(view, "musicButton", music);
            Set(view, "musicLabel", musicLabel);
            Set(view, "languageButton", language);
            Set(view, "languageLabel", languageLabel);
            Set(view, "closeButton", close);
            Set(view, "closeLabel", closeLabel);
            return view;
        }

        // Fits the landscape canvas (1080 units high): 13 rows = top 10, a gap and the player with a neighbour.
        public static LeaderboardScreen Leaderboard(Transform canvas, UiIcons icons)
        {
            const int rowCount = 13;
            const float rowHeight = 50f;
            RectTransform panel = Screen("Leaderboard", canvas);
            RectTransform box = NewRect("Box", panel, Center, new Vector2(900f, 1000f), Vector2.zero);
            AddImage(box, icons.RoundedRect, Panel, sliced: true);
            Localized(AddText(NewRect("Title", box, Center, new Vector2(820f, 110f), new Vector2(0f, 420f)), "", 80f), UiKeys.Leaderboard);
            var rows = new Object[rowCount];
            for (int i = 0; i < rowCount; i++)
            {
                RectTransform row = NewRect("Row" + i, box, Center, new Vector2(800f, rowHeight), new Vector2(0f, 330f - i * rowHeight));
                rows[i] = AddText(row, "", 42f, TextAlignmentOptions.Left);
            }
            TextMeshProUGUI status = AddText(NewRect("Status", box, Center, new Vector2(820f, 60f), new Vector2(0f, -340f)), "", 44f);
            Button login = Button(box, icons, "LogIn", new Vector2(-200f, -430f), new Vector2(360f, 110f), Green, UiKeys.LogIn, 56f);
            Button close = Button(box, icons, "Close", new Vector2(200f, -430f), new Vector2(360f, 110f), Grey, UiKeys.Close, 56f);
            var view = panel.gameObject.AddComponent<LeaderboardScreen>();
            SetArray(view, "rows", rows);
            Set(view, "status", status);
            Set(view, "loginButton", login);
            Set(view, "closeButton", close);
            return view;
        }

        // 3 × 2 cards; fits the landscape canvas (1080 units high).
        public static SkinsScreen Skins(Transform canvas, UiIcons icons, int count)
        {
            RectTransform panel = Screen("Skins", canvas);
            RectTransform box = NewRect("Box", panel, Center, new Vector2(1040f, 1020f), Vector2.zero);
            AddImage(box, icons.RoundedRect, Panel, sliced: true);
            Localized(AddText(NewRect("Title", box, Center, new Vector2(600f, 100f), new Vector2(-180f, 430f)), "", 76f), UiKeys.Skins);
            TextMeshProUGUI coins = AddText(NewRect("Coins", box, Center, new Vector2(420f, 100f), new Vector2(280f, 430f)), "", 52f,
                TextAlignmentOptions.Right);
            coins.color = new Color(1f, 0.85f, 0.35f, 1f);
            var cards = new Object[count];
            for (int i = 0; i < count; i++)
            {
                var position = new Vector2(-330f + (i % 3) * 330f, 190f - (i / 3) * 375f);
                cards[i] = SkinCard(box, icons, "Card" + i, position);
            }
            Button close = Button(box, icons, "Close", new Vector2(0f, -440f), new Vector2(440f, 110f), Grey, UiKeys.Close, 56f);
            var view = panel.gameObject.AddComponent<SkinsScreen>();
            SetArray(view, "cards", cards);
            Set(view, "coinsLabel", coins);
            Set(view, "closeButton", close);
            return view;
        }

        private static SkinCardView SkinCard(RectTransform parent, UiIcons icons, string name, Vector2 position)
        {
            RectTransform rect = NewRect(name, parent, Center, new Vector2(310f, 360f), position);
            Image frame = AddImage(rect, icons.RoundedRect, new Color(1f, 0.85f, 0.35f, 1f), sliced: true);
            RectTransform inner = NewRect("Inner", rect, Center, new Vector2(294f, 344f), Vector2.zero);
            AddImage(inner, icons.RoundedRect, new Color(0.16f, 0.19f, 0.3f, 1f), sliced: true);
            RectTransform previewRect = NewRect("Preview", inner, Center, new Vector2(160f, 160f), new Vector2(0f, 68f));
            Image preview = AddImage(previewRect, null, Color.white);
            preview.raycastTarget = false;
            TextMeshProUGUI skinName = AddText(NewRect("Name", inner, Center, new Vector2(280f, 56f), new Vector2(0f, -45f)), "", 42f);
            Button action = Button(inner, icons, "Action", new Vector2(0f, -122f), new Vector2(270f, 78f), Blue, null, 34f,
                out TextMeshProUGUI actionLabel);
            var view = rect.gameObject.AddComponent<SkinCardView>();
            Set(view, "preview", preview);
            Set(view, "nameLabel", skinName);
            Set(view, "button", action);
            Set(view, "buttonImage", action.targetGraphic);
            Set(view, "buttonLabel", actionLabel);
            Set(view, "frame", frame);
            return view;
        }

        public static FlashView Flash(Transform canvas)
        {
            RectTransform rect = NewStretch("Flash", canvas);
            AddImage(rect, null, new Color(1f, 1f, 1f, 0f)).raycastTarget = false;
            var view = rect.gameObject.AddComponent<FlashView>();
            Set(view, "image", rect.GetComponent<Image>());
            return view;
        }

        public static ToastView Toast(Transform canvas, UiIcons icons)
        {
            RectTransform rect = NewRect("Toast", canvas, new Vector2(0.5f, 0.62f), new Vector2(760f, 150f), Vector2.zero);
            AddImage(rect, icons.RoundedRect, Panel, sliced: true).raycastTarget = false;
            var group = rect.gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts = false;
            TextMeshProUGUI label = AddText(rect, "", 72f);
            label.color = new Color(1f, 0.79f, 0.24f, 1f);
            var view = rect.gameObject.AddComponent<ToastView>();
            Set(view, "label", label);
            Set(view, "group", group);
            return view;
        }

        private static RectTransform Screen(string name, Transform canvas) => Screen(name, canvas, Backdrop);

        private static RectTransform Screen(string name, Transform canvas, Color backdrop)
        {
            RectTransform panel = NewStretch(name, canvas);
            AddImage(panel, null, backdrop);
            return panel;
        }

        private static Button Button(RectTransform parent, UiIcons icons, string name, Vector2 position, Vector2 size, Color color,
            string key, float textSize) => Button(parent, icons, name, position, size, color, key, textSize, out _);

        private static Button Button(RectTransform parent, UiIcons icons, string name, Vector2 position, Vector2 size, Color color,
            string key, float textSize, out TextMeshProUGUI label)
        {
            RectTransform rect = NewRect(name, parent, Center, size, position);
            Button button = AddButton(rect, icons.RoundedRect, color, "", textSize, out label, out _);
            if (key != null)
                Localized(label, key);
            return button;
        }

        private static void Localized(TextMeshProUGUI label, string key)
        {
            var localized = label.gameObject.AddComponent<LocalizedText>();
            var so = new UnityEditor.SerializedObject(localized);
            so.FindProperty("key").stringValue = key;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
