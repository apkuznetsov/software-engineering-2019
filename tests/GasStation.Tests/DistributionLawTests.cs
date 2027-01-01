using System;
using GasStation.Core.DistributionLaws;
using GasStation.Core.Modeling;
using Xunit;

namespace GasStation.Tests
{
    // The laws decide when a car arrives and how long it fills, so their bounds and their refusals
    // are the part of the model a caller can rely on.
    public class DistributionLawTests
    {
        [Fact]
        public void UniformLawStaysBetweenItsBorders()
        {
            var law = new UniformDistribution(5, 9, new SeededRandomSource(11));

            for (var i = 0; i < 200; i++)
            {
                Assert.InRange(law.GetRandNumber(), 5.0, 9.0);
            }
        }

        [Fact]
        public void UniformLawRefusesReversedBorders()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new UniformDistribution(9, 5, new SeededRandomSource(1)));
        }

        [Fact]
        public void ExponentialLawRefusesALambdaThatIsNotPositive()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new ExponentialDistribution(0, new SeededRandomSource(1)));
            Assert.Throws<ArgumentOutOfRangeException>(() => new ExponentialDistribution(-2, new SeededRandomSource(1)));
        }

        [Fact]
        public void ExponentialLawNeverReturnsAnUnusableInterval()
        {
            var law = new ExponentialDistribution(0.5, new SeededRandomSource(3));

            for (var i = 0; i < 500; i++)
            {
                var value = law.GetRandNumber();
                Assert.True(value >= 0 && !double.IsInfinity(value) && !double.IsNaN(value), "got " + value);
            }
        }

        [Fact]
        public void NormalLawRoundsToItsDeclaredPrecision()
        {
            var law = new NormalDistribution(120, 15, new SeededRandomSource(5));

            for (var i = 0; i < 200; i++)
            {
                var value = law.GetRandNumber();
                Assert.Equal(value, Math.Round(value, 2));
            }
        }

        [Fact]
        public void DeterminedLawReturnsAndReportsItsConstant()
        {
            var law = new DeterminedDistribution(3.5);

            Assert.Equal(3.5, law.GetRandNumber());
            Assert.Equal(3.5, law.ConstNumber);
        }

        [Fact]
        public void LawsRefuseAMissingSourceOfRandomness()
        {
            Assert.Throws<ArgumentNullException>(() => new UniformDistribution(1, 2, null));
            Assert.Throws<ArgumentNullException>(() => new NormalDistribution(1, 2, null));
            Assert.Throws<ArgumentNullException>(() => new ExponentialDistribution(1, null));
        }
    }
}
