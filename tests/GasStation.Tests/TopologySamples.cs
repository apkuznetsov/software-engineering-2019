using System;
using System.IO;
using GasStation.Core.Model;
using GasStation.Core.TemplateElements;
using GasStation.Core.Topology;

namespace GasStation.Tests
{
    // Builds a topology that satisfies the specification, so that a test can break exactly one rule
    // and expect exactly one complaint about it. The layout is the one the 2019 constructor produced:
    // a road along the last row, the yard in the columns before the border, the elements inside.
    internal static class TopologySamples
    {
        internal const int Cols = 10;
        internal const int Rows = 7;
        internal const int Border = 4;
        internal const int RoadRow = Rows - 1;

        internal static IGasStationElement[,] Cells()
        {
            var cells = new IGasStationElement[Rows, Cols];

            for (var x = 0; x < Cols; x++) cells[RoadRow, x] = new Road();
            cells[RoadRow, 1] = new Exit();
            cells[RoadRow, 3] = new Entry();

            for (var y = 0; y < RoadRow; y++)
            for (var x = 0; x < Border; x++) cells[y, x] = new ServiceArea();

            cells[1, 5] = new FuelDispenser { FuelFeedRateInLitersPerMinute = 60 };
            cells[2, 6] = new FuelTank
            {
                Volume = FuelTank.MinVolumeInLiters,
                OccupiedVolume = FuelTank.MinVolumeInLiters,
                Fuel = new FuelModel(1, "АИ-92", 42.9),
            };
            cells[Rows - 2, Cols - 2] = new CashCounter { CashInRubles = 0 };

            return cells;
        }

        internal static Topology From(IGasStationElement[,] cells)
        {
            return new Topology(cells, Border);
        }

        internal static Topology Valid()
        {
            return From(Cells());
        }

        internal static FuelTank Tank()
        {
            return new FuelTank
            {
                Volume = FuelTank.MinVolumeInLiters,
                OccupiedVolume = FuelTank.MinVolumeInLiters,
                Fuel = new FuelModel(1, "АИ-92", 42.9),
            };
        }

        // A temporary directory that is removed when the test is done with it.
        internal static string TempDirectory(string prefix)
        {
            var path = Path.Combine(Path.GetTempPath(), prefix + "-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(path);
            return path;
        }
    }

    internal sealed class ConsoleCapture : IDisposable
    {
        private readonly TextWriter _before = Console.Out;
        private readonly StringWriter _taken = new StringWriter();

        public ConsoleCapture()
        {
            Console.SetOut(_taken);
        }

        public string Text
        {
            get
            {
                Console.Out.Flush();
                return _taken.ToString();
            }
        }

        public void Dispose()
        {
            Console.SetOut(_before);
        }
    }
}
