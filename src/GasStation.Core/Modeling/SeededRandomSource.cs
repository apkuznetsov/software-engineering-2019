using System;

namespace GasStation.Core.Modeling
{
    // The single source of randomness of a run. A run that came from a known seed repeats itself
    // value by value, which is what the model needs to be checkable: before this class every
    // consumer built its own Random, so nothing reproduced anything.
    public sealed class SeededRandomSource : IRandomSource
    {
        private Random _random;

        public SeededRandomSource(int seed)
        {
            _random = new Random(seed);
            Seed = seed;
        }

        public int Seed { get; private set; }

        public void Reseed(int seed)
        {
            Seed = seed;
            _random = new Random(seed);
        }

        public double NextDouble()
        {
            return _random.NextDouble();
        }

        public int Next(int minValue, int maxValue)
        {
            return _random.Next(minValue, maxValue);
        }
    }
}
