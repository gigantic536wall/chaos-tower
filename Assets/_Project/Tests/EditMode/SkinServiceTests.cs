using ChaosTower.Gameplay.Data;
using ChaosTower.Gameplay.Economy;
using ChaosTower.Gameplay.Save;
using ChaosTower.Gameplay.Skins;
using NUnit.Framework;
using UnityEngine;

namespace ChaosTower.Tests.EditMode
{
    // Ф8.2: start skin owned, buying for coins, opening for ads (progress kept), selection.
    public sealed class SkinServiceTests
    {
        private SkinData _wood;
        private SkinData _candy;
        private SkinData _cubes;
        private GameProgress _progress;
        private EconomyService _economy;
        private SkinService _skins;
        private int _changed;
        private SkinData _selectedEvent;

        [SetUp]
        public void SetUp()
        {
            _wood = Skin("wood", SkinUnlock.Start, 0);
            _candy = Skin("candy", SkinUnlock.Coins, 150);
            _cubes = Skin("cubes", SkinUnlock.Ads, 0);
            _progress = new GameProgress();
            _economy = new EconomyService(_progress);
            _skins = new SkinService(new[] { _wood, _candy, _cubes }, _progress, _economy);
            _skins.Changed += () => _changed++;
            _skins.SelectedChanged += s => _selectedEvent = s;
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_wood);
            Object.DestroyImmediate(_candy);
            Object.DestroyImmediate(_cubes);
        }

        [Test]
        public void StartSkin_IsOwnedAndSelected()
        {
            Assert.That(_skins.IsOwned(_wood), Is.True);
            Assert.That(_skins.Selected, Is.SameAs(_wood));
            Assert.That(_skins.IsOwned(_candy), Is.False);
            Assert.That(_skins.Select(_candy), Is.False, "Не купленный скин не выбрать");
        }

        [Test]
        public void Buy_SpendsCoinsOwnsAndSelects()
        {
            _economy.Add(100);
            Assert.That(_skins.TryBuy(_candy), Is.False, "Не хватает монет");
            Assert.That(_economy.Coins, Is.EqualTo(100));

            _economy.Add(80);
            Assert.That(_skins.TryBuy(_candy), Is.True);
            Assert.That(_economy.Coins, Is.EqualTo(30));
            Assert.That(_progress.ownedSkins, Does.Contain("candy"));
            Assert.That(_progress.selectedSkin, Is.EqualTo("candy"));
            Assert.That(_selectedEvent, Is.SameAs(_candy));
            Assert.That(_skins.TryBuy(_candy), Is.False, "Второй раз не покупается");

            Assert.That(_skins.Select(_wood), Is.True);
            Assert.That(_skins.Selected, Is.SameAs(_wood));
        }

        [Test]
        public void AdSkin_OpensOnTheLastViewAndKeepsProgress()
        {
            _skins.AddAdView(_cubes);
            _skins.AddAdView(_cubes);
            Assert.That(_skins.AdViews(_cubes), Is.EqualTo(2));
            Assert.That(_skins.IsOwned(_cubes), Is.False);
            Assert.That(_changed, Is.EqualTo(2), "Каждый просмотр сохраняется");

            _skins.AddAdView(_cubes);
            Assert.That(_skins.IsOwned(_cubes), Is.True);
            Assert.That(_skins.Selected, Is.SameAs(_cubes));
            Assert.That(_skins.TryBuy(_cubes), Is.False, "За монеты не продаётся");
        }

        [Test]
        public void UnknownSelectedSkin_FallsBackToTheStartSkin()
        {
            _progress.selectedSkin = "removed";
            Assert.That(_skins.Selected, Is.SameAs(_wood));
        }

        private static SkinData Skin(string id, SkinUnlock unlock, int price)
        {
            var skin = ScriptableObject.CreateInstance<SkinData>();
            skin.id = id;
            skin.unlock = unlock;
            skin.price = price;
            skin.adViews = 3;
            return skin;
        }
    }
}
