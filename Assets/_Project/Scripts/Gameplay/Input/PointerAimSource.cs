using System;
using ChaosTower.Core.Interfaces;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ChaosTower.Gameplay.Input
{
    // Finger and mouse. Touch: relative drag (finger movement = piece movement, so the finger never covers the piece),
    // lifting the finger drops; only the primary touch counts. Mouse: the piece follows the cursor X, a left click
    // drops, wheel or right button rotates. A press that starts over UI (isOverUi) is ignored until released.
    public sealed class PointerAimSource : IAimInputSource
    {
        private readonly Camera _camera;
        private readonly float _touchSensitivity;
        private readonly float _mouseIgnoreAfterTouch;
        private const float PauseGap = 0.25f;

        private readonly Func<Vector2, bool> _isOverUi;

        private bool _touchInGame;
        private bool _mouseInGame;
        private float _lastTouchTime = float.NegativeInfinity;
        private Vector2 _lastMousePosition = new Vector2(float.NaN, float.NaN);
        private float _lastRead = float.NegativeInfinity;
        private float _dropBlockedUntil = float.NegativeInfinity;

        public PointerAimSource(Camera camera, float touchSensitivity, float mouseIgnoreAfterTouch, Func<Vector2, bool> isOverUi = null)
        {
            _camera = camera;
            _touchSensitivity = touchSensitivity;
            _mouseIgnoreAfterTouch = mouseIgnoreAfterTouch;
            _isOverUi = isOverUi;
        }

        public void Read(float deltaTime, ref AimInputFrame frame)
        {
            if (_camera == null)
                return;
            // Not read for a while (paused, a menu was open): the press that closed it was a press on the UI, even when
            // its release comes in this frame after the screen is gone — no drop for a moment.
            float now = Time.unscaledTime;
            if (now - _lastRead > PauseGap)
            {
                _touchInGame = _mouseInGame = false;
                _dropBlockedUntil = now + AimInputAggregator.DropGuardSeconds;
            }
            _lastRead = now;
            bool wasDrop = frame.Drop;
            ReadTouch(ref frame);
            if (Time.unscaledTime - _lastTouchTime >= _mouseIgnoreAfterTouch)
                ReadMouse(ref frame);
            if (now < _dropBlockedUntil)
                frame.Drop = wasDrop;
        }

        private void ReadTouch(ref AimInputFrame frame)
        {
            Touchscreen touchscreen = Touchscreen.current;
            if (touchscreen == null)
                return;

            var touch = touchscreen.primaryTouch;
            bool pressed = touch.press.isPressed;
            if (pressed || touch.press.wasReleasedThisFrame)
                _lastTouchTime = Time.unscaledTime;

            if (touch.press.wasPressedThisFrame)
                _touchInGame = !IsOverUi(touch.startPosition.ReadValue()); // where the finger came down, even on a quick tap

            if (!_touchInGame)
                return;

            if (pressed && !touch.press.wasPressedThisFrame)
                frame.DeltaX += touch.delta.ReadValue().x * WorldPerPixel() * _touchSensitivity;

            if (touch.press.wasReleasedThisFrame)
            {
                frame.Drop = !IsOverUi(touch.position.ReadValue()); // lifted over a button: not a drop
                _touchInGame = false;
            }
        }

        private void ReadMouse(ref AimInputFrame frame)
        {
            Mouse mouse = Mouse.current;
            if (mouse == null)
                return;

            Vector2 position = mouse.position.ReadValue();
            bool overUi = IsOverUi(position);

            // Follow the cursor only when it moves, so the keyboard can still move the aim with a resting mouse.
            if (position != _lastMousePosition && !overUi && IsInsideScreen(position))
            {
                frame.HasTargetX = true;
                frame.TargetX = _camera.ScreenToWorldPoint(new Vector3(position.x, position.y, 0f)).x;
            }
            _lastMousePosition = position;

            if (mouse.leftButton.wasPressedThisFrame)
                _mouseInGame = !overUi;
            if (mouse.leftButton.wasReleasedThisFrame && _mouseInGame)
            {
                frame.Drop = !overUi; // released over a button: not a drop
                _mouseInGame = false;
            }

            if (overUi)
                return;
            float scroll = mouse.scroll.ReadValue().y;
            if (scroll > 0f)
                frame.Rotate += 1;
            else if (scroll < 0f)
                frame.Rotate -= 1;
            if (mouse.rightButton.wasPressedThisFrame)
                frame.Rotate -= 1;
        }

        private float WorldPerPixel() => 2f * _camera.orthographicSize / Mathf.Max(1, _camera.pixelHeight);

        private bool IsOverUi(Vector2 screenPosition) => _isOverUi != null && _isOverUi(screenPosition);

        private bool IsInsideScreen(Vector2 p) => p.x >= 0f && p.y >= 0f && p.x <= _camera.pixelWidth && p.y <= _camera.pixelHeight;
    }
}
