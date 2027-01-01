using System;
using GasStation.Core.Modeling;
namespace GasStation.Core.DistributionLaws
{
    public class UniformDistribution : IDistributionLaw
    {
        private readonly double a;
        private readonly double b;
        private readonly IRandomSource randomSource;

        public UniformDistribution(double a, double b, IRandomSource randomSource)
        {
            if (a > b)
                throw new ArgumentOutOfRangeException("ОШИБКА: левая граница больше правой");

            this.a = a;
            this.b = b;
            this.randomSource = randomSource ?? throw new ArgumentNullException(nameof(randomSource));
        }

        public double A { get; }
        public int B { get; }

        public double GetRandNumber()
        {
            return randomSource.NextDouble() * (b - a) + a;
        }
    }
}
