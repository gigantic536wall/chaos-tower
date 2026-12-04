using ChaosTower.UI.Localization;
using UnityEditor;
using UnityEngine;

namespace ChaosTower.EditorTools.Setup
{
    // Tools → Setup → Rebuild Localization: writes every player-visible string (UI keys and piece names) into
    // Data/Localization/Loc_Main in Russian and English. The table is generated: edit the strings here.
    public static class LocalizationBuilder
    {
        public const string TablePath = "Assets/_Project/Data/Localization/Loc_Main.asset";

        private static readonly string[,] Strings =
        {
            { UiKeys.Title, "Башня хаоса", "Chaos Tower" },
            { UiKeys.Play, "Играть", "Play" },
            { UiKeys.Record, "Рекорд", "Best" },
            { UiKeys.NewRecord, "Новый рекорд!", "New record!" },
            { UiKeys.Again, "Ещё раз", "Again" },
            { UiKeys.Menu, "Меню", "Menu" },
            { UiKeys.CoinsEarned, "+{0} монет", "+{0} coins" },
            { UiKeys.Calm, "Штиль", "Calm" },
            { UiKeys.Wind, "ветер", "wind" },
            { UiKeys.Meter, "м", "m" },
            { UiKeys.DecimalSeparator, ",", "." },
            { UiKeys.RiskyMark, "×3", "×3" },
            { UiKeys.Settings, "Настройки", "Settings" },
            { UiKeys.Sound, "Звук", "Sound" },
            { UiKeys.Music, "Музыка", "Music" },
            { UiKeys.Language, "Язык", "Language" },
            { UiKeys.On, "Вкл", "On" },
            { UiKeys.Off, "Выкл", "Off" },
            { UiKeys.Close, "Закрыть", "Close" },
            { UiKeys.Pause, "Пауза", "Paused" },
            { UiKeys.Resume, "Продолжить", "Resume" },
            { UiKeys.TutorialDrag, "Веди пальцем — фигура поедет за ним", "Drag to move the piece" },
            { UiKeys.TutorialRelease, "Отпусти — фигура упадёт", "Release to drop it" },
            { UiKeys.TutorialCards, "Надёжная фигура или рискованная за ×3 монеты?", "Safe piece or a risky one for ×3 coins?" },
            { UiKeys.TutorialRotate, "Кнопка справа поворачивает фигуру", "The button on the right rotates the piece" },
            { UiKeys.ReviveOffer, "Башня рухнула!", "The tower fell!" },
            { UiKeys.ReviveButton, "Реклама: +2 сердца", "Ad: +2 hearts" }, // no ♥ / → glyphs in the font
            { UiKeys.NoThanks, "Нет, спасибо", "No, thanks" },
            { UiKeys.Leaderboard, "Рекорды", "Leaderboard" },
            { UiKeys.LeaderboardLoading, "Загрузка...", "Loading..." },
            { UiKeys.LeaderboardError, "Таблица сейчас недоступна", "The leaderboard is unavailable" },
            { UiKeys.LeaderboardLoginHint, "Войдите, чтобы попасть в таблицу", "Log in to get into the table" },
            { UiKeys.LogIn, "Войти", "Log in" },
            { UiKeys.AnonymousPlayer, "Игрок", "Player" },
            { UiKeys.DoubleCoins, "Реклама: забрать {0}", "Ad: collect {0}" },
            { UiKeys.AdUnavailable, "Реклама недоступна", "Ad is not available" },
            { UiKeys.Skins, "Скины", "Skins" },
            { UiKeys.SkinSelected, "Выбран", "Selected" },
            { UiKeys.SkinSelect, "Выбрать", "Select" },
            { UiKeys.SkinPrice, "{0} монет", "{0} coins" },
            { UiKeys.SkinAds, "Реклама: {0} / {1}", "Ad: {0} / {1}" },
            { UiKeys.Coins, "Монеты: {0}", "Coins: {0}" },
            { "skin.wood", "Дерево", "Wood" },
            { "skin.candy", "Конфеты", "Candy" },
            { "skin.stone", "Камень", "Stone" },
            { "skin.neon", "Неон", "Neon" },
            { "skin.gold", "Золото", "Gold" },
            { "skin.cubes", "Кубики", "Blocks" },
            { "sky.yard", "Двор", "Yard" },
            { "sky.clouds", "Облака", "Clouds" },
            { "sky.stratosphere", "Стратосфера", "Stratosphere" },
            { "sky.space", "Космос", "Space" },
            { "piece.cube", "Куб", "Cube" },
            { "piece.brick", "Кирпич", "Brick" },
            { "piece.plate", "Плита", "Slab" },
            { "piece.trapezoid", "Трапеция", "Trapezoid" },
            { "piece.bar", "Брус", "Block" },
            { "piece.column", "Колонна", "Column" },
            { "piece.triangle", "Треугольник", "Triangle" },
            { "piece.l", "Г", "L" },
            { "piece.t", "Т", "T" },
            { "piece.z", "Z", "Z" },
            { "piece.semicircle", "Полукруг", "Half-circle" },
            { "piece.beam", "Балка", "Beam" },
        };

        [MenuItem("Tools/Setup/Rebuild Localization")]
        public static LocalizationTable Rebuild()
        {
            var table = AssetUtil.EnsureAsset<LocalizationTable>(TablePath);
            table.entries.Clear();
            for (int i = 0; i < Strings.GetLength(0); i++)
                table.entries.Add(new LocalizationTable.Entry { key = Strings[i, 0], ru = Strings[i, 1], en = Strings[i, 2] });
            EditorUtility.SetDirty(table);
            AssetDatabase.SaveAssets();
            Debug.Log($"[LocalizationBuilder] Строк: {table.entries.Count}.");
            return table;
        }
    }
}
