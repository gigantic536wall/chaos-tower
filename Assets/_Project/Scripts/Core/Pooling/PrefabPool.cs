using System;
using ChaosTower.Core.Logging;
using UnityEngine;
using UnityEngine.Pool;
using Object = UnityEngine.Object;

namespace ChaosTower.Core.Pooling
{
    // Instances of one prefab over UnityEngine.Pool.ObjectPool. Prewarm() creates them before the game is ready;
    // growing later still works but is logged, because Instantiate during play is a frame spike (contract 9).
    public sealed class PrefabPool<T> where T : Component
    {
        private readonly T _prefab;
        private readonly Transform _parent;
        private readonly Action<T> _onCreate;
        private readonly ObjectPool<T> _pool;
        private bool _prewarmed;

        public PrefabPool(T prefab, Transform parent, Action<T> onCreate = null, int maxSize = 256)
        {
            _prefab = prefab != null ? prefab : throw new ArgumentNullException(nameof(prefab));
            _parent = parent;
            _onCreate = onCreate;
            _pool = new ObjectPool<T>(Create, OnGet, OnRelease, OnDestroy, collectionCheck: false, defaultCapacity: 16, maxSize: maxSize);
        }

        public int CreatedCount { get; private set; }
        public int ActiveCount => _pool.CountActive;
        public int InactiveCount => _pool.CountInactive;

        public void Prewarm(int count)
        {
            var buffer = new T[count];
            for (int i = 0; i < count; i++)
                buffer[i] = _pool.Get();
            for (int i = 0; i < count; i++)
                _pool.Release(buffer[i]);
            _prewarmed = true;
        }

        public T Get() => _pool.Get();

        public void Release(T item) => _pool.Release(item);

        private T Create()
        {
            if (_prewarmed)
                GameLog.Warning($"Пул {_prefab.name} вырос до {CreatedCount + 1}: Instantiate во время игры.");
            T item = Object.Instantiate(_prefab, _parent);
            item.name = _prefab.name;
            item.gameObject.SetActive(false);
            CreatedCount++;
            _onCreate?.Invoke(item);
            return item;
        }

        private static void OnGet(T item) => item.gameObject.SetActive(true);

        private void OnRelease(T item)
        {
            item.gameObject.SetActive(false);
            if (item.transform.parent != _parent)
                item.transform.SetParent(_parent, false);
        }

        private static void OnDestroy(T item)
        {
            if (item != null)
                Object.Destroy(item.gameObject);
        }
    }
}
