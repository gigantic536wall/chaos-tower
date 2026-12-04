using System.Collections.Generic;
using ChaosTower.Gameplay.Save;
using NUnit.Framework;

namespace ChaosTower.Tests.EditMode
{
    public sealed class SaveMergerTests
    {
        [Test]
        public void Merge_KeepsTheRicherCopyAndJoinsWhatOnlyGrows()
        {
            var cloud = new GameProgress { coins = 900, totalCoinsEarned = 5000, bestHeightCm = 2100, saveCounter = 40 };
            cloud.ownedSkins.Add("candy");
            cloud.skinAdViews.Add(new SkinAdProgress { skinId = "neon", views = 1 });
            var local = new GameProgress { coins = 30, totalCoinsEarned = 300, bestHeightCm = 3400, saveCounter = 7, tutorialDone = true };
            local.ownedSkins.Add("ice");
            local.skinAdViews.Add(new SkinAdProgress { skinId = "neon", views = 3 });
            local.skinAdViews.Add(new SkinAdProgress { skinId = "gold", views = 2 });

            GameProgress merged = SaveMerger.Merge(local, cloud);

            Assert.That(merged, Is.SameAs(cloud), "База — копия с большим totalCoinsEarned");
            Assert.That(merged.coins, Is.EqualTo(900), "Монеты не складываются");
            Assert.That(merged.bestHeightCm, Is.EqualTo(3400));
            Assert.That(merged.saveCounter, Is.EqualTo(40));
            Assert.That(merged.tutorialDone, Is.True);
            Assert.That(merged.ownedSkins, Is.EquivalentTo(new[] { "wood", "candy", "ice" }));
            Assert.That(Views(merged.skinAdViews, "neon"), Is.EqualTo(3));
            Assert.That(Views(merged.skinAdViews, "gold"), Is.EqualTo(2));
        }

        [Test]
        public void EqualEarnings_TheLargerSaveCounterWins()
        {
            var a = new GameProgress { coins = 10, totalCoinsEarned = 100, saveCounter = 5 };
            var b = new GameProgress { coins = 20, totalCoinsEarned = 100, saveCounter = 9 };

            Assert.That(SaveMerger.Merge(a, b).coins, Is.EqualTo(20));
        }

        [Test]
        public void OneCopyMissing_TheOtherIsReturned()
        {
            var only = new GameProgress { coins = 5 };

            Assert.That(SaveMerger.Merge(only, null), Is.SameAs(only));
            Assert.That(SaveMerger.Merge(null, only), Is.SameAs(only));
            Assert.That(SaveMerger.Merge(null, null), Is.Null);
        }

        [Test]
        public void Sanitizer_FixesBrokenValues()
        {
            var progress = new GameProgress
            {
                coins = -5,
                bestHeightCm = 1000,
                bestHeightCmSubmitted = 2000,
                ownedSkins = new List<string> { "candy", "candy", "", "ghost" },
                selectedSkin = "neon",
                skinAdViews = new List<SkinAdProgress> { null, new SkinAdProgress { skinId = "neon", views = -2 } },
                stats = null,
                settings = null,
            };

            int fixes = new SaveSanitizer(new[] { "wood", "candy", "neon" }).Sanitize(progress);

            Assert.That(fixes, Is.GreaterThan(0));
            Assert.That(progress.coins, Is.EqualTo(0));
            Assert.That(progress.bestHeightCmSubmitted, Is.EqualTo(1000));
            Assert.That(progress.ownedSkins, Is.EqualTo(new[] { "wood", "candy" }));
            Assert.That(progress.selectedSkin, Is.EqualTo("wood"));
            Assert.That(progress.skinAdViews.Count, Is.EqualTo(1));
            Assert.That(progress.skinAdViews[0].views, Is.EqualTo(0));
            Assert.That(progress.stats, Is.Not.Null);
            Assert.That(progress.settings, Is.Not.Null);
            Assert.That(new SaveSanitizer().Sanitize(new GameProgress()), Is.EqualTo(0), "Новый прогресс не трогаем");
        }

        private static int Views(List<SkinAdProgress> list, string skin) => list.Find(v => v.skinId == skin).views;
    }
}
