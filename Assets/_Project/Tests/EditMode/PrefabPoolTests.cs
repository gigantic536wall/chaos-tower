using ChaosTower.Core.Pooling;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace ChaosTower.Tests.EditMode
{
    public sealed class PrefabPoolTests
    {
        private GameObject _prefab;
        private GameObject _parent;

        [SetUp]
        public void SetUp()
        {
            _prefab = new GameObject("PooledThing");
            _prefab.AddComponent<BoxCollider2D>();
            _parent = new GameObject("PoolParent");
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_parent);
            Object.DestroyImmediate(_prefab);
        }

        [Test]
        public void Prewarm_CreatesInactiveInstances()
        {
            var pool = new PrefabPool<BoxCollider2D>(_prefab.GetComponent<BoxCollider2D>(), _parent.transform);
            pool.Prewarm(5);

            Assert.That(pool.CreatedCount, Is.EqualTo(5));
            Assert.That(pool.InactiveCount, Is.EqualTo(5));
            Assert.That(_parent.transform.childCount, Is.EqualTo(5));
            foreach (Transform child in _parent.transform)
                Assert.That(child.gameObject.activeSelf, Is.False);
        }

        [Test]
        public void Get_ReusesPrewarmedInstances_WithoutCreating()
        {
            var pool = new PrefabPool<BoxCollider2D>(_prefab.GetComponent<BoxCollider2D>(), _parent.transform);
            pool.Prewarm(3);

            BoxCollider2D a = pool.Get();
            BoxCollider2D b = pool.Get();
            Assert.That(a.gameObject.activeSelf, Is.True);
            Assert.That(pool.CreatedCount, Is.EqualTo(3));
            Assert.That(pool.ActiveCount, Is.EqualTo(2));

            pool.Release(a);
            Assert.That(a.gameObject.activeSelf, Is.False);
            Assert.That(pool.Get(), Is.SameAs(a), "освобождённый экземпляр выдаётся снова");
            pool.Release(b);
        }

        [Test]
        public void GrowingAfterPrewarm_IsLogged()
        {
            var pool = new PrefabPool<BoxCollider2D>(_prefab.GetComponent<BoxCollider2D>(), _parent.transform);
            pool.Prewarm(1);
            pool.Get();

            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("вырос"));
            pool.Get();
            Assert.That(pool.CreatedCount, Is.EqualTo(2));
        }

        [Test]
        public void OnCreate_RunsOncePerInstance()
        {
            int created = 0;
            var pool = new PrefabPool<BoxCollider2D>(_prefab.GetComponent<BoxCollider2D>(), _parent.transform, _ => created++);
            pool.Prewarm(4);
            pool.Release(pool.Get());
            Assert.That(created, Is.EqualTo(4));
        }

        [Test]
        public void Release_ReturnsInstanceToPoolParent()
        {
            var pool = new PrefabPool<BoxCollider2D>(_prefab.GetComponent<BoxCollider2D>(), _parent.transform);
            pool.Prewarm(1);
            BoxCollider2D item = pool.Get();
            var other = new GameObject("Other");
            item.transform.SetParent(other.transform);

            pool.Release(item);
            Assert.That(item.transform.parent, Is.SameAs(_parent.transform));
            Object.DestroyImmediate(other);
        }
    }
}
