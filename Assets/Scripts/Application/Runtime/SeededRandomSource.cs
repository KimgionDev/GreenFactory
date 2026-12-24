using System;

namespace GreenFactory.Application
{
    public sealed class SeededRandomSource : IRandomSource
    {
        private readonly Random _random;

        public int Seed { get; }

        public SeededRandomSource(int seed)
        {
            Seed = seed;
            _random = new Random(seed);
        }

        public double NextDouble() => _random.NextDouble();

        public int NextInt(int minInclusive, int maxExclusive) => _random.Next(minInclusive, maxExclusive);
    }
}
