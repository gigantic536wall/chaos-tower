using System;
using System.Collections.Generic;
using ChaosTower.Gameplay.Data;
using ChaosTower.Gameplay.Economy;
using ChaosTower.Gameplay.Save;

namespace ChaosTower.Gameplay.Skins
{
    // Owns the skins part of the progress (ownedSkins, selectedSkin, skinAdViews): buying for coins (EconomyService),
    // progress for rewarded ads, choosing. A newly opened skin is selected at once. Changed → AutoSave saves.
    public sealed class SkinService
    {
        private readonly IReadOnlyList<SkinData> _skins;
        private readonly GameProgress _progress;
        private readonly EconomyService _economy;

        public SkinService(IReadOnlyList<SkinData> skins, GameProgress progress, EconomyService economy)
        {
            _skins = skins;
            _progress = progress;
            _economy = economy;
        }

        // Ownership, ad progress or the selection changed.
        public event Action Changed;
        public event Action<SkinData> SelectedChanged;

        public IReadOnlyList<SkinData> Skins => _skins;

        public SkinData Selected => Find(_progress.selectedSkin) ?? _skins[0];

        public bool IsOwned(SkinData skin) => skin.unlock == SkinUnlock.Start || _progress.ownedSkins.Contains(skin.id);

        public bool IsSelected(SkinData skin) => Selected == skin;

        public int AdViews(SkinData skin)
        {
            foreach (SkinAdProgress entry in _progress.skinAdViews)
                if (entry.skinId == skin.id)
                    return entry.views;
            return 0;
        }

        public bool CanAfford(SkinData skin) => _economy.Coins >= skin.price;

        public bool TryBuy(SkinData skin)
        {
            if (skin.unlock != SkinUnlock.Coins || IsOwned(skin) || !_economy.TrySpend(skin.price))
                return false;
            Own(skin);
            return true;
        }

        public bool Select(SkinData skin)
        {
            if (!IsOwned(skin))
                return false;
            if (!IsSelected(skin))
            {
                _progress.selectedSkin = skin.id;
                SelectedChanged?.Invoke(skin);
                Changed?.Invoke();
            }
            return true;
        }

        // One watched ad for an Ads skin; the last one opens it.
        public void AddAdView(SkinData skin)
        {
            if (skin.unlock != SkinUnlock.Ads || IsOwned(skin))
                return;
            SkinAdProgress entry = null;
            foreach (SkinAdProgress e in _progress.skinAdViews)
                if (e.skinId == skin.id)
                    entry = e;
            if (entry == null)
            {
                entry = new SkinAdProgress { skinId = skin.id };
                _progress.skinAdViews.Add(entry);
            }
            entry.views++;
            if (entry.views >= skin.adViews)
                Own(skin);
            else
                Changed?.Invoke();
        }

        private void Own(SkinData skin)
        {
            if (!_progress.ownedSkins.Contains(skin.id))
                _progress.ownedSkins.Add(skin.id);
            if (!Select(skin))
                Changed?.Invoke();
        }

        private SkinData Find(string id)
        {
            for (int i = 0; i < _skins.Count; i++)
                if (_skins[i].id == id)
                    return _skins[i];
            return null;
        }
    }
}
