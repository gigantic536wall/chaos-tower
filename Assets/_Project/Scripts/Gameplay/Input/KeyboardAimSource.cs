using ChaosTower.Core.Interfaces;
using UnityEngine.InputSystem;

namespace ChaosTower.Gameplay.Input
{
    // A / D and arrows move, Q / E rotate, Space drops, 1 / 2 pick a card. Input System keys are physical
    // positions, so the controls also work with a Russian layout.
    public sealed class KeyboardAimSource : IAimInputSource
    {
        private readonly float _speed;

        public KeyboardAimSource(float speed)
        {
            _speed = speed;
        }

        public void Read(float deltaTime, ref AimInputFrame frame)
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
                return;

            float axis = (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed ? 1f : 0f)
                         - (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed ? 1f : 0f);
            frame.DeltaX += axis * _speed * deltaTime;

            if (keyboard.qKey.wasPressedThisFrame)
                frame.Rotate += 1;
            if (keyboard.eKey.wasPressedThisFrame)
                frame.Rotate -= 1;
            if (keyboard.spaceKey.wasPressedThisFrame)
                frame.Drop = true;
            if (keyboard.digit1Key.wasPressedThisFrame || keyboard.numpad1Key.wasPressedThisFrame)
                frame.SelectCard = 0;
            if (keyboard.digit2Key.wasPressedThisFrame || keyboard.numpad2Key.wasPressedThisFrame)
                frame.SelectCard = 1;
        }
    }
}
