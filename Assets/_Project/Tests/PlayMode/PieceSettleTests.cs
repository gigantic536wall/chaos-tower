using System.Collections.Generic;
using ChaosTower.Core.Physics;
using ChaosTower.Gameplay.Data;
using ChaosTower.Gameplay.Pieces;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace ChaosTower.Tests.PlayMode
{
    // Ф2 acceptance: every MVP piece dropped from 3 m onto the platform settles in under 2 s after the first contact
    // and stays on the platform.
    public sealed class PieceSettleTests
    {
        private const string GameConfigPath = "Assets/_Project/Data/Config/GameConfig.asset";
        private const float MaxSettleSeconds = 2f;

        private GameConfig _config;
        private GameObject _platform;
        private SimulationMode2D _previousMode;
        private Vector2 _previousGravity;

        public static IEnumerable<string> PieceIds()
        {
            var config = AssetDatabase.LoadAssetAtPath<GameConfig>(GameConfigPath);
            foreach (PieceData data in config.pieceSet.pieces)
                yield return data.id;
        }

        [SetUp]
        public void SetUp()
        {
            _previousMode = Physics2D.simulationMode;
            _previousGravity = Physics2D.gravity;
            _config = AssetDatabase.LoadAssetAtPath<GameConfig>(GameConfigPath);
            _config.physics.Apply();

            _platform = new GameObject("TestPlatform") { layer = LayerMask.NameToLayer("Platform") };
            _platform.transform.position = new Vector3(0f, -0.5f, 0f);
            _platform.AddComponent<BoxCollider2D>().size = new Vector2(_config.run.platformWidth, 1f);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_platform);
            Physics2D.simulationMode = _previousMode;
            Physics2D.gravity = _previousGravity;
        }

        [TestCaseSource(nameof(PieceIds))]
        public void Piece_SettlesOnPlatform_Within2s(string id)
        {
            PieceData data = System.Array.Find(_config.pieceSet.pieces, p => p.id == id);
            PhysicsMaterial2D material = data.material.CreatePhysicsMaterial();
            Piece piece = Object.Instantiate(data.prefab);
            try
            {
                piece.Bind(data, material);
                piece.gameObject.SetActive(true);
                var start = new Vector2(0f, _config.run.dropHeight + piece.BottomOffset(0));
                piece.BeginAiming(start, 0f);
                piece.Drop(start, 0f);
                Physics2D.SyncTransforms();

                PhysicsConfig physics = _config.physics;
                var stepper = new PhysicsStepper(physics.StepSeconds, physics.maxStepsPerFrame, dt => Physics2D.Simulate(dt));
                float touchedAt = -1f, stillFor = 0f;
                for (int step = 0; step < 600; step++)
                {
                    stepper.Tick(physics.StepSeconds);
                    if (piece.HasTouched && touchedAt < 0f)
                        touchedAt = stepper.SimulatedSeconds;
                    if (touchedAt < 0f)
                        continue;

                    bool still = piece.Body.linearVelocity.magnitude < physics.settleSpeed
                                 && Mathf.Abs(piece.Body.angularVelocity) < physics.settleAngularDeg;
                    stillFor = still ? stillFor + physics.StepSeconds : 0f;
                    if (stillFor >= physics.settleTime)
                    {
                        float settleSeconds = stepper.SimulatedSeconds - touchedAt;
                        Assert.That(settleSeconds, Is.LessThan(MaxSettleSeconds), $"{id}: успокоилась за {settleSeconds:0.00} с");
                        Assert.That(piece.Body.position.y, Is.GreaterThan(0f), $"{id}: упала с платформы");
                        return;
                    }
                }
                Assert.Fail($"{id}: не успокоилась за 10 с (коснулась: {touchedAt >= 0f}).");
            }
            finally
            {
                Object.DestroyImmediate(piece.gameObject);
                Object.DestroyImmediate(material);
            }
        }
    }
}
