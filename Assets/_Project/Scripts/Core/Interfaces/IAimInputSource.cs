namespace ChaosTower.Core.Interfaces
{
    // One input device (touch, mouse, keyboard). Adds this frame's requests into the shared frame.
    public interface IAimInputSource
    {
        void Read(float deltaTime, ref AimInputFrame frame);
    }
}
