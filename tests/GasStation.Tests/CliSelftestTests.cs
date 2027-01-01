using System;
using System.IO;
using System.Linq;
using GasStation.Cli;
using Xunit;

namespace GasStation.Tests
{
    // The command line front end is the part of the product that runs on every system, so it is
    // executed here the way a person executes it: arguments in, exit code and text out.
    public class CliSelftestTests : IDisposable
    {
        private readonly string _directory;

        public CliSelftestTests()
        {
            _directory = TopologySamples.TempDirectory("gas-station-cli");
            Run("emit-samples", "--out", _directory);
        }

        public void Dispose()
        {
            try
            {
                Directory.Delete(_directory, true);
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
            {
                // Leftovers in the system temp folder are not a test failure.
            }
        }

        [Fact]
        public void FourSamplesAreWrittenAndPassTheSelfTest()
        {
            var files = Directory.GetFiles(_directory, "*.json").Select(Path.GetFileName).OrderBy(name => name).ToList();

            Assert.Equal(new[] { "big.json", "medium.json", "small.json", "test.json" }, files);

            var run = Run("selftest", "--dir", _directory, "--seed", "42");

            Assert.Equal(0, run.Code);
            Assert.Contains("4 samples load, validate, and survive a round trip", run.Output);
        }

        [Fact]
        public void SelfTestReportsTheSameValuesForTheSameSeed()
        {
            var first = Run("selftest", "--dir", _directory, "--seed", "42");
            var second = Run("selftest", "--dir", _directory, "--seed", "42");
            var other = Run("selftest", "--dir", _directory, "--seed", "7");

            Assert.Equal(first.Output, second.Output);
            Assert.NotEqual(first.Output, other.Output);
        }

        [Fact]
        public void InfoDescribesAGridOfTheDeclaredSize()
        {
            var run = Run("info", Path.Combine(_directory, "small.json"));

            Assert.Equal(0, run.Code);
            Assert.Contains("grid: 10x7", run.Output);
            Assert.Contains("fuelDispenser: 1", run.Output);
        }

        [Fact]
        public void ValidateAcceptsASampleAndRefusesABrokenOne()
        {
            var good = Run("validate", Path.Combine(_directory, "medium.json"));
            Assert.Equal(0, good.Code);
            Assert.Contains("topology is correct", good.Output);

            var broken = Path.Combine(_directory, "broken.json");
            File.WriteAllText(broken, File.ReadAllText(Path.Combine(_directory, "medium.json"))
                .Replace("\"entry\"", "\"blank\""));

            var bad = Run("validate", broken);

            Assert.Equal(1, bad.Code);
            Assert.Contains("мин. кол-во въездов", bad.Output);
        }

        [Fact]
        public void UnknownCommandAndMissingArgumentAreRefused()
        {
            Assert.Equal(2, Run("nothing-like-it").Code);
            Assert.Equal(2, Run().Code);

            var missing = Run("info");

            Assert.Equal(1, missing.Code);
            Assert.Contains("a topology file is required", missing.Output);
        }

        private static (int Code, string Output) Run(params string[] args)
        {
            using (var capture = new ConsoleCapture())
            {
                var code = Program.Main(args);
                return (code, capture.Text);
            }
        }
    }
}
