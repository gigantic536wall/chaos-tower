using ChaosTower.Gameplay.Data;
using ChaosTower.Gameplay.Pieces;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace ChaosTower.Tests.EditMode
{
    public sealed class PiecePoolTests
    {
        private GameObject _prefabA;
        private GameObject _prefabB;
        private GameObject _root;
        private MaterialData _material;
        private PieceData _dataA;
        private PieceData _dataB;
        private PieceSet _set;

        [SetUp]
        public void SetUp()
        {
            _material = ScriptableObject.CreateInstance<MaterialData>();
            _material.friction = 0.42f;
            _prefabA = CreatePiecePrefab("A");
            _prefabB = CreatePiecePrefab("B");
            _dataA = CreateData("a", _prefabA);
            _dataB = CreateData("b", _prefabB);
            _set = ScriptableObject.CreateInstance<PieceSet>();
            _set.pieces = new[] { _dataA, _dataB };
            _root = new GameObject("PoolRoot");
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_root);
            Object.DestroyImmediate(_prefabA);
            Object.DestroyImmediate(_prefabB);
            Object.DestroyImmediate(_dataA);
            Object.DestroyImmediate(_dataB);
            Object.DestroyImmediate(_set);
            Object.DestroyImmediate(_material);
        }

        [Test]
        public void Prewarm_CreatesEveryPieceType()
        {
            var pool = new PiecePool(_set, _root.transform);
            pool.Prewarm(3);
            Assert.That(pool.CreatedCount, Is.EqualTo(6));
            Assert.That(_root.transform.childCount, Is.EqualTo(6));
        }

        [Test]
        public void Get_ReturnsBoundPieceOfThatType_WithMaterial()
        {
            var pool = new PiecePool(_set, _root.transform);
            pool.Prewarm(1);

            Piece piece = pool.Get(_dataB);
            Assert.That(piece.Data, Is.SameAs(_dataB));
            Assert.That(piece.State, Is.EqualTo(PieceState.Pooled));
            Assert.That(piece.GetComponent<BoxCollider2D>().sharedMaterial.friction, Is.EqualTo(0.42f).Within(1e-5f));
            Assert.That(pool.CreatedCount, Is.EqualTo(2), "прогретый экземпляр, без создания");
        }

        [Test]
        public void SameMaterial_IsShared()
        {
            var pool = new PiecePool(_set, _root.transform);
            pool.Prewarm(1);
            PhysicsMaterial2D a = pool.Get(_dataA).GetComponent<BoxCollider2D>().sharedMaterial;
            PhysicsMaterial2D b = pool.Get(_dataB).GetComponent<BoxCollider2D>().sharedMaterial;
            Assert.That(a, Is.SameAs(b));
        }

        [Test]
        public void Release_ResetsDroppedPiece()
        {
            var pool = new PiecePool(_set, _root.transform);
            pool.Prewarm(1);
            Piece piece = pool.Get(_dataA);
            piece.BeginAiming(Vector2.up, 90f);
            piece.Drop(Vector2.up, 90f);
            Assert.That(piece.Body.simulated, Is.True);

            pool.Release(piece);
            Assert.That(piece.State, Is.EqualTo(PieceState.Pooled));
            Assert.That(piece.Body.simulated, Is.False);
            Assert.That(piece.gameObject.activeSelf, Is.False);
            Assert.That(pool.Get(_dataA), Is.SameAs(piece));
        }

        private PieceData CreateData(string id, GameObject prefab)
        {
            var data = ScriptableObject.CreateInstance<PieceData>();
            data.id = id;
            data.prefab = prefab.GetComponent<Piece>();
            data.material = _material;
            return data;
        }

        private static GameObject CreatePiecePrefab(string name)
        {
            var go = new GameObject(name);
            var body = go.AddComponent<Rigidbody2D>();
            var collider = go.AddComponent<BoxCollider2D>();
            var piece = go.AddComponent<Piece>();
            var so = new SerializedObject(piece);
            so.FindProperty("body").objectReferenceValue = body;
            so.FindProperty("colliders").arraySize = 1;
            so.FindProperty("colliders").GetArrayElementAtIndex(0).objectReferenceValue = collider;
            so.ApplyModifiedPropertiesWithoutUndo();
            return go;
        }
    }
}
