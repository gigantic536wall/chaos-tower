using ChaosTower.Core.Utils;
using ChaosTower.Gameplay;
using ChaosTower.Gameplay.Tower;
using ChaosTower.UI.Localization;
using TMPro;
using UnityEngine;

namespace ChaosTower.UI.Hud
{
    // Current tower height («14,2 м» / «14.2 m»), updated only when it changes; written through a char buffer (no
    // garbage). Separator and unit follow the language.
    public sealed class HeightView : MonoBehaviour
    {
        [SerializeField] private TMP_Text label;

        private readonly char[] _buffer = new char[NumberFormat.HeightBufferSize];
        private TowerService _tower;
        private LocalizationService _localization;
        private char _separator = ',';
        private string _unit = "м";

        public void Init(GameContext context, LocalizationService localization)
        {
            _tower = context.Tower;
            _localization = localization;
            _tower.HeightChanged += Show;
            _localization.LanguageChanged += OnLanguageChanged;
            OnLanguageChanged();
        }

        private void OnDestroy()
        {
            if (_tower == null)
                return;
            _tower.HeightChanged -= Show;
            _localization.LanguageChanged -= OnLanguageChanged;
        }

        private void OnLanguageChanged()
        {
            _separator = _localization.Get(UiKeys.DecimalSeparator)[0];
            _unit = _localization.Get(UiKeys.Meter);
            Show(_tower.HeightCm);
        }

        private void Show(int centimeters)
        {
            int length = NumberFormat.WriteHeight(centimeters, _buffer, 0, _separator, _unit);
            label.SetCharArray(_buffer, 0, length);
        }
    }
}
