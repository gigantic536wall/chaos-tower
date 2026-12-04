using ChaosTower.Gameplay;
using ChaosTower.Gameplay.Aim;
using ChaosTower.Gameplay.Run;
using ChaosTower.UI.Localization;
using ChaosTower.UI.Popups;
using UnityEngine;
using UnityEngine.UI;

namespace ChaosTower.UI.Hud
{
    // In-run HUD: stats (height, hearts, coins) outside the menu, move controls (wind, cards, rotate, pause, tutorial
    // hint) only while playing.
    public sealed class HudView : MonoBehaviour
    {
        [SerializeField] private HeightView height;
        [SerializeField] private HeartsView hearts;
        [SerializeField] private CoinsView coins;
        [SerializeField] private WindView wind;
        [SerializeField] private CardsView cards;
        [SerializeField] private TutorialHintView tutorialHint;
        [SerializeField] private Button pauseButton;
        [SerializeField] private GameObject statsGroup;
        [SerializeField] private GameObject moveGroup;

        private RunController _run;
        private UIRoot _root;

        public void Init(GameContext context, AimController aim, LocalizationService localization, UIRoot root)
        {
            _run = context.Run;
            _root = root;
            height.Init(context, localization);
            hearts.Init(context);
            coins.Init(context);
            wind.Init(context, localization);
            cards.Init(aim, localization, context.Skins);
            tutorialHint.Init(context.Tutorial, localization);
            pauseButton.onClick.AddListener(_root.OpenPause);
            _run.StateChanged += OnStateChanged;
            OnStateChanged(_run.State);
        }

        private void OnDestroy()
        {
            if (_run == null)
                return;
            _run.StateChanged -= OnStateChanged;
            pauseButton.onClick.RemoveListener(_root.OpenPause);
        }

        private void OnStateChanged(RunState state)
        {
            moveGroup.SetActive(state == RunState.Playing);
            statsGroup.SetActive(state != RunState.Menu);
        }
    }
}
