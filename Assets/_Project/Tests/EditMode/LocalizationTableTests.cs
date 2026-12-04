using ChaosTower.Gameplay.Data;
using ChaosTower.UI.Localization;
using NUnit.Framework;
using UnityEditor;

namespace ChaosTower.Tests.EditMode
{
    // Every UI key and piece name has a Russian and an English string in Loc_Main.
    public sealed class LocalizationTableTests
    {
        [Test]
        public void UiKeysAndPieceNames_AreTranslated()
        {
            var table = AssetDatabase.LoadAssetAtPath<LocalizationTable>("Assets/_Project/Data/Localization/Loc_Main.asset");
            Assert.That(table, Is.Not.Null, "Tools → Setup → Rebuild Localization");
            var config = AssetDatabase.LoadAssetAtPath<GameConfig>("Assets/_Project/Data/Config/GameConfig.asset");

            var ru = new LocalizationService(table, "ru");
            var en = new LocalizationService(table, "en");
            foreach (string key in UiKeys.All)
                AssertTranslated(table, key);
            foreach (PieceData piece in config.pieceSet.pieces)
                AssertTranslated(table, piece.nameKey);

            Assert.That(ru.Get(UiKeys.Play), Is.EqualTo("Играть"));
            Assert.That(en.Get(UiKeys.Play), Is.EqualTo("Play"));
        }

        private static void AssertTranslated(LocalizationTable table, string key)
        {
            LocalizationTable.Entry entry = table.entries.Find(e => e.key == key);
            Assert.That(entry, Is.Not.Null, key);
            Assert.That(entry.ru, Is.Not.Empty, key + " ru");
            Assert.That(entry.en, Is.Not.Empty, key + " en");
        }
    }
}
