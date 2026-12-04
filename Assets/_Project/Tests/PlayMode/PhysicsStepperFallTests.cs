using ChaosTower.Core.Physics;
using ChaosTower.Gameplay.Data;
using NUnit.Framework;
using UnityEngine;

namespace ChaosTower.Tests.PlayMode
{
    // Ф1 acceptance: a cube dropped from 3 m lands in 0.65 ± 0.05 s, the same at 30 and 60 FPS.
    public sealed class PhysicsStepperFallTests
    {
        private const float DropHeight = 3f;
        private const float ExpectedSeconds = 0.65f;
        private const float Tolerance = 0.05f;

        private PhysicsConfig _config;
        private GameObject _platform;
        private GameObject _cube;
        private SimulationMode2D _previousMode;
        private Vector2 _previousGravity;

        [SetUp]
        public void SetUp()
        {
            _previousMode = Physics2D.simulationMode;
            _previousGravity = Physics2D.gravity;
            _config = ScriptableObject.CreateInstance<PhysicsConfig>();
            _config.Apply();

            _platform = new GameObject("TestPlatform");
            _platform.transform.position = new Vector3(0f, -0.5f, 0f); // top surface at y = 0
            _platform.AddComponent<BoxCollider2D>().size = new Vector2(6f, 1f);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_cube);
            Object.DestroyImmediate(_platform);
            Object.DestroyImmediate(_config);
            Physics2D.simulationMode = _previousMode;
            Physics2D.gravity = _previousGravity;
        }

        [TestCase(60)]
        [TestCase(30)]
        public void CubeFrom3m_LandsIn065s(int fps)
        {
            float landedAt = DropAndMeasure(1f / fps);
            Assert.That(landedAt, Is.EqualTo(ExpectedSeconds).Within(Tolerance), $"при {fps} FPS");
        }

        [Test]
        public void FallTime_IsIdentical_At30And60Fps()
        {
            float at60 = DropAndMeasure(1f / 60f);
            Object.DestroyImmediate(_cube);
            float at30 = DropAndMeasure(1f / 30f);
            Assert.That(at30, Is.EqualTo(at60).Within(1e-4f));
        }

        private float DropAndMeasure(float frameSeconds)
        {
            _cube = new GameObject("TestCube");
            _cube.transform.position = new Vector3(0f, DropHeight + 0.5f, 0f); // bottom 3 m above the platform
            var body = _cube.AddComponent<Rigidbody2D>();
            var collider = _cube.AddComponent<BoxCollider2D>();
            collider.size = Vector2.one;
            var platformCollider = _platform.GetComponent<BoxCollider2D>();
            Physics2D.SyncTransforms();

            var stepper = new PhysicsStepper(_config.StepSeconds, _config.maxStepsPerFrame, dt => Physics2D.Simulate(dt));
            for (int frame = 0; frame < 200; frame++)
            {
                stepper.Tick(frameSeconds);
                if (body.IsTouching(platformCollider))
                    return stepper.SimulatedSeconds;
            }
            Assert.Fail("Кубик не долетел до платформы за 200 кадров.");
            return 0f;
        }
    }
}
