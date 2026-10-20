using System;
using System.Buffers.Binary;
using UnityEngine;
using Random = Unity.Mathematics.Random;

namespace leoschweiger.Core.Extensions
{
    public static class RandomExtensions
    {
        private const uint UNITY_RANDOM_INVALID_SEED = 0;

        public static uint GetRandomValidSeed()
        {
            uint seed;
            do
            {
                seed = (uint)UnityEngine.Random.Range(int.MinValue, int.MaxValue);
            } while (seed == UNITY_RANDOM_INVALID_SEED);

            return seed;
        }

        public static string ToHumanReadableSeed(uint seed)
        {
            Span<byte> bytes = stackalloc byte[4];
            BinaryPrimitives.WriteUInt32BigEndian(bytes, seed);
            return Convert.ToBase64String(bytes)[..6];
        }

        public static bool TryFromHumanReadableSeed(string input, out uint seed)
        {
            seed = UNITY_RANDOM_INVALID_SEED;
            byte[] bytes;

            try
            {
                bytes = Convert.FromBase64String($"{input}==");
            }
            catch (FormatException)
            {
                return false;
            }

            seed = BinaryPrimitives.ReadUInt32BigEndian(bytes);
            return seed != UNITY_RANDOM_INVALID_SEED;
        }

        // NOTE: Random is a mutable struct; without ref this method operates on a copy,
        // so advancing the RNG state does not affect the caller.
        public static T Pick<T>(this ref Random rng, T[] items) => items[rng.NextInt(items.Length)];

        public static Random CreateDerivedRng(this ref Random rng)
        {
            var newSeed = rng.NextUInt(1, uint.MaxValue);
            return new Random(newSeed);
        }

        public static int WeightedRandomIndex(this ref Random rng, int count)
        {
            float floatCount = count;
            float divisor = floatCount * (floatCount + 1.0f) / 2.0f;

            var roll = rng.NextFloat();
            var cumulative = 0f;
            for (int i = 0; i < count - 1; i++)
            {
                cumulative += (count - i) / divisor;
                if (roll <= cumulative)
                {
                    return i;
                }
            }

            return count - 1;
        }

        public static (T, int) WeightedPick<T>(
            this ref Random rng,
            T[] items,
            Func<T, int, int> getWeight
        )
        {
            var total = 0;
            for (int i = 0; i < items.Length; i++)
                total += getWeight(items[i], i);

            var roll = rng.NextInt(0, total);

            var cumulative = 0;

            for (int i = 0; i < items.Length; i++)
            {
                cumulative += getWeight(items[i], i);
                if (roll < cumulative)
                    return (items[i], i);
            }

            return (items[^1], items.Length - 1);
        }

        public static T WeightedPick<T>(this ref Random rng, T[] items, Func<T, int> getWeight) =>
            WeightedPick(ref rng, items, (item, index) => getWeight(item)).Item1;

        /// <summary>
        /// Vector2Int.y inclusive
        /// </summary>
        /// <param name="rng"></param>
        /// <param name="range"></param>
        /// <returns></returns>
        public static int PickInRange(this ref Random rng, Vector2Int range) =>
            rng.NextInt(range.x, range.y + 1);
    }
}
