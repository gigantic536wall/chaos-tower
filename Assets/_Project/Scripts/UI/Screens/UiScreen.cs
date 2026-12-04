using UnityEngine;

namespace ChaosTower.UI.Screens
{
    // A full-screen panel. Screens driven by the run state (menu, results) show themselves; overlay screens (pause,
    // settings) go through UIRoot's stack and close with Esc or their close button when CanClose.
    public abstract class UiScreen : MonoBehaviour
    {
        public bool IsOpen => gameObject.activeSelf;

        public virtual bool CanClose => true;

        public virtual void Show() => gameObject.SetActive(true);

        public virtual void Hide() => gameObject.SetActive(false);
    }
}
