using System.Collections.Generic;
using ChaosTower.Core.Physics;
using NUnit.Framework;

namespace ChaosTower.Tests.EditMode
{
    public sealed class PhysicsStepperTests
    {
        private const float Step = 1f / 60f;

        private List<string> _log;
        private int _simulated;

        private PhysicsStepper Create(int maxSteps = 4)
        {
            _log = new List<string>();
            _simulated = 0;
            var stepper = new PhysicsStepper(Step, maxSteps, dt =>
            {
                _simulated++;
                _log.Add("simulate");
            });
            stepper.BeforeStep += _ => _log.Add("before");
            return stepper;
        }

        [Test]
        public void At60Fps_OneStepPerFrame()
        {
            PhysicsStepper stepper = Create();
            for (int i = 0; i < 600; i++)
            {
                stepper.Tick(1f / 60f);
                Assert.That(stepper.StepsLastFrame, Is.EqualTo(1), "кадр " + i);
            }
        }

        [Test]
        public void At30Fps_TwoStepsPerFrame()
        {
            PhysicsStepper stepper = Create();
            for (int i = 0; i < 300; i++)
            {
                stepper.Tick(1f / 30f);
                Assert.That(stepper.StepsLastFrame, Is.EqualTo(2), "кадр " + i);
            }
        }

        [Test]
        public void SameSimulatedTime_At30And60Fps()
        {
            PhysicsStepper at60 = Create();
            for (int i = 0; i < 120; i++)
                at60.Tick(1f / 60f);
            PhysicsStepper at30 = Create();
            for (int i = 0; i < 60; i++)
                at30.Tick(1f / 30f);

            Assert.That(at30.TotalSteps, Is.EqualTo(at60.TotalSteps));
            Assert.That(at60.SimulatedSeconds, Is.EqualTo(2f).Within(1e-4f));
        }

        [Test]
        public void At120Fps_StepsEveryOtherFrame()
        {
            PhysicsStepper stepper = Create();
            for (int i = 0; i < 240; i++)
                stepper.Tick(1f / 120f);
            Assert.That(stepper.TotalSteps, Is.EqualTo(120));
        }

        [Test]
        public void SlowFrame_IsCappedAndExcessDropped()
        {
            PhysicsStepper stepper = Create(maxSteps: 4);

            stepper.Tick(0.25f); // 15 steps worth
            Assert.That(stepper.StepsLastFrame, Is.EqualTo(4));

            stepper.Tick(0f);
            Assert.That(stepper.StepsLastFrame, Is.EqualTo(0), "лишнее время отброшено, а не догоняется");
        }

        [Test]
        public void ZeroDelta_TakesNoSteps()
        {
            PhysicsStepper stepper = Create();
            stepper.Tick(0f);
            Assert.That(_simulated, Is.EqualTo(0));
        }

        [Test]
        public void HalfTimeScale_HalvesTheSteps()
        {
            PhysicsStepper stepper = Create();
            stepper.TimeScale = 0.5f;
            for (int i = 0; i < 120; i++)
                stepper.Tick(1f / 60f);
            Assert.That(stepper.TotalSteps, Is.EqualTo(60));
        }

        [Test]
        public void TimeScale_IsClampedToZeroOne()
        {
            PhysicsStepper stepper = Create();
            stepper.TimeScale = 3f;
            Assert.That(stepper.TimeScale, Is.EqualTo(1f));
            stepper.TimeScale = -1f;
            Assert.That(stepper.TimeScale, Is.EqualTo(0f));
        }

        [Test]
        public void BeforeStep_RunsBeforeEverySimulate()
        {
            PhysicsStepper stepper = Create();
            stepper.Tick(1f / 30f);
            Assert.That(_log, Is.EqualTo(new[] { "before", "simulate", "before", "simulate" }));
        }

        [Test]
        public void ResetAccumulator_DropsPartialStep()
        {
            PhysicsStepper stepper = Create();
            stepper.Tick(Step * 0.9f);
            stepper.ResetAccumulator();
            stepper.Tick(Step * 0.5f);
            Assert.That(stepper.TotalSteps, Is.EqualTo(0));
        }
    }
}
