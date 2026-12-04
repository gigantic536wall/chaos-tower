using UnityEngine;

namespace ChaosTower.Gameplay.Data
{
    // Coins (Docs/GAME_DESIGN.md → «Стартовые значения»): per settled piece by card, record bonus, rewarded ×2.
    [CreateAssetMenu(menuName = "ChaosTower/Economy Config", fileName = "EconomyConfig")]
    public sealed class EconomyConfig : ScriptableObject
    {
        [Min(0)] public int safeCoins = 1;
        [Min(0)] public int riskyCoins = 3;
        [Min(0)] public int recordBonus = 10;
        [Min(1)] public int doubleCoinsMultiplier = 2;
    }
}
