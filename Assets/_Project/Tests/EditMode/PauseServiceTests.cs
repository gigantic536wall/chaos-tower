using System.Collections.Generic;
using ChaosTower.Core;
using NUnit.Framework;

namespace ChaosTower.Tests.EditMode
{
    public sealed class PauseServiceTests
    {
        [Test]
        public void NewService_IsNotPaused()
        {
            Assert.That(new PauseService().IsPaused, Is.False);
        }

        [Test]
        public void StaysPaused_UntilEveryReasonIsResumed()
        {
            var pause = new PauseService();
            pause.Pause(PauseReason.Ad);
            pause.Pause(PauseReason.TabHidden);

            pause.Resume(PauseReason.Ad);
            Assert.That(pause.IsPaused, Is.True);
            Assert.That(pause.Reasons, Is.EqualTo(PauseReason.TabHidden));

            pause.Resume(PauseReason.TabHidden);
            Assert.That(pause.IsPaused, Is.False);
        }

        [Test]
        public void PausedChanged_FiresOnlyOnTransitions()
        {
            var pause = new PauseService();
            var events = new List<bool>();
            pause.PausedChanged += events.Add;

            pause.Pause(PauseReason.Menu);
            pause.Pause(PauseReason.Ad);
            pause.Pause(PauseReason.Ad);
            pause.Resume(PauseReason.Menu);
            pause.Resume(PauseReason.Ad);
            pause.Resume(PauseReason.Ad);

            Assert.That(events, Is.EqualTo(new[] { true, false }));
        }

        [Test]
        public void ReasonAdded_FiresForEachNewReasonEvenWhenAlreadyPaused()
        {
            var pause = new PauseService();
            var added = new List<PauseReason>();
            pause.ReasonAdded += added.Add;

            pause.Pause(PauseReason.Menu);
            pause.Pause(PauseReason.TabHidden);
            pause.Pause(PauseReason.TabHidden);

            Assert.That(added, Is.EqualTo(new[] { PauseReason.Menu, PauseReason.TabHidden }));
        }

        [Test]
        public void ReasonsChanged_ReportsEveryChangeOfTheSet()
        {
            var pause = new PauseService();
            var sets = new List<PauseReason>();
            pause.ReasonsChanged += sets.Add;

            pause.Pause(PauseReason.Menu);
            pause.Pause(PauseReason.Ad);
            pause.Pause(PauseReason.Ad);
            pause.Resume(PauseReason.Ad);

            Assert.That(sets, Is.EqualTo(new[] { PauseReason.Menu, PauseReason.Menu | PauseReason.Ad, PauseReason.Menu }));
        }
    }
}
