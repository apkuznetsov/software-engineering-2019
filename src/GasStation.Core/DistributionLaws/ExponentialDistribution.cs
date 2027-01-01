using System;
using GasStation.Core.Modeling;
namespace GasStation.Core.DistributionLaws
{
    public class ExponentialDistribution : IDistributionLaw
    {
        private readonly double lambda;
        private readonly IRandomSource randomSource;

        public ExponentialDistribution(double lambda, IRandomSource randomSource)
        {
            if (lambda <= 0)
            {
                throw new ArgumentOutOfRangeException();
            }

            this.lambda = lambda;
            this.randomSource = randomSource ?? throw new ArgumentNullException(nameof(randomSource));
        }

        public double Lambda { get; }

        public double GetRandNumber()
        {
            // 1 - y instead of y: the value is distributed the same way, but NextDouble() can return
            // exactly 0.0, and the logarithm of zero would send the interval to infinity.
            double y = randomSource.NextDouble();

            return -(1 / lambda) * Math.Log(1 - y);
        }
    }
}
