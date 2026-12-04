using ChaosTower.Gameplay;
using ChaosTower.Gameplay.Run;
using UnityEngine;
using UnityEngine.UI;

namespace ChaosTower.UI.Hud
{
    // Hearts left in the run: full icons for the remaining ones, faded for the lost ones.
    public sealed class HeartsView : MonoBehaviour
    {
        [SerializeField] private Image[] hearts;
        [SerializeField] private Color fullColor = new Color(0.93f, 0.27f, 0.33f, 1f);
        [SerializeField] private Color lostColor = new Color(0.1f, 0.1f, 0.15f, 0.35f);

        private RunController _run;

        public void Init(GameContext context)
        {
            _run = context.Run;
            _run.HeartsChanged += Show;
            Show(_run.Hearts);
        }

        private void OnDestroy()
        {
            if (_run != null)
                _run.HeartsChanged -= Show;
        }

        private void Show(int left)
        {
            for (int i = 0; i < hearts.Length; i++)
            {
                hearts[i].gameObject.SetActive(i < _run.MaxHearts);
                hearts[i].color = i < left ? fullColor : lostColor;
            }
        }
    }
}
