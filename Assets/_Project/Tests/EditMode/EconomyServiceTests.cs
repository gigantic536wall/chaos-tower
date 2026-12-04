using System.Collections.Generic;
using ChaosTower.Gameplay.Economy;
using ChaosTower.Gameplay.Save;
using NUnit.Framework;

namespace ChaosTower.Tests.EditMode
{
    public sealed class EconomyServiceTests
    {
        [Test]
        public void Add_IncreasesCoinsAndTotal_AndNotifies()
        {
            var progress = new GameProgress();
            var economy = new EconomyService(progress);
            var events = new List<int>();
            economy.CoinsChanged += events.Add;

            economy.Add(3);
            economy.Add(10);

            Assert.That(economy.Coins, Is.EqualTo(13));
            Assert.That(economy.TotalEarned, Is.EqualTo(13));
            Assert.That(events, Is.EqualTo(new[] { 3, 13 }));
        }

        [TestCase(0)]
        [TestCase(-5)]
        public void Add_IgnoresNonPositive(int amount)
        {
            var economy = new EconomyService(new GameProgress());
            economy.Add(amount);
            Assert.That(economy.Coins, Is.EqualTo(0));
        }

        [Test]
        public void TrySpend_FailsWithoutEnough_AndKeepsTotal()
        {
            var progress = new GameProgress { coins = 100, totalCoinsEarned = 100 };
            var economy = new EconomyService(progress);

            Assert.That(economy.TrySpend(150), Is.False);
            Assert.That(economy.Coins, Is.EqualTo(100));
            Assert.That(economy.TrySpend(60), Is.True);
            Assert.That(economy.Coins, Is.EqualTo(40));
            Assert.That(economy.TotalEarned, Is.EqualTo(100), "totalCoinsEarned только растёт");
        }
    }
}
