using ChaosTower.UI;
using ChaosTower.UI.Hud;
using ChaosTower.UI.Localization;
using ChaosTower.UI.Popups;
using ChaosTower.UI.Screens;
using ChaosTower.UI.Widgets;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using static ChaosTower.EditorTools.Setup.UiFactory;

namespace ChaosTower.EditorTools.Setup
{
    // UI part of Tools → Setup → Rebuild Scene: event system and the canvas with UIRoot. Canvas units: the short side
    // is 1080 (UIRoot switches the scaler on rotation). Inside the safe area: stats (height, hearts, coins) and move
    // controls (wind, cards, rotate, pause, tutorial hint); full-screen: menu, results, pause, settings, toast.
    public static class HudBuilder
    {
        private const float Margin = 40f;
        private const float HeartSize = 96f;
        private const float HeartGap = 16f;
        private static readonly Vector2 CardSize = new Vector2(360f, 210f);
        private static readonly Color DarkButton = new Color(0.1f, 0.12f, 0.2f, 0.55f);
        private static readonly Color Green = new Color(0.3f, 0.75f, 0.4f, 1f);
        private static readonly Color Grey = new Color(0.45f, 0.5f, 0.6f, 1f);
        private static readonly Color Backdrop = new Color(0.05f, 0.07f, 0.12f, 0.6f);
        private static readonly Color Bubble = new Color(0.08f, 0.1f, 0.16f, 0.85f);
        private static readonly Color Coin = new Color(1f, 0.79f, 0.24f, 1f);

        public static UiPointerBlocker Build(LocalizationTable table, out RotateButton rotateButton, out UIRoot uiRoot)
        {
            var eventSystemGo = new GameObject("EventSystem");
            var eventSystem = eventSystemGo.AddComponent<EventSystem>();
            eventSystemGo.AddComponent<InputSystemUIInputModule>().AssignDefaultActions();

            var ui = new GameObject("UI");
            var canvasGo = new GameObject("Canvas_Hud", typeof(RectTransform));
            canvasGo.transform.SetParent(ui.transform, false);
            canvasGo.AddComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            canvasGo.AddComponent<GraphicRaycaster>();
            Transform canvas = canvasGo.transform;
            UiIcons icons = UiIcons.Ensure();

            RectTransform safe = NewStretch("SafeArea", canvas);
            SafeAreaFitter safeArea = safe.gameObject.AddComponent<SafeAreaFitter>();
            RectTransform stats = NewStretch("Stats", safe);
            HeightView height = BuildHeight(stats);
            HeartsView hearts = BuildHearts(stats, icons);
            CoinsView coins = BuildCoins(stats, icons);

            RectTransform move = NewStretch("Move", safe);
            WindView wind = BuildWind(move);
            CardsView cards = BuildCards(move, icons);
            rotateButton = BuildRotate(move, icons);
            Button pause = BuildPauseButton(move, icons);
            TutorialHintView hint = BuildHint(move, icons);

            var hud = safe.gameObject.AddComponent<HudView>();
            Set(hud, "height", height);
            Set(hud, "hearts", hearts);
            Set(hud, "coins", coins);
            Set(hud, "wind", wind);
            Set(hud, "cards", cards);
            Set(hud, "tutorialHint", hint);
            Set(hud, "pauseButton", pause);
            Set(hud, "statsGroup", stats.gameObject);
            Set(hud, "moveGroup", move.gameObject);

            uiRoot = canvasGo.AddComponent<UIRoot>();
            Set(uiRoot, "localizationTable", table);
            Set(uiRoot, "scaler", scaler);
            Set(uiRoot, "safeArea", safeArea);
            Set(uiRoot, "hud", hud);
            Set(uiRoot, "menu", ScreensBuilder.Menu(canvas, icons));
            Set(uiRoot, "results", ScreensBuilder.Results(canvas, icons));
            Set(uiRoot, "revive", ScreensBuilder.Revive(canvas, icons));
            Set(uiRoot, "pause", ScreensBuilder.Pause(canvas, icons));
            Set(uiRoot, "settings", ScreensBuilder.Settings(canvas, icons));
            Set(uiRoot, "leaderboard", ScreensBuilder.Leaderboard(canvas, icons));
            Set(uiRoot, "skins", ScreensBuilder.Skins(canvas, icons, 6));
            Set(uiRoot, "flash", ScreensBuilder.Flash(canvas));
            Set(uiRoot, "toast", ScreensBuilder.Toast(canvas, icons));

            var blocker = canvasGo.AddComponent<UiPointerBlocker>();
            Set(blocker, "eventSystem", eventSystem);
            return blocker;
        }

