using System.Collections.Generic;
using ChaosTower.Gameplay.Records;
using ChaosTower.Gameplay.Save;
using NUnit.Framework;

namespace ChaosTower.Tests.EditMode
{
    public sealed class RecordServiceTests
    {
        [Test]
        public void FirstRun_RaisesBest_WithoutNewRecordEvent()
        {
            var records = new RecordService(new GameProgress());
            int events = 0;
            records.NewRecord += _ => events++;
            records.StartRun();

            records.Submit(500);
            Assert.That(records.BestHeightCm, Is.EqualTo(500));
            Assert.That(events, Is.EqualTo(0), "в первом забеге нечего побивать");
        }

        [Test]
        public void BeatingTheRecord_FiresOncePerRun()
        {
            var records = new RecordService(new GameProgress { bestHeightCm = 1000 });
            var events = new List<int>();
            records.NewRecord += events.Add;
            records.StartRun();

            records.Submit(900);
            records.Submit(1001);
            records.Submit(1200);
            Assert.That(events, Is.EqualTo(new[] { 1001 }));
            Assert.That(records.BestHeightCm, Is.EqualTo(1200));
            Assert.That(records.RunStartBestCm, Is.EqualTo(1000));

            records.StartRun();
            records.Submit(1300);
            Assert.That(events, Is.EqualTo(new[] { 1001, 1300 }), "новый забег — новый рекорд");
        }

        [Test]
        public void Best_NeverDecreases()
        {
            var records = new RecordService(new GameProgress { bestHeightCm = 2000 });
            records.StartRun();
            records.Submit(100);
            Assert.That(records.BestHeightCm, Is.EqualTo(2000));
        }
    }
}
