using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using GasStation.Core.DistributionLaws;
using GasStation.Core.Model;
using GasStation.Core.Modeling;
using GasStation.Core.TemplateElements;
using GasStation.Core.Topology;

namespace GasStation.Cli
{
    // Command-line front end over the domain model. The desktop UI is WinForms and cannot run here,
    // so this is the part of the product that is executable, and therefore checkable, on any OS.
    // The movement simulation still lives inside the desktop front end: it works on picture boxes and
    // is only reachable from a front end, so no metrics are claimed from the command line.
    public static class Program
    {
        private const int CellWidth = 6;
        private const int CellHeight = 4;

        public static int Main(string[] args)
        {
            if (args.Length == 0)
            {
                Console.WriteLine("usage: GasStation.Cli <emit-samples|info|validate|selftest> [--dir <path>] [--seed <n>]");
                return 2;
            }

            try
            {
                switch (args[0])
                {
                    case "emit-samples": return EmitSamples(ValueAfter(args, "--out", "data/topologies"));
                    case "info": return Info(Required(args, 1));
                    case "validate": return Validate(Required(args, 1));
                    case "selftest": return SelfTest(ValueAfter(args, "--dir", "data/topologies"),
                        int.Parse(ValueAfter(args, "--seed", "42"), CultureInfo.InvariantCulture));
                    default:
                        Console.WriteLine("unknown command: " + args[0]);
                        return 2;
                }
            }
            catch (Exception error)
            {
                Console.WriteLine("error: " + error.Message);
                return 1;
            }
        }

        private static string Required(string[] args, int index)
        {
            if (args.Length <= index) throw new ArgumentException("a topology file is required");
            return args[index];
        }

        private static string ValueAfter(string[] args, string flag, string fallback)
        {
            for (var i = 0; i < args.Length - 1; i++)
            {
                if (args[i] == flag) return args[i + 1];
            }

            return fallback;
        }

        private static int EmitSamples(string directory)
        {
            Directory.CreateDirectory(directory);

            var samples = new Dictionary<string, Topology>
            {
                ["small"] = BuildSample(10, 7, 1),
                ["test"] = BuildSample(12, 8, 2),
                ["medium"] = BuildSample(14, 10, 3),
                ["big"] = BuildSample(Topology.MaxColsCount, Topology.MaxRowsCount, 6),
            };

            foreach (var pair in samples)
            {
                var problems = TopologyValidator.Check(pair.Value);
                if (problems.Count != 0)
                {
                    Console.WriteLine("sample " + pair.Key + " is invalid: " + string.Join("; ", problems));
                    return 1;
                }

                var path = Path.Combine(directory, pair.Key + TopologySaverAndLoader.DotExt);
                TopologySaverAndLoader.Save(path, pair.Value);
                Console.WriteLine("wrote " + path);
            }

            return 0;
        }

        // Layout follows the specification: the road hugs the bottom row, the service area is bounded
        // by a border column, and one entry, one exit and one cash counter are mandatory.
        private static Topology BuildSample(int cols, int rows, int dispensers)
        {
            var cells = new IGasStationElement[rows, cols];
            var border = Math.Min(4, cols - 1);
            var roadRow = rows - 1;

            for (var x = 0; x < cols; x++) cells[roadRow, x] = new Road();
            cells[roadRow, 1] = new Exit();
            cells[roadRow, 3] = new Entry();

            for (var y = 0; y < roadRow; y++)
            for (var x = 0; x < border; x++) cells[y, x] = new ServiceArea();

            for (var y = 0; y < roadRow - 1 && y < dispensers; y++)
                cells[y, border + 1] = new FuelDispenser { FuelFeedRateInLitersPerMinute = 60 };

            cells[0, border + 2] = new FuelTank
            {
                Volume = FuelTank.MinVolumeInLiters,
                OccupiedVolume = FuelTank.MinVolumeInLiters,
                Fuel = new FuelModel(1, "АИ-92", 42.9),
            };

            if (rows - 2 > 0)
            {
                cells[rows - 2, border + 2] = new FuelTank
                {
                    Volume = 40000,
                    OccupiedVolume = 20000,
                    Fuel = new FuelModel(2, "АИ-95", 52.4),
                };
            }

            cells[roadRow - 1, cols - 2] = new CashCounter { CashInRubles = 0 };

            return new Topology(cells, border);
        }

