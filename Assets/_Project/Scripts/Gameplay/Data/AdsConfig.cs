using UnityEngine;

namespace ChaosTower.Gameplay.Data
{
    // Ad rules (Docs/GAME_DESIGN.md → «Монетизация»): when an interstitial may be shown, when coins ×2 is offered.
    // The revive numbers are run rules (RunConfig), the ×2 multiplier is in EconomyConfig.
    [CreateAssetMenu(menuName = "ChaosTower/Ads Config", fileName = "AdsConfig")]
    public sealed class AdsConfig : ScriptableObject
    {
        [Header("Interstitial (только «Ещё раз» / «Меню» на итогах)")]
        [Tooltip("с с прошлого interstitial")] public float interstitialInterval = 150f;
        [Tooltip("с после rewarded")] public float interstitialAfterRewarded = 60f;
        [Tooltip("Не раньше итогов этого по счёту забега сессии (2 = не после первого)")]
        [Min(1)] public int interstitialFromRun = 2;

        [Header("Монеты ×2")]
        [Tooltip("Предложение только если за забег заработано не меньше")]
        [Min(1)] public int doubleCoinsMinimum = 10;
    }
}
