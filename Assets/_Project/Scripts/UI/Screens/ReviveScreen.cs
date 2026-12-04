using ChaosTower.Gameplay;
using ChaosTower.Gameplay.Monetization;
using ChaosTower.Gameplay.Run;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChaosTower.UI.Screens
{
    // The revive popup after a collapse: «Башня рухнула!», «Реклама: +2 сердца» with the seconds left, «Нет, спасибо».
    // Shown in the ReviveOffer state; the timer belongs to RunController (it stops while the ad runs). Texts are
    // LocalizedText; the countdown uses TMP SetText (no allocations per frame).
    public sealed class ReviveScreen : UiScreen
    {
        [SerializeField] private Button reviveButton;
        [SerializeField] private Button noThanksButton;
        [SerializeField] private TMP_Text timerLabel;
        [SerializeField] private Image timerFill;

        private RunController _run;
        private ReviveOffer _offer;
        private float _offerSeconds;
        private int _shownSeconds = -1;

        public override bool CanClose => false;

        public void Init(GameContext context)
        {
            _run = context.Run;
            _offer = context.Revive;
            _offerSeconds = context.Config.run.reviveOfferSeconds;
            _run.StateChanged += OnStateChanged;
            reviveButton.onClick.AddListener(_offer.Request);
            noThanksButton.onClick.AddListener(_run.DeclineRevive);
            OnStateChanged(_run.State);
        }

        private void OnDestroy()
        {
            if (_run == null)
                return;
            _run.StateChanged -= OnStateChanged;
            reviveButton.onClick.RemoveListener(_offer.Request);
            noThanksButton.onClick.RemoveListener(_run.DeclineRevive);
        }

        private void Update()
        {
            float left = Mathf.Max(0f, _run.ReviveTimeLeft);
            timerFill.fillAmount = _offerSeconds > 0f ? left / _offerSeconds : 0f;
            int seconds = Mathf.CeilToInt(left);
            if (seconds == _shownSeconds)
                return;
            _shownSeconds = seconds;
            timerLabel.SetText("{0}", seconds);
        }

        private void OnStateChanged(RunState state)
        {
            if (state == RunState.ReviveOffer)
            {
                _shownSeconds = -1;
                Show();
            }
            else
            {
                Hide();
            }
        }
    }
}
