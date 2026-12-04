using System;
using System.Collections.Generic;
using ChaosTower.Core.Interfaces;

namespace ChaosTower.Core.Ticking
{
    // Allocation-free list of ITickables that is safe to change from inside Tick:
    // additions start next frame, removals take effect immediately (the slot is skipped, compacted after the pass).
    public sealed class TickList
    {
        private static readonly Predicate<ITickable> IsNull = t => t == null;

        private readonly List<ITickable> _items = new List<ITickable>(32);
        private readonly List<ITickable> _pending = new List<ITickable>(8);
        private bool _ticking;
        private bool _hasHoles;

        public int Count => _items.Count + _pending.Count;

        public void Add(ITickable tickable)
        {
            if (tickable == null || _items.Contains(tickable) || _pending.Contains(tickable))
                return;
            if (_ticking)
                _pending.Add(tickable);
            else
                _items.Add(tickable);
        }

        public void Remove(ITickable tickable)
        {
            int index = _items.IndexOf(tickable);
            if (index < 0)
            {
                _pending.Remove(tickable);
                return;
            }
            if (_ticking)
            {
                _items[index] = null;
                _hasHoles = true;
            }
            else
            {
                _items.RemoveAt(index);
            }
        }

        public void TickAll(float deltaTime)
        {
            _ticking = true;
            try
            {
                for (int i = 0; i < _items.Count; i++)
                    _items[i]?.Tick(deltaTime);
            }
            finally
            {
                _ticking = false;
            }

            if (_hasHoles)
            {
                _items.RemoveAll(IsNull);
                _hasHoles = false;
            }
            if (_pending.Count > 0)
            {
                _items.AddRange(_pending);
                _pending.Clear();
            }
        }
    }
}
