using System;
using System.Collections.Generic;

namespace WorldBetweenAnswers
{
    /// <summary>
    /// Seeded xorshift64* generator with named sub-streams.
    /// UnityEngine.Random has global state, so any system that draws from it would change every
    /// generated run. Here each system owns its own stream (see <see cref="Fork"/>), which keeps a
    /// seed reproducible even when new systems are added later.
    /// </summary>
    public sealed class DeterministicRandom
    {
        readonly ulong _salt;
        ulong _state;

        public int Seed { get; }

        public DeterministicRandom(int seed) : this(seed, 0UL) { }

        DeterministicRandom(int seed, ulong salt)
        {
            Seed = seed;
            _salt = salt;
            _state = SplitMix64(unchecked((ulong)(uint)seed ^ salt));
            if (_state == 0) _state = 0x9E3779B97F4A7C15UL;
        }

        /// <summary>An independent stream derived from this stream's seed, its own name and a stable child name.</summary>
        public DeterministicRandom Fork(string streamName) =>
            new DeterministicRandom(Seed, unchecked(_salt * 1099511628211UL) ^ StableHash(streamName));

        public ulong NextULong()
        {
            _state ^= _state >> 12;
            _state ^= _state << 25;
            _state ^= _state >> 27;
            return unchecked(_state * 2685821657736338717UL);
        }

        /// <summary>Uniform float in [0, 1).</summary>
        public float Value() => (NextULong() >> 40) / 16777216f;

        public int Range(int minInclusive, int maxExclusive)
        {
            if (maxExclusive <= minInclusive) return minInclusive;
            return minInclusive + (int)(NextULong() % (ulong)(maxExclusive - minInclusive));
        }

        public float Range(float min, float max) => min + (max - min) * Value();

        public bool Chance(float probability) => Value() < probability;

        public T Pick<T>(IReadOnlyList<T> items)
        {
            if (items == null || items.Count == 0) throw new ArgumentException("Cannot pick from an empty list.");
            return items[Range(0, items.Count)];
        }

        public void Shuffle<T>(IList<T> items)
        {
            for (int i = items.Count - 1; i > 0; i--)
            {
                int j = Range(0, i + 1);
                (items[i], items[j]) = (items[j], items[i]);
            }
        }

        /// <summary>FNV-1a. string.GetHashCode is not stable across runtimes, so it must never feed a seed.</summary>
        public static ulong StableHash(string text)
        {
            ulong hash = 14695981039346656037UL;
            foreach (char ch in text)
            {
                hash ^= ch;
                hash = unchecked(hash * 1099511628211UL);
            }
            return hash;
        }

        static ulong SplitMix64(ulong x)
        {
            unchecked
            {
                x += 0x9E3779B97F4A7C15UL;
                x = (x ^ (x >> 30)) * 0xBF58476D1CE4E5B9UL;
                x = (x ^ (x >> 27)) * 0x94D049BB133111EBUL;
                return x ^ (x >> 31);
            }
        }
    }
}