        private static HeightView BuildHeight(Transform parent)
        {
            RectTransform rect = NewRect("Height", parent, new Vector2(0.5f, 1f), new Vector2(600f, 140f), new Vector2(0f, -Margin));
            var view = rect.gameObject.AddComponent<HeightView>();
            Set(view, "label", AddText(rect, "0,0 м", 96f));
            return view;
        }

        private static HeartsView BuildHearts(Transform parent, UiIcons icons)
        {
            RectTransform rect = NewRect("Hearts", parent, new Vector2(0f, 1f), new Vector2(3f * HeartSize + 2f * HeartGap, HeartSize),
                new Vector2(Margin, -Margin));
            var images = new Object[3];
            for (int i = 0; i < images.Length; i++)
            {
                RectTransform heart = NewRect("Heart" + (i + 1), rect, new Vector2(0f, 0.5f), new Vector2(HeartSize, HeartSize),
                    new Vector2(i * (HeartSize + HeartGap), 0f));
                Image image = AddImage(heart, icons.Heart, Color.white);
                image.raycastTarget = false;
                images[i] = image;
            }
            var view = rect.gameObject.AddComponent<HeartsView>();
            SetArray(view, "hearts", images);
            return view;
        }

        private static CoinsView BuildCoins(Transform parent, UiIcons icons)
        {
            RectTransform rect = NewRect("Coins", parent, new Vector2(0f, 1f), new Vector2(360f, 80f),
                new Vector2(Margin, -Margin - HeartSize - 24f));
            RectTransform icon = NewRect("Icon", rect, new Vector2(0f, 0.5f), new Vector2(64f, 64f), Vector2.zero);
            AddImage(icon, icons.Circle, Coin).raycastTarget = false;
            RectTransform textRect = NewRect("Text", rect, new Vector2(0f, 0.5f), new Vector2(280f, 80f), new Vector2(84f, 0f));
            var view = rect.gameObject.AddComponent<CoinsView>();
            Set(view, "label", AddText(textRect, "0", 60f, TextAlignmentOptions.Left));
            return view;
        }

        private static WindView BuildWind(Transform parent)
        {
            RectTransform rect = NewRect("Wind", parent, new Vector2(0.5f, 1f), new Vector2(600f, 80f), new Vector2(0f, -Margin - 140f));
            var view = rect.gameObject.AddComponent<WindView>();
            Set(view, "label", AddText(rect, "", 52f));
            return view;
        }

        // Portrait: side by side at the bottom left. Landscape: one above the other on the left of the play column.
        private static CardsView BuildCards(Transform parent, UiIcons icons)
        {
            RectTransform safe = NewRect("SafeCard", parent, Vector2.zero, CardSize, new Vector2(Margin, Margin));
            RectTransform risky = NewRect("RiskyCard", parent, Vector2.zero, CardSize, new Vector2(Margin + CardSize.x + 20f, Margin));
            Layout(safe, new Vector2(Margin, Margin), new Vector2(Margin, Margin + CardSize.y + 24f));
            Layout(risky, new Vector2(Margin + CardSize.x + 20f, Margin), new Vector2(Margin, Margin));
            Button safeButton = Card(safe, icons, out TextMeshProUGUI safeLabel, out Image safeImage, out Image safeIcon, out Image safeFrame);
            Button riskyButton = Card(risky, icons, out TextMeshProUGUI riskyLabel, out Image riskyImage, out Image riskyIcon, out Image riskyFrame);

            var view = parent.gameObject.AddComponent<CardsView>();
            Set(view, "safeButton", safeButton);
            Set(view, "riskyButton", riskyButton);
            Set(view, "safeLabel", safeLabel);
            Set(view, "riskyLabel", riskyLabel);
            Set(view, "safeBackground", safeImage);
            Set(view, "riskyBackground", riskyImage);
            Set(view, "safeIcon", safeIcon);
            Set(view, "riskyIcon", riskyIcon);
            Set(view, "safeFrame", safeFrame);
            Set(view, "riskyFrame", riskyFrame);
            return view;
        }

