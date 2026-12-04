using System.Collections.Generic;
using ChaosTower.EditorTools.Setup;
using ChaosTower.Gameplay.Data;
using ChaosTower.UI.Localization;
using UnityEditor;
using UnityEngine;

namespace ChaosTower.EditorTools
{
    // Tools → Validate Data: runs DataValidation over the game config plus the localization check (UI keys and piece
    // names present in both languages) and prints the result.
    public static class DataValidator
    {
        public const string GameConfigPath = "Assets/_Project/Data/Config/GameConfig.asset";

        [MenuItem("Tools/Validate Data")]
        public static void Run()
        {
            var config = AssetDatabase.LoadAssetAtPath<GameConfig>(GameConfigPath);
            List<string> errors = DataValidation.Validate(config);
            errors.AddRange(ValidateLocalization(config, AssetDatabase.LoadAssetAtPath<LocalizationTable>(LocalizationBuilder.TablePath)));
            if (errors.Count == 0)
                Debug.Log("[DataValidator] Данные в порядке.");
            else
                Debug.LogError($"[DataValidator] Ошибок: {errors.Count}\n- " + string.Join("\n- ", errors));
        }

        public static List<string> ValidateLocalization(GameConfig config, LocalizationTable table)
        {
            var errors = new List<string>();
            if (table == null)
            {
                errors.Add("Нет таблицы локализации: Tools → Setup → Rebuild Localization.");
                return errors;
            }

            var entries = new Dictionary<string, LocalizationTable.Entry>();
            foreach (LocalizationTable.Entry entry in table.entries)
                if (entry != null && !string.IsNullOrEmpty(entry.key))
                    entries[entry.key] = entry;

            foreach (string key in UiKeys.All)
                CheckKey(key, entries, errors);
            if (config != null && config.sky != null && config.sky.zones != null)
                foreach (SkyConfig.Zone zone in config.sky.zones)
                    CheckKey(zone.nameKey, entries, errors);
            if (config != null && config.skins != null)
                foreach (SkinData skin in config.skins)
                    if (skin != null)
                        CheckKey(skin.nameKey, entries, errors);
            if (config != null && config.pieceSet != null)
                foreach (PieceData piece in config.pieceSet.pieces)
                    if (piece != null)
                        CheckKey(piece.nameKey, entries, errors);
            return errors;
        }

        private static void CheckKey(string key, Dictionary<string, LocalizationTable.Entry> entries, List<string> errors)
        {
            if (!entries.TryGetValue(key, out LocalizationTable.Entry entry))
                errors.Add($"Локализация: нет ключа «{key}».");
            else if (string.IsNullOrEmpty(entry.ru) || string.IsNullOrEmpty(entry.en))
                errors.Add($"Локализация: у «{key}» нет перевода на оба языка.");
        }
    }
}
