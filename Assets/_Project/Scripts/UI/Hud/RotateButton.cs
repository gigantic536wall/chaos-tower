using ChaosTower.Core.Interfaces;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ChaosTower.UI.Hud
{
    // Round button that turns the piece in hand 90° clockwise. It is an aim input source: presses are queued here and
    // handed over in the next input phase, so the aim logic does not know about UI.
    public sealed class RotateButton : MonoBehaviour, IAimInputSource, IPointerDownHandler
    {
        private int _pending;

        public void OnPointerDown(PointerEventData eventData) => _pending++;

        public void Read(float deltaTime, ref AimInputFrame frame)
        {
            frame.Rotate -= _pending;
            _pending = 0;
        }
    }
}
