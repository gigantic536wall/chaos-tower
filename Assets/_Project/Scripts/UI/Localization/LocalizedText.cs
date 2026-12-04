using TMPro;
using UnityEngine;

namespace ChaosTower.UI.Localization
{
    // A static label: shows the key's text and follows a language switch.
    [RequireComponent(typeof(TMP_Text))]
    public sealed class LocalizedText : MonoBehaviour
    {
        [SerializeField] private string key;

        private LocalizationService _localization;
        private TMP_Text _text;

        public void Init(LocalizationService localization, string textKey = null)
        {
            if (textKey != null)
                key = textKey;
            _localization = localization;
            _text = GetComponent<TMP_Text>();
            _localization.LanguageChanged += Refresh;
            Refresh();
        }

        private void OnDestroy()
        {
            if (_localization != null)
                _localization.LanguageChanged -= Refresh;
        }

        private void Refresh() => _text.text = _localization.Get(key);
    }
}
