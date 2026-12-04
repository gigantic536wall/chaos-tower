using ChaosTower.Core.Interfaces;
using ChaosTower.Gameplay.Input;
using NUnit.Framework;

namespace ChaosTower.Tests.EditMode
{
    public sealed class AimInputAggregatorTests
    {
        private sealed class FakeSource : IAimInputSource
        {
            public AimInputFrame Next = AimInputFrame.Empty;

            public void Read(float deltaTime, ref AimInputFrame frame)
            {
                if (Next.HasTargetX)
                {
                    frame.HasTargetX = true;
                    frame.TargetX = Next.TargetX;
                }
                frame.DeltaX += Next.DeltaX;
                frame.Rotate += Next.Rotate;
                frame.Drop |= Next.Drop;
                if (Next.SelectCard >= 0)
                    frame.SelectCard = Next.SelectCard;
                Next = AimInputFrame.Empty;
            }
        }

        private AimInputAggregator _aggregator;
        private FakeSource _touch;
        private FakeSource _keyboard;

        [SetUp]
        public void SetUp()
        {
            _aggregator = new AimInputAggregator();
            _touch = new FakeSource();
            _keyboard = new FakeSource();
            _aggregator.Add(_touch);
            _aggregator.Add(_keyboard);
            _aggregator.SetLimits(-2.5f, 2.5f);
        }

        [Test]
        public void RelativeMovement_Accumulates()
        {
            _touch.Next.DeltaX = 0.5f;
            _aggregator.Tick(0.016f);
            _touch.Next.DeltaX = 0.25f;
            _keyboard.Next.DeltaX = 0.25f;
            _aggregator.Tick(0.016f);

            Assert.That(_aggregator.AimX, Is.EqualTo(1f).Within(1e-5f));
        }

        [Test]
        public void AbsoluteTarget_ThenRelativeMovement()
        {
            _touch.Next.HasTargetX = true;
            _touch.Next.TargetX = -1f;
            _keyboard.Next.DeltaX = 0.5f;
            _aggregator.Tick(0.016f);

            Assert.That(_aggregator.AimX, Is.EqualTo(-0.5f).Within(1e-5f));
        }

        [Test]
        public void Aim_IsClampedToLimits()
        {
            _touch.Next.DeltaX = 10f;
            _aggregator.Tick(0.016f);
            Assert.That(_aggregator.AimX, Is.EqualTo(2.5f));

            _touch.Next.HasTargetX = true;
            _touch.Next.TargetX = -100f;
            _aggregator.Tick(0.016f);
            Assert.That(_aggregator.AimX, Is.EqualTo(-2.5f));
        }

        [Test]
        public void NarrowerLimits_ClampCurrentAim()
        {
            _touch.Next.DeltaX = 2f;
            _aggregator.Tick(0.016f);
            _aggregator.SetLimits(1f, -1f); // order does not matter
            Assert.That(_aggregator.AimX, Is.EqualTo(1f));
        }

        [Test]
        public void Rotation_WrapsInQuarterTurnsBothWays()
        {
            _keyboard.Next.Rotate = -1;
            _aggregator.Tick(0.016f);
            Assert.That(_aggregator.QuarterTurns, Is.EqualTo(3));
            Assert.That(_aggregator.RotateThisFrame, Is.EqualTo(-1));

            _keyboard.Next.Rotate = 1;
            _touch.Next.Rotate = 1;
            _aggregator.Tick(0.016f);
            Assert.That(_aggregator.QuarterTurns, Is.EqualTo(1));

            _keyboard.Next.Rotate = 4;
            _aggregator.Tick(0.016f);
            Assert.That(_aggregator.QuarterTurns, Is.EqualTo(1));
        }

        [Test]
        public void Requests_LastExactlyOneFrame()
        {
            _touch.Next.Drop = true;
            _keyboard.Next.SelectCard = 1;
            _keyboard.Next.Rotate = 1;
            _aggregator.Tick(0.016f);
            Assert.That(_aggregator.DropRequested, Is.True);
            Assert.That(_aggregator.CardRequested, Is.EqualTo(1));

            _aggregator.Tick(0.016f);
            Assert.That(_aggregator.DropRequested, Is.False);
            Assert.That(_aggregator.CardRequested, Is.EqualTo(-1));
            Assert.That(_aggregator.RotateThisFrame, Is.EqualTo(0));
        }

        [Test]
        public void Disabled_DiscardsInput()
        {
            _aggregator.Enabled = false;
            _touch.Next.DeltaX = 1f;
            _touch.Next.Drop = true;
            _keyboard.Next.Rotate = 1;
            _aggregator.Tick(0.016f);

            Assert.That(_aggregator.AimX, Is.EqualTo(0f));
            Assert.That(_aggregator.DropRequested, Is.False);
            Assert.That(_aggregator.QuarterTurns, Is.EqualTo(0));

            _aggregator.Enabled = true;
            _aggregator.Tick(0.016f);
            Assert.That(_aggregator.DropRequested, Is.False, "старый запрос не всплывает после включения");
        }

        [Test]
        public void SwitchedOn_IgnoresADropForAMoment()
        {
            _aggregator.Enabled = false;
            _aggregator.Enabled = true;
            _touch.Next.Drop = true; // the same tap that pressed «Играть»
            _aggregator.Tick(0.016f);

            Assert.That(_aggregator.DropRequested, Is.False);
        }

        [Test]
        public void SetAim_PlacesNewPiece()
        {
            _aggregator.SetAim(10f, -1);
            Assert.That(_aggregator.AimX, Is.EqualTo(2.5f));
            Assert.That(_aggregator.QuarterTurns, Is.EqualTo(3));
        }
    }
}
