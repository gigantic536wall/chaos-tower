using TMPro;
using UnityEngine;

namespace ChaosTower.UI.Popups
{
    // A short message in the middle of the screen («Новый рекорд!», later zone names and ad errors): pops in, holds,
    // fades out. Unscaled time, so it also works during slow motion.
    public sealed class ToastView : MonoBehaviour
    {
        private const float PopSeconds = 0.15f;

        [SerializeField] private TMP_Text label;
        [SerializeField] private CanvasGroup group;
        [SerializeField] private float holdSeconds = 1.4f;
        [SerializeField] private float fadeSeconds = 0.4f;

        private float _time = -1f;

        public void Init() => Hide();

        public void Show(string text)
        {
            label.text = text;
            _time = 0f;
            gameObject.SetActive(true);
            Apply();
        }

        private void Update()
        {
            if (_time < 0f)
                return;
            _time += Time.unscaledDeltaTime;
            if (_time >= PopSeconds + holdSeconds + fadeSeconds)
            {
                Hide();
                return;
            }
            Apply();
        }

        private void Apply()
        {
            float pop = Mathf.Clamp01(_time / PopSeconds);
            transform.localScale = Vector3.one * Mathf.Lerp(0.7f, 1f, 1f - (1f - pop) * (1f - pop));
            float fade = Mathf.Clamp01((_time - PopSeconds - holdSeconds) / fadeSeconds);
            group.alpha = 1f - fade;
        }

        private void Hide()
        {
            _time = -1f;
            gameObject.SetActive(false);
        }
    }
}
