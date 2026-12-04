using ChaosTower.Core.Random;
using NUnit.Framework;

namespace ChaosTower.Tests.EditMode
{
    public sealed class SeededRandomTests
    {
        [Test]
        public void SameSeed_GivesSameSequence()
        {
            var a = new SeededRandom(12345);
            var b = new SeededRandom(12345);
            for (int i = 0; i < 1000; i++)
                Assert.That(a.NextUInt(), Is.EqualTo(b.NextUInt()), "шаг " + i);
        }

        [Test]
        public void DifferentSeeds_GiveDifferentSequences()
        {
            var a = new SeededRandom(1);
            var b = new SeededRandom(2);
            int equal = 0;
            for (int i = 0; i < 100; i++)
                if (a.NextUInt() == b.NextUInt())
                    equal++;
            Assert.That(equal, Is.LessThan(3));
        }

        [Test]
        public void ZeroSeed_StillProducesNumbers()
        {
            var random = new SeededRandom(0);
            Assert.That(random.NextUInt() | random.NextUInt() | random.NextUInt(), Is.Not.Zero);
        }

        [Test]
        public void KnownSequence_DoesNotChangeBetweenVersions()
        {
            // Replays of logged seeds depend on this: change the generator only together with a save/version bump.
            var random = new SeededRandom(42);
            Assert.That(random.NextUInt(), Is.EqualTo(833678567u));
            Assert.That(random.NextUInt(), Is.EqualTo(2416485297u));
            Assert.That(random.NextUInt(), Is.EqualTo(2087809963u));
            Assert.That(random.Seed, Is.EqualTo(42UL));
        }

        [Test]
        public void NextFloat_IsInZeroOne_AndCoversTheRange()
        {
            var random = new SeededRandom(7);
            float min = 1f, max = 0f, sum = 0f;
            const int count = 10000;
            for (int i = 0; i < count; i++)
            {
                float value = random.NextFloat();
                Assert.That(value, Is.GreaterThanOrEqualTo(0f).And.LessThan(1f));
                min = value < min ? value : min;
                max = value > max ? value : max;
                sum += value;
            }
            Assert.That(min, Is.LessThan(0.01f));
            Assert.That(max, Is.GreaterThan(0.99f));
            Assert.That(sum / count, Is.EqualTo(0.5f).Within(0.02f));
        }

        [Test]
        public void IntRange_StaysInBounds_AndHitsEveryValue()
        {
            var random = new SeededRandom(99);
            var hits = new int[5];
            for (int i = 0; i < 5000; i++)
            {
                int value = random.Range(3, 8);
                Assert.That(value, Is.InRange(3, 7));
                hits[value - 3]++;
            }
            foreach (int hit in hits)
                Assert.That(hit, Is.GreaterThan(800));
        }

        [Test]
        public void WeightedIndex_MatchesWeightsWithin2Percent()
        {
            var random = new SeededRandom(2026);
            int[] weights = { 3, 0, 1 };
            var hits = new int[3];
            const int count = 10000;
            for (int i = 0; i < count; i++)
                hits[random.WeightedIndex(weights)]++;

            Assert.That(hits[1], Is.Zero, "нулевой вес не выбирается");
            Assert.That(hits[0] / (float)count, Is.EqualTo(0.75f).Within(0.02f));
            Assert.That(hits[2] / (float)count, Is.EqualTo(0.25f).Within(0.02f));
        }
    }
}
