using System;
using System.Collections.Generic;
using ChaosTower.Core.Logging;

namespace ChaosTower.UI.Localization
{
    // Key → string in the platform's language: Russian for ru and the CIS languages Yandex serves in Russian,
    // English for everything else. A missing key shows the key itself (and is logged once); the validator
    // keeps the table complete.
    public sealed class LocalizationService
    {
        public const string Russian = "ru";
        public const string English = "en";

        private static readonly string[] RussianSpeaking = { "ru", "be", "kk", "uk", "uz" };

        private readonly Dictionary<string, LocalizationTable.Entry> _entries =
            new Dictionary<string, LocalizationTable.Entry>();
        private readonly HashSet<string> _reported = new HashSet<string>();

        public LocalizationService(LocalizationTable table, string platformLanguage)
        {
            foreach (LocalizationTable.Entry entry in table.entries)
                if (entry != null && !string.IsNullOrEmpty(entry.key))
                    _entries[entry.key] = entry;
            Language = Resolve(platformLanguage);
        }

        public event Action LanguageChanged;

        public string Language { get; private set; }

        public static string Resolve(string platformLanguage)
        {
            if (string.IsNullOrEmpty(platformLanguage))
                return English;
            string code = platformLanguage.ToLowerInvariant();
            if (code.Length > 2)
                code = code.Substring(0, 2);
            return Array.IndexOf(RussianSpeaking, code) >= 0 ? Russian : English;
        }

        public void SetLanguage(string language)
        {
            string resolved = Resolve(language);
            if (resolved == Language)
                return;
            Language = resolved;
            LanguageChanged?.Invoke();
        }

        public string Get(string key)
        {
            if (key != null && _entries.TryGetValue(key, out LocalizationTable.Entry entry))
            {
                string text = Language == Russian ? entry.ru : entry.en;
                if (!string.IsNullOrEmpty(text))
                    return text;
            }
            if (key != null && _reported.Add(key))
                GameLog.Warning($"Нет перевода «{key}» ({Language}).");
            return key ?? string.Empty;
        }

        public bool Has(string key) => key != null && _entries.ContainsKey(key);
    }
}
