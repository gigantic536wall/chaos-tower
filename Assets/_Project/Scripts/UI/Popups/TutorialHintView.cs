using ChaosTower.Gameplay.Run;
using ChaosTower.UI.Localization;
using TMPro;
using UnityEngine;

namespace ChaosTower.UI.Popups
{
    // The current tutorial hint as a bubble above the cards; hidden when there is none.
    public sealed class TutorialHintView : MonoBehaviour
    {
        [SerializeField] private TMP_Text label;

        private TutorialService _tutorial;
        private LocalizationService _localization;

        public void Init(TutorialService tutorial, LocalizationService localization)
        {
            _tutorial = tutorial;
            _localization = localization;
            _tutorial.HintChanged += Show;
            _localization.LanguageChanged += Refresh;
            Show(_tutorial.Hint);
        }

        private void OnDestroy()
        {
            if (_tutorial == null)
                return;
            _tutorial.HintChanged -= Show;
            _localization.LanguageChanged -= Refresh;
        }

        private void Refresh() => Show(_tutorial.Hint);

        private void Show(TutorialHint hint)
        {
            string key = KeyOf(hint);
            gameObject.SetActive(key != null);
            if (key != null)
                label.text = _localization.Get(key);
        }

        private static string KeyOf(TutorialHint hint)
        {
            switch (hint)
            {
                case TutorialHint.Drag: return UiKeys.TutorialDrag;
                case TutorialHint.Release: return UiKeys.TutorialRelease;
                case TutorialHint.Cards: return UiKeys.TutorialCards;
                case TutorialHint.Rotate: return UiKeys.TutorialRotate;
                default: return null;
            }
        }
    }
}
