using System;

namespace PokeIsekai.Domain.Services
{
    public interface IRandomSource
    {
        /// <summary>Returns double in [0.0, 1.0).</summary>
        double NextDouble();

        /// <summary>Returns int in [minInclusive, maxExclusive).</summary>
        int NextInt(int minInclusive, int maxExclusive);
    }

    public sealed class SeededRandomSource : IRandomSource
    {
        private readonly Random _rng;

        public SeededRandomSource(int seed)
        {
            _rng = new Random(seed);
        }

        public SeededRandomSource()
        {
            _rng = new Random();
        }

        public double NextDouble() => _rng.NextDouble();
        public int NextInt(int minInclusive, int maxExclusive) => _rng.Next(minInclusive, maxExclusive);
    }
}
