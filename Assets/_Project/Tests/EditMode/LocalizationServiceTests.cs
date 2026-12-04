using ChaosTower.UI.Localization;
using NUnit.Framework;
using UnityEngine;

namespace ChaosTower.Tests.EditMode
{
    public sealed class LocalizationServiceTests
    {
        private LocalizationTable _table;

        [SetUp]
        public void SetUp()
        {
            _table = ScriptableObject.CreateInstance<LocalizationTable>();
            _table.entries.Add(new LocalizationTable.Entry { key = "piece.cube", ru = "Куб", en = "Cube" });
            _table.entries.Add(new LocalizationTable.Entry { key = "only.ru", ru = "Только русский", en = "" });
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_table);

        [TestCase("ru", "ru")]
        [TestCase("ru-RU", "ru")]
        [TestCase("be", "ru")]
        [TestCase("kk", "ru")]
        [TestCase("en", "en")]
        [TestCase("tr", "en")]
        [TestCase("", "en")]
        [TestCase(null, "en")]
        public void PlatformLanguage_ResolvesToRussianOrEnglish(string platform, string expected)
        {
            Assert.That(LocalizationService.Resolve(platform), Is.EqualTo(expected));
        }

        [Test]
        public void Get_ReturnsTheCurrentLanguage_AndFollowsASwitch()
        {
            var localization = new LocalizationService(_table, "ru");
            int changes = 0;
            localization.LanguageChanged += () => changes++;

            Assert.That(localization.Get("piece.cube"), Is.EqualTo("Куб"));
            localization.SetLanguage("en");
            Assert.That(localization.Get("piece.cube"), Is.EqualTo("Cube"));
            localization.SetLanguage("en");
            Assert.That(changes, Is.EqualTo(1), "Повторное переключение на тот же язык не шлёт событие");
        }

        [Test]
        public void MissingKeyOrTranslation_ShowsTheKey()
        {
            var localization = new LocalizationService(_table, "en");

            Assert.That(localization.Get("no.such.key"), Is.EqualTo("no.such.key"));
            Assert.That(localization.Get("only.ru"), Is.EqualTo("only.ru"));
        }
    }
}
