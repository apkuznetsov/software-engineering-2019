using System;
using GasStation.Core.Modeling;
namespace GasStation.Core.DistributionLaws
{
    public class NormalDistribution : IDistributionLaw
    {
        private readonly double expectedValue;
        private readonly double variance;
        private readonly IRandomSource randomSource;

        public NormalDistribution(double expectedValue, double variance, IRandomSource randomSource)
        {
            this.expectedValue = expectedValue;
            this.variance = variance;
            this.randomSource = randomSource ?? throw new ArgumentNullException(nameof(randomSource));
        }

        public double ExpectedValue { get; }

        public double Variance { get; }

        public double GetRandNumber()
        {
            double sum = 0;
            for (int i = 0; i <= 12; i++)
                sum += randomSource.NextDouble();

            return Math.Abs(Math.Round((expectedValue + variance * (sum - 6)), 2));
        }
    }
}
