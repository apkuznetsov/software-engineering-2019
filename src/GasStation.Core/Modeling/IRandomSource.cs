namespace GasStation.Core.Modeling
{
    // Where a run gets its numbers. An interface rather than a System.Random on purpose: the generator
    // behind it is replaced when a seed is chosen, while the laws, the views and the creators keep a
    // reference to the same source and therefore draw from one sequence.
    public interface IRandomSource
    {
        int Seed { get; }

        void Reseed(int seed);

        double NextDouble();

        int Next(int minValue, int maxValue);
    }
}
