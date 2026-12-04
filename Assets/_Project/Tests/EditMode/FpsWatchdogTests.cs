using ChaosTower.Gameplay.Data;
using ChaosTower.Gameplay.Quality;
using NUnit.Framework;
using UnityEngine;

namespace ChaosTower.Tests.EditMode
{
    public sealed class FpsWatchdogTests
    {
        private QualityConfig _config;
        private FpsWatchdog _watchdog;

        [SetUp]
        public void SetUp()
        {
            _config = ScriptableObject.CreateInstance<QualityConfig>();
            _watchdog = new FpsWatchdog(_config);
            Run(1f / 60f, _config.warmupSeconds);
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_config);

        [Test]
        public void SlowForFiveSeconds_ReportsOnce()
        {
            Assert.That(Run(1f / 20f, _config.lowFpsSeconds - 1.5f), Is.Zero, "раньше 5 с");
            Assert.That(Run(1f / 20f, 2.5f), Is.EqualTo(1));
            Assert.That(Run(1f / 20f, _config.lowFpsSeconds - 1.5f), Is.Zero, "счёт начат заново");
        }

        [Test]
        public void AFastSecond_ResetsTheCount()
        {
            Run(1f / 20f, _config.lowFpsSeconds - 1.5f);
            Run(1f / 60f, 1.5f);
            Assert.That(Run(1f / 20f, _config.lowFpsSeconds - 1.5f), Is.Zero);
        }

        [Test]
        public void WarmUpAndLongFrames_AreIgnored()
        {
            var fresh = new FpsWatchdog(_config);
            int reports = 0;
            for (float t = 0f; t < _config.warmupSeconds; t += 0.1f)
                reports += fresh.AddFrame(0.1f) ? 1 : 0;
            for (int i = 0; i < 20; i++)
                reports += fresh.AddFrame(_config.maxFrameSeconds + 1f) ? 1 : 0;
            Assert.That(reports, Is.Zero);
        }

        private int Run(float frame, float seconds)
        {
            int reports = 0;
            for (float t = 0f; t < seconds; t += frame)
                reports += _watchdog.AddFrame(frame) ? 1 : 0;
            return reports;
        }
    }
}
