using ChaosTower.Gameplay.Save;
using NUnit.Framework;
using UnityEngine;

namespace ChaosTower.Tests.EditMode
{
    public sealed class SaveEnvelopeTests
    {
        [Test]
        public void Crc32_MatchesTheStandardCheckValue()
        {
            Assert.That(Crc32.Compute("123456789"), Is.EqualTo(0xCBF43926L));
            Assert.That(Crc32.Compute("Башня"), Is.Not.EqualTo(Crc32.Compute("Бaшня")), "Кириллица и латиница различаются");
        }

        [Test]
        public void Envelope_RoundTripsTheProgress()
        {
            var progress = new GameProgress { coins = 350, totalCoinsEarned = 1280, bestHeightCm = 2345 };
            progress.ownedSkins.Add("candy");

            string raw = SaveEnvelope.Wrap(JsonUtility.ToJson(progress));

            Assert.That(SaveEnvelope.TryUnwrap(raw, out string payload), Is.True);
            var loaded = JsonUtility.FromJson<GameProgress>(payload);
            Assert.That(loaded.coins, Is.EqualTo(350));
            Assert.That(loaded.totalCoinsEarned, Is.EqualTo(1280));
            Assert.That(loaded.bestHeightCm, Is.EqualTo(2345));
            Assert.That(loaded.ownedSkins, Is.EquivalentTo(new[] { "wood", "candy" }));
        }

        [Test]
        public void TruncatedOrChangedRecords_AreRejected()
        {
            string raw = SaveEnvelope.Wrap(JsonUtility.ToJson(new GameProgress { coins = 350 }));

            Assert.That(SaveEnvelope.TryUnwrap(raw.Substring(0, raw.Length - 12), out _), Is.False, "Обрезанная запись");
            Assert.That(SaveEnvelope.TryUnwrap(raw.Replace("350", "999"), out _), Is.False, "Не совпала контрольная сумма");
            Assert.That(SaveEnvelope.TryUnwrap("not json", out _), Is.False);
            Assert.That(SaveEnvelope.TryUnwrap(null, out _), Is.False);
            Assert.That(SaveEnvelope.TryUnwrap(raw.Replace("\"formatVersion\":1", "\"formatVersion\":7"), out _), Is.False,
                "Неизвестный формат конверта");
        }
    }
}
