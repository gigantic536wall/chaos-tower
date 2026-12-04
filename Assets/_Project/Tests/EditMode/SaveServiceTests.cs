using System.Collections.Generic;
using ChaosTower.Gameplay.Save;
using NUnit.Framework;
using UnityEngine;

namespace ChaosTower.Tests.EditMode
{
    public sealed class SaveServiceTests
    {
        private MemoryStorage _main;
        private MemoryStorage _backup;
        private MemoryStorage _cloud;
        private SaveService _save;

        [SetUp]
        public void SetUp()
        {
            _main = new MemoryStorage();
            _backup = new MemoryStorage();
            _cloud = new MemoryStorage();
            _save = new SaveService(_main, _backup, _cloud, new SaveMigrator(new List<ISaveMigration>()),
                new SaveSanitizer(), () => 1000L);
        }

        [Test]
        public void NothingStored_LoadsNullForANewGame()
        {
            GameProgress loaded = new GameProgress();
            _save.Load(p => loaded = p);

            Assert.That(loaded, Is.Null);
        }

        [Test]
        public void DamagedMain_FallsBackToTheBackup()
        {
            _main.Data = "{broken";
            _backup.Data = Wrap(new GameProgress { coins = 77, totalCoinsEarned = 77 });

            GameProgress loaded = Load();

            Assert.That(loaded.coins, Is.EqualTo(77));
        }

        [Test]
        public void LocalAndCloud_AreMergedAndWrittenBack()
        {
            var guest = new GameProgress { coins = 10, totalCoinsEarned = 10, bestHeightCm = 4000 };
            var account = new GameProgress { coins = 500, totalCoinsEarned = 2000, bestHeightCm = 1500 };
            account.ownedSkins.Add("candy");
            _main.Data = Wrap(guest);
            _cloud.Data = Wrap(account);

            GameProgress loaded = Load();
            _save.Attach(loaded);

            Assert.That(loaded.coins, Is.EqualTo(500));
            Assert.That(loaded.bestHeightCm, Is.EqualTo(4000));
            Assert.That(loaded.ownedSkins, Does.Contain("candy"));
            Assert.That(_main.Writes, Is.EqualTo(1), "Объединённая копия сразу записана локально");
            Assert.That(_cloud.Writes, Is.EqualTo(1), "…и в облако");
        }

        [Test]
        public void SlowCloud_IsCutByTheTimeoutAndItsLateAnswerIgnored()
        {
            _main.Data = Wrap(new GameProgress { coins = 3, totalCoinsEarned = 3 });
            _cloud.Deferred = true;
            _cloud.Data = Wrap(new GameProgress { coins = 999, totalCoinsEarned = 999 });
            int calls = 0;
            GameProgress loaded = null;
            _save.Load(p => { loaded = p; calls++; });

            Assert.That(_save.IsWaitingForCloud, Is.True);
            _save.ExpireCloudWait();
            _cloud.Answer();

            Assert.That(calls, Is.EqualTo(1));
            Assert.That(loaded.coins, Is.EqualTo(3));
        }

        [Test]
        public void NewerVersion_IsLoadedButNotWrittenToTheCloud()
        {
            _cloud.Data = Wrap(new GameProgress { version = GameProgress.CurrentVersion + 1, coins = 40 });

            GameProgress loaded = Load();
            _save.Attach(loaded);
            _save.Flush();

            Assert.That(_save.CloudWritesBlocked, Is.True);
            Assert.That(_cloud.Writes, Is.EqualTo(0));
            Assert.That(_main.Writes, Is.EqualTo(1));
        }

        [Test]
        public void Dirty_IsWrittenLocallyOncePerIntervalAndToTheCloudEvery30Seconds()
        {
            var progress = new GameProgress();
            _save.Attach(progress);

            _save.MarkDirty();
            _save.Tick(0.1f);
            Assert.That(_main.Writes, Is.EqualTo(1), "Первая запись — сразу");
            _save.MarkDirty();
            _save.Tick(0.5f);
            Assert.That(_main.Writes, Is.EqualTo(1), "Не чаще раза в секунду");
            _save.Tick(0.6f);
            Assert.That(_main.Writes, Is.EqualTo(2));
            Assert.That(_backup.Writes, Is.EqualTo(2));
            Assert.That(_cloud.Writes, Is.EqualTo(0), "Мелкие изменения в облако не спешат");

            _save.MarkDirty();
            _save.Tick(10f);
            Assert.That(_cloud.Writes, Is.EqualTo(0), "Облако ждёт 30 с");
            _save.Tick(SaveService.CloudInterval);
            Assert.That(_cloud.Writes, Is.EqualTo(1));
            Assert.That(progress.saveCounter, Is.EqualTo(_main.Writes));
        }

        [Test]
        public void Important_GoesToTheCloudAtMostOncePer15Seconds()
        {
            _save.Attach(new GameProgress());

            _save.SaveImportant();
            _save.SaveImportant();
            Assert.That(_main.Writes, Is.EqualTo(2));
            Assert.That(_cloud.Writes, Is.EqualTo(1));

            _save.Tick(SaveService.CloudThrottle);
            Assert.That(_cloud.Writes, Is.EqualTo(2), "Отложенная важная запись ушла после дросселя");

            _save.Flush();
            Assert.That(_cloud.Writes, Is.EqualTo(3), "Flush не ждёт дросселя");
            Assert.That(_cloud.LastFlush, Is.True);
        }

        [Test]
        public void Suspended_WritesNothing()
        {
            _save.Attach(new GameProgress());
            _save.Suspend();
            _save.SaveImportant();
            _save.Flush();
            _save.MarkDirty();
            _save.Tick(100f);

            Assert.That(_main.Writes + _cloud.Writes, Is.EqualTo(0));
        }

        private GameProgress Load()
        {
            GameProgress loaded = null;
            _save.Load(p => loaded = p);
            return loaded;
        }

        private static string Wrap(GameProgress progress) => SaveEnvelope.Wrap(JsonUtility.ToJson(progress));
    }
}