        private static int Info(string path)
        {
            Console.Write(Describe(TopologySaverAndLoader.Load(path)));
            return 0;
        }

        private static string Describe(Topology topology)
        {
            var counts = TopologyValidator.Count(topology);
            var lines = new List<string>
            {
                "grid: " + topology.ColsCount + "x" + topology.RowsCount,
                "serviceAreaBorderColIndex: " + topology.ServiceAreaBorderColIndex,
            };
            lines.AddRange(counts.OrderBy(pair => pair.Key).Select(pair => pair.Key + ": " + pair.Value));

            for (var y = 0; y < topology.RowsCount; y++)
            for (var x = 0; x < topology.ColsCount; x++)
            {
                if (topology.GetElement(x, y) is FuelTank tank)
                    lines.Add("tank " + x + "," + y + ": " + tank.Fuel.Name + " " + tank.Volume
                              + " total, " + tank.OccupiedVolume + " left, critical " + tank.CriticalVolume);
            }

            return string.Join(Environment.NewLine, lines) + Environment.NewLine;
        }

        private static int Validate(string path)
        {
            var problems = TopologyValidator.Check(TopologySaverAndLoader.Load(path));
            foreach (var problem in problems) Console.WriteLine(problem);
            Console.WriteLine(problems.Count == 0 ? "topology is correct" : problems.Count + " problem(s)");
            return problems.Count == 0 ? 0 : 1;
        }

        private static int SelfTest(string directory, int seed)
        {
            var files = Directory.GetFiles(directory, "*" + TopologySaverAndLoader.DotExt).OrderBy(f => f).ToArray();
            if (files.Length != 4)
            {
                Console.WriteLine("selftest: expected 4 topology samples, found " + files.Length);
                return 1;
            }

            foreach (var file in files)
            {
                var topology = TopologySaverAndLoader.Load(file);
                var problems = TopologyValidator.Check(topology);
                if (problems.Count != 0)
                {
                    Console.WriteLine("selftest: " + Path.GetFileName(file) + " invalid: " + problems[0]);
                    return 1;
                }

                if (topology.ColsCount < Topology.MinColsCount || topology.ColsCount > Topology.MaxColsCount ||
                    topology.RowsCount < Topology.MinRowsCount || topology.RowsCount > Topology.MaxRowsCount)
                {
                    Console.WriteLine("selftest: " + Path.GetFileName(file) + " grid is outside the supported bounds");
                    return 1;
                }

                // Round trip: saving what was loaded must reproduce the very same document.
                var temp = Path.GetTempFileName();
                TopologySaverAndLoader.Save(temp, topology);
                if (!File.ReadAllBytes(file).SequenceEqual(File.ReadAllBytes(temp)))
                {
                    Console.WriteLine("selftest: " + Path.GetFileName(file) + " does not survive a save/load round trip");
                    File.Delete(temp);
                    return 1;
                }

                File.Delete(temp);

                // Determinism: the same file described twice gives the same bytes.
                if (Describe(topology) != Describe(topology)) return 1;
            }

            Console.WriteLine("selftest: 4 samples load, validate, and survive a round trip");

            // Seeded randomness: the model draws from one source, so a seed has to bring back the same
            // sequence. The values are printed, which makes two runs of this command comparable.
            var drawn = DrawSequence(seed);
            if (!drawn.SequenceEqual(DrawSequence(seed)))
            {
                Console.WriteLine("selftest: seed " + seed + " does not reproduce its sequence");
                return 1;
            }

            Console.WriteLine("selftest: seed " + seed.ToString(CultureInfo.InvariantCulture) + " draws " +
                string.Join(" ", drawn.Select(value => value.ToString("0.000000", CultureInfo.InvariantCulture))));

            return 0;
        }

        // Three values from each distribution law, taken in turns from one seeded source.
        private static List<double> DrawSequence(int seed)
        {
            var source = new SeededRandomSource(seed);
            var uniform = new UniformDistribution(0, 1, source);
            var normal = new NormalDistribution(100, 10, source);
            var exponential = new ExponentialDistribution(0.5, source);

            var values = new List<double>();
            for (var i = 0; i < 3; i++)
            {
                values.Add(uniform.GetRandNumber());
                values.Add(normal.GetRandNumber());
                values.Add(exponential.GetRandNumber());
            }

            return values;
        }
    }
}