        // A gold frame behind (shown on the selected card), the coloured face, the piece icon on the left, the name.
        private static Button Card(RectTransform card, UiIcons icons, out TextMeshProUGUI label, out Image face, out Image icon,
            out Image frame)
        {
            RectTransform frameRect = NewStretch("Frame", card);
            frameRect.offsetMin = new Vector2(-8f, -8f);
            frameRect.offsetMax = new Vector2(8f, 8f);
            frame = AddImage(frameRect, icons.RoundedRect, new Color(1f, 0.84f, 0.3f, 1f), sliced: true);
            frame.raycastTarget = false;
            RectTransform faceRect = NewStretch("Face", card);
            face = AddImage(faceRect, icons.RoundedRect, Color.white, sliced: true);
            var button = card.gameObject.AddComponent<Button>();
            button.targetGraphic = face;
            RectTransform iconRect = NewStretch("Icon", card); // left 38 % of the card
            iconRect.anchorMax = new Vector2(0.38f, 1f);
            iconRect.offsetMin = new Vector2(14f, 30f);
            iconRect.offsetMax = new Vector2(-4f, -30f);
            icon = AddImage(iconRect, null, Color.white);
            icon.raycastTarget = false;
            RectTransform nameRect = NewStretch("Name", card); // the rest, never under the icon
            nameRect.anchorMin = new Vector2(0.4f, 0f);
            nameRect.offsetMin = new Vector2(0f, 14f);
            nameRect.offsetMax = new Vector2(-12f, -14f);
            label = AddText(nameRect, "", 40f);
            label.textWrappingMode = TextWrappingModes.Normal;
            return button;
        }

        private static RotateButton BuildRotate(Transform parent, UiIcons icons)
        {
            RectTransform rect = NewRect("RotateButton", parent, new Vector2(1f, 0f), new Vector2(220f, 220f), new Vector2(-Margin, Margin));
            AddImage(rect, icons.Circle, DarkButton);
            AddImage(NewStretch("Icon", rect), icons.RotateCw, Color.white).raycastTarget = false;
            return rect.gameObject.AddComponent<RotateButton>();
        }

        private static Button BuildPauseButton(Transform parent, UiIcons icons)
        {
            RectTransform rect = NewRect("PauseButton", parent, new Vector2(1f, 1f), new Vector2(130f, 130f), new Vector2(-Margin, -Margin));
            Image background = AddImage(rect, icons.Circle, DarkButton);
            AddImage(NewStretch("Icon", rect), icons.Pause, Color.white).raycastTarget = false;
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = background;
            return button;
        }

        private static TutorialHintView BuildHint(Transform parent, UiIcons icons)
        {
            var size = new Vector2(900f, 124f);
            // Just above the cards: the top of the screen belongs to the piece in hand, which the hints talk about.
            RectTransform rect = NewRect("TutorialHint", parent, new Vector2(0.5f, 0f), size, new Vector2(0f, 300f));
            Layout(rect, new Vector2(0f, Margin + CardSize.y + 36f), new Vector2(0f, Margin + 40f), size);
            AddImage(rect, icons.RoundedRect, Bubble, sliced: true).raycastTarget = false;
            var view = rect.gameObject.AddComponent<TutorialHintView>();
            Set(view, "label", AddText(rect, "", 48f));
            return view;
        }

        private static void Layout(RectTransform rect, Vector2 portrait, Vector2 landscape, Vector2? size = null)
        {
            Vector2 s = size ?? rect.sizeDelta;
            var layout = rect.gameObject.AddComponent<OrientationLayout>();
            layout.Set(new OrientationLayout.Placement { anchor = rect.anchorMin, position = portrait, size = s },
                new OrientationLayout.Placement { anchor = rect.anchorMin, position = landscape, size = s });
        }
    }
}
