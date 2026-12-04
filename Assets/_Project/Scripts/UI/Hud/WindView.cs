using ChaosTower.Gameplay;
using ChaosTower.Gameplay.Wind;
using ChaosTower.UI.Localization;
using TMPro;
using UnityEngine;

namespace ChaosTower.UI.Hud
{
    // Wind of the current move, shown before the drop: «Штиль» or one to three arrows towards where it blows
    // (the font has no «→», so the arrows are «»»). Labels are prepared per language, not per move.
    public sealed class WindView : MonoBehaviour
    {
        [SerializeField] private TMP_Text label;

        private readonly string[] _right = new string[4];
        private readonly string[] _left = new string[4];
        private WindService _wind;
        private LocalizationService _localization;

        public void Init(GameContext context, LocalizationService localization)
        {
            _wind = context.Wind;
            _localization = localization;
            _wind.WindChanged += Show;
            _localization.LanguageChanged += OnLanguageChanged;
            OnLanguageChanged();
        }

        private void OnDestroy()
        {
            if (_wind == null)
                return;
            _wind.WindChanged -= Show;
            _localization.LanguageChanged -= OnLanguageChanged;
        }

        private void OnLanguageChanged()
        {
            string calm = _localization.Get(UiKeys.Calm);
            string wind = _localization.Get(UiKeys.Wind);
            _right[0] = _left[0] = calm;
            for (int level = 1; level <= 3; level++)
            {
                _right[level] = wind + " " + new string('»', level);
                _left[level] = new string('«', level) + " " + wind;
            }
            Show();
        }

        private void Show()
        {
            int level = Mathf.Clamp(_wind.Level, 0, 3);
            label.text = _wind.Acceleration >= 0f ? _right[level] : _left[level];
        }
    }
}
