using System;
using System.Collections.Generic;
using ChaosTower.Core.Interfaces;
using ChaosTower.Core.Ticking;
using NUnit.Framework;

namespace ChaosTower.Tests.EditMode
{
    public sealed class TickSchedulerTests
    {
        private sealed class Recorder : ITickable
        {
            private readonly string _name;
            private readonly List<string> _log;

            public Recorder(string name, List<string> log)
            {
                _name = name;
                _log = log;
            }

            public Action OnTick;

            public void Tick(float deltaTime)
            {
                _log.Add(_name);
                OnTick?.Invoke();
            }
        }

        [Test]
        public void Phases_TickInOrder_RegardlessOfRegistrationOrder()
        {
            var log = new List<string>();
            var scheduler = new TickScheduler();
            scheduler.Register(new Recorder("camera", log), TickPhase.Camera);
            scheduler.Register(new Recorder("logic", log), TickPhase.Logic);
            scheduler.Register(new Recorder("physics", log), TickPhase.Physics);
            scheduler.Register(new Recorder("input", log), TickPhase.Input);

            scheduler.TickAll(0.016f);

            Assert.That(log, Is.EqualTo(new[] { "input", "physics", "logic", "camera" }));
        }

        [Test]
        public void RemovalDuringTick_TakesEffectImmediately()
        {
            var log = new List<string>();
            var scheduler = new TickScheduler();
            var first = new Recorder("first", log);
            var second = new Recorder("second", log);
            first.OnTick = () => scheduler.Unregister(second);
            scheduler.Register(first, TickPhase.Logic);
            scheduler.Register(second, TickPhase.Logic);

            scheduler.TickAll(0.016f);
            scheduler.TickAll(0.016f);

            Assert.That(log, Is.EqualTo(new[] { "first", "first" }));
            Assert.That(scheduler.Count, Is.EqualTo(1));
        }

        [Test]
        public void AdditionDuringTick_StartsNextFrame()
        {
            var log = new List<string>();
            var scheduler = new TickScheduler();
            var first = new Recorder("first", log);
            var added = new Recorder("added", log);
            first.OnTick = () => scheduler.Register(added, TickPhase.Logic);
            scheduler.Register(first, TickPhase.Logic);

            scheduler.TickAll(0.016f);
            Assert.That(log, Is.EqualTo(new[] { "first" }));

            scheduler.TickAll(0.016f);
            Assert.That(log, Is.EqualTo(new[] { "first", "first", "added" }));
        }

        [Test]
        public void SameTickable_IsRegisteredOnce()
        {
            var log = new List<string>();
            var scheduler = new TickScheduler();
            var recorder = new Recorder("r", log);
            scheduler.Register(recorder, TickPhase.Logic);
            scheduler.Register(recorder, TickPhase.Logic);

            scheduler.TickAll(0.016f);

            Assert.That(log.Count, Is.EqualTo(1));
        }
    }
}
