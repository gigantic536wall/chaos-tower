using ChaosTower.Core.Interfaces;

namespace ChaosTower.Core.Ticking
{
    // Ticks registered ITickables phase by phase (input → physics → logic → camera); plain C# so it is testable.
    public sealed class TickScheduler
    {
        private readonly TickList[] _phases =
        {
            new TickList(), new TickList(), new TickList(), new TickList(),
        };

        public int Count
        {
            get
            {
                int count = 0;
                for (int i = 0; i < _phases.Length; i++)
                    count += _phases[i].Count;
                return count;
            }
        }

        public void Register(ITickable tickable, TickPhase phase) => _phases[(int)phase].Add(tickable);

        public void Unregister(ITickable tickable)
        {
            for (int i = 0; i < _phases.Length; i++)
                _phases[i].Remove(tickable);
        }

        public void TickAll(float deltaTime)
        {
            for (int i = 0; i < _phases.Length; i++)
                _phases[i].TickAll(deltaTime);
        }
    }
}
