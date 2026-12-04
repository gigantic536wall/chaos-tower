using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ChaosTower.UI.Widgets
{
    // Tells the aim input whether a screen point is over interactive UI, so a press on a button never drops the piece.
    // Raycast buffers are reused: no allocations after the first call.
    public sealed class UiPointerBlocker : MonoBehaviour
    {
        [SerializeField] private EventSystem eventSystem;

        private readonly List<RaycastResult> _results = new List<RaycastResult>(8);
        private PointerEventData _pointer;

        public bool IsOverUi(Vector2 screenPosition)
        {
            if (eventSystem == null)
                return false;
            _pointer ??= new PointerEventData(eventSystem);
            _pointer.position = screenPosition;
            _results.Clear();
            eventSystem.RaycastAll(_pointer, _results);
            return _results.Count > 0;
        }
    }
}
