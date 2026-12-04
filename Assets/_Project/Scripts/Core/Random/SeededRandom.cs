using System;

namespace ChaosTower.Core.Random
{
    // The only randomness in gameplay (D6): xorshift64* seeded through splitmix64. Same seed → same pieces and wind on
    // every platform, so bugs replay from the logged seed and the v1.1 daily challenge needs no new code.
    public sealed class SeededRandom
    {
        private ulong _state;

        public SeededRandom(ulong seed)
        {
            Seed = seed;
            _state = SplitMix64(seed);
            if (_state == 0)
                _state = 0x9E3779B97F4A7C15UL; // xorshift must not start from zero
        }

        public ulong Seed { get; }

        public uint NextUInt()
        {
            _state ^= _state >> 12;
            _state ^= _state << 25;
            _state ^= _state >> 27;
            return (uint)((_state * 0x2545F4914F6CDD1DUL) >> 32);
        }

        // [0, 1) with 24 bits: every value is exactly representable as float.
        public float NextFloat() => (NextUInt() >> 8) * (1f / 16777216f);

        // [min, max)
        public float Range(float min, float max) => min + (max - min) * NextFloat();

        // [minInclusive, maxExclusive); multiply-shift keeps the bias below 2^-32 per value.
        public int Range(int minInclusive, int maxExclusive)
        {
            if (maxExclusive <= minInclusive)
                return minInclusive;
            ulong span = (ulong)((long)maxExclusive - minInclusive);
            return (int)(minInclusive + (long)((NextUInt() * span) >> 32));
        }

        public bool Chance(float probability) => NextFloat() < probability;

        // Index chosen with probability weights[i] / sum; zero and negative weights are never chosen.
        public int WeightedIndex(int[] weights)
        {
            if (weights == null || weights.Length == 0)
                throw new ArgumentException("Нужен хотя бы один вес.", nameof(weights));

            long total = 0;
            for (int i = 0; i < weights.Length; i++)
                if (weights[i] > 0)
                    total += weights[i];
            if (total == 0)
                throw new ArgumentException("Сумма весов равна нулю.", nameof(weights));

            long roll = (long)((NextUInt() * (ulong)total) >> 32);
            for (int i = 0; i < weights.Length; i++)
            {
                if (weights[i] <= 0)
                    continue;
                roll -= weights[i];
                if (roll < 0)
                    return i;
            }
            return weights.Length - 1; // unreachable: roll < total
        }

        private static ulong SplitMix64(ulong x)
        {
            x += 0x9E3779B97F4A7C15UL;
            x = (x ^ (x >> 30)) * 0xBF58476D1CE4E5B9UL;
            x = (x ^ (x >> 27)) * 0x94D049BB133111EBUL;
            return x ^ (x >> 31);
        }
    }
}
