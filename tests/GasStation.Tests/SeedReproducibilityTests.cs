using System;
using System.Collections.Generic;
using GasStation.Core.DistributionLaws;
using GasStation.Core.Modeling;
using GasStation.Core.Models;
using Xunit;

namespace GasStation.Tests
{
    // The model is only worth comparing across runs if a run repeats itself: these tests hold the
    // seeded source, the distribution laws and the settings of a run to that promise.
    public class SeedReproducibilityTests
    {
        private const int Seed = 42;

        [Fact]
        public void SameSeedDrawsTheSameSequence()
        {
            Assert.Equal(ValuesOf(new SeededRandomSource(Seed)), ValuesOf(new SeededRandomSource(Seed)));
        }

        [Fact]
        public void DifferentSeedsDrawDifferentSequences()
        {
            Assert.NotEqual(ValuesOf(new SeededRandomSource(Seed)), ValuesOf(new SeededRandomSource(Seed + 1)));
        }

        [Fact]
        public void ReseedingBringsTheSequenceOfTheNewSeedBack()
        {
            var source = new SeededRandomSource(7);
            var before = ValuesOf(source);

            var other = new SeededRandomSource(99);
            ValuesOf(other);

            source.Reseed(Seed);

            Assert.Equal(Seed, source.Seed);
            Assert.Equal(ValuesOf(new SeededRandomSource(Seed)), ValuesOf(source));
            Assert.NotEqual(before, ValuesOf(source));
        }

        [Fact]
        public void LawsDrawFromTheSequenceOfTheirSource()
        {
            var first = LawsOf(new SeededRandomSource(Seed));
            var second = LawsOf(new SeededRandomSource(Seed));

            Assert.Equal(first, second);
        }

        [Fact]
        public void LawsShareOneSequenceInsteadOfEachHavingTheirOwn()
        {
            // Three laws reading one generator are coupled: the order of their calls decides which
            // values come out. If every law kept a generator of its own, that order would not matter.
            var shared = LawsOf(new SeededRandomSource(Seed));

            var uniform = new UniformDistribution(0, 1, new SeededRandomSource(Seed));
            var normal = new NormalDistribution(100, 10, new SeededRandomSource(Seed));
            var exponential = new ExponentialDistribution(0.5, new SeededRandomSource(Seed));

            var separate = new List<double>
            {
                uniform.GetRandNumber(),
                normal.GetRandNumber(),
                exponential.GetRandNumber(),
            };

            // The very first value is the same, the next ones cannot be: with one generator the first
            // law has already taken the numbers the others would have started from.
            Assert.Equal(shared[0], separate[0]);
            Assert.NotEqual(shared[1], separate[1]);
            Assert.NotEqual(shared[2], separate[2]);
        }

        [Fact]
        public void DrawnValuesStayInsideWhatTheLawsPromise()
        {
            var source = new SeededRandomSource(Seed);
            var uniform = new UniformDistribution(0, 1, source);
            var exponential = new ExponentialDistribution(0.5, source);
            var normal = new NormalDistribution(100, 10, source);

            for (var i = 0; i < 200; i++)
            {
                var u = uniform.GetRandNumber();
                var e = exponential.GetRandNumber();
                var n = normal.GetRandNumber();

                Assert.InRange(u, 0.0, 1.0);
                Assert.InRange(e, 0.0, double.MaxValue);
                Assert.False(double.IsInfinity(e), "an exponential draw must not overflow to infinity");
                Assert.False(double.IsNaN(n));
                Assert.InRange(source.Next(3, 9), 3, 8);
            }
        }

        [Fact]
        public void SettingsOfARunSeedTheSourceTheModelDrawsFrom()
        {
            var trafficFlow = new TrafficFlow(new DeterminedDistribution(1), 0.5);

            ModelSettings.SetUpModelSettings(trafficFlow, Seed);

            Assert.Equal(Seed, ModelSettings.Seed);
            Assert.Equal(ValuesOf(new SeededRandomSource(Seed)), ValuesOf(ModelSettings.RandomSource));

            // A run started without a seed still reports the one it used, so it can be replayed.
            ModelSettings.SetUpModelSettings(trafficFlow);
            Assert.NotEqual(0, ModelSettings.RandomSource.Seed);
        }

        private static List<double> ValuesOf(IRandomSource source)
        {
            var values = new List<double>();
            for (var i = 0; i < 20; i++)
            {
                values.Add(source.NextDouble());
            }

            return values;
        }

        private static List<double> LawsOf(IRandomSource source)
        {
            var uniform = new UniformDistribution(0, 1, source);
            var normal = new NormalDistribution(100, 10, source);
            var exponential = new ExponentialDistribution(0.5, source);

            return new List<double>
            {
                uniform.GetRandNumber(),
                normal.GetRandNumber(),
                exponential.GetRandNumber(),
                uniform.GetRandNumber(),
                exponential.GetRandNumber(),
            };
        }
    }
}
