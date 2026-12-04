using ChaosTower.Core.Utils;
using ChaosTower.Gameplay;
using ChaosTower.Gameplay.Economy;
using TMPro;
using UnityEngine;

namespace ChaosTower.UI.Hud
{
    // Coin balance next to the coin icon, updated only when it changes (no garbage).
    public sealed class CoinsView : MonoBehaviour
    {
        [SerializeField] private TMP_Text label;

        private readonly char[] _buffer = new char[12];
        private EconomyService _economy;

        public void Init(GameContext context)
        {
            _economy = context.Economy;
            _economy.CoinsChanged += Show;
            Show(_economy.Coins);
        }

        private void OnDestroy()
        {
            if (_economy != null)
                _economy.CoinsChanged -= Show;
        }

        private void Show(int coins) => label.SetCharArray(_buffer, 0, NumberFormat.WriteInt(coins, _buffer, 0));
    }
}
