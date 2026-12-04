namespace ChaosTower.Core.Interfaces
{
    // Per-frame logic driven by TickRunner instead of MonoBehaviour.Update (stops while the game is paused).
    public interface ITickable
    {
        void Tick(float deltaTime);
    }
}
