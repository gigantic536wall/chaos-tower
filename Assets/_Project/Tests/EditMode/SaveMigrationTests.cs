using System;
using ChaosTower.Gameplay.Save;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace ChaosTower.Tests.EditMode
{
    // Saves written by released versions must keep loading: the v1 fixture is a real save of version 1.
    public sealed class SaveMigrationTests
    {
        private const string FixturePath = "Assets/_Project/Tests/EditMode/Fixtures/save_v1.json";

        [Test]
        public void Version1Fixture_LoadsWithEveryField()
        {
            var json = AssetDatabase.LoadAssetAtPath<TextAsset>(FixturePath);
            var progress = JsonUtility.FromJson<GameProgress>(json.text);
            Assert.That(new SaveMigrator(Array.Empty<ISaveMigration>()).Migrate(progress), Is.True);

            Assert.That(progress.version, Is.EqualTo(GameProgress.CurrentVersion));
            Assert.That(progress.bestHeightCm, Is.EqualTo(2345));
            Assert.That(progress.coins, Is.EqualTo(187));
            Assert.That(progress.totalCoinsEarned, Is.EqualTo(612));
            Assert.That(progress.ownedSkins, Is.EquivalentTo(new[] { "wood", "candy" }));
            Assert.That(progress.selectedSkin, Is.EqualTo("candy"));
            Assert.That(progress.skinAdViews[0].skinId, Is.EqualTo("blocks"));
            Assert.That(progress.skinAdViews[0].views, Is.EqualTo(2));
            Assert.That(progress.tutorialDone, Is.True);
            Assert.That(progress.stats.runs, Is.EqualTo(14));
            Assert.That(progress.settings.soundOn, Is.False);
        }

        [Test]
        public void MissingStep_StopsAtTheReachedVersion()
        {
            var progress = new GameProgress { version = 1 };
            Assert.That(new SaveMigrator(Array.Empty<ISaveMigration>()).Migrate(progress, targetVersion: 3), Is.False);
            Assert.That(progress.version, Is.EqualTo(1));
        }

        private sealed class AddCoins : ISaveMigration
        {
            public int FromVersion => 1;
            public void Apply(GameProgress progress) => progress.coins += 10;
        }

        [Test]
        public void Steps_RunInOrder()
        {
            var progress = new GameProgress { version = 1, coins = 5 };
            Assert.That(new SaveMigrator(new ISaveMigration[] { new AddCoins() }).Migrate(progress, targetVersion: 2), Is.True);
            Assert.That(progress.version, Is.EqualTo(2));
            Assert.That(progress.coins, Is.EqualTo(15));
        }
    }
}
