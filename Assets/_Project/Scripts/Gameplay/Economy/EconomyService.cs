using System;
using ChaosTower.Gameplay.Save;

namespace ChaosTower.Gameplay.Economy
{
    // The only way to change coins (contract 5). totalCoinsEarned only grows: the save merge picks the base copy by it.
    public sealed class EconomyService
    {
        private readonly GameProgress _progress;

        public EconomyService(GameProgress progress)
        {
            _progress = progress;
        }

        // Fires with the new balance.
        public event Action<int> CoinsChanged;

        public int Coins => _progress.coins;
        public long TotalEarned => _progress.totalCoinsEarned;

        public void Add(int amount)
        {
            if (amount <= 0)
                return;
            _progress.coins += amount;
            _progress.totalCoinsEarned += amount;
            CoinsChanged?.Invoke(_progress.coins);
        }

        public bool TrySpend(int amount)
        {
            if (amount < 0 || _progress.coins < amount)
                return false;
            if (amount == 0)
                return true;
            _progress.coins -= amount;
            CoinsChanged?.Invoke(_progress.coins);
            return true;
        }
    }
}
