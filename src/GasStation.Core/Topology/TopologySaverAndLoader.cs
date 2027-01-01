using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using GasStation.Core.Model;
using GasStation.Core.TemplateElements;
namespace GasStation.Core.Topology
{
    // Topologies are stored as JSON. The 2019 format was binary serialization of the object graph,
    // an API that .NET removed; the samples of that era live in the project release instead.
    public static class TopologySaverAndLoader
    {
        public const int FormatVersion = 1;

        public static readonly string Ext = "json";
        public static readonly string DotExt = '.' + Ext;
        public static readonly string Filter = ' ' + DotExt + '|' + '*' + DotExt;

        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        };

        public static void Save(string fullFilePath, Topology topology)
        {
            if (fullFilePath == null) throw new ArgumentNullException(nameof(fullFilePath));
            if (topology == null) throw new ArgumentNullException(nameof(topology));

            File.WriteAllText(fullFilePath, JsonSerializer.Serialize(ToDocument(topology), Options));
        }

        public static Topology Load(string fullFilePath)
        {
            if (fullFilePath == null) throw new ArgumentNullException(nameof(fullFilePath));

            return LoadFromJson(File.ReadAllText(fullFilePath), fullFilePath);
        }

        // The same document read from text instead of a file: a browser front end fetches a sample
        // over http and has no file system to read, and one format deserves one parser.
        public static Topology LoadFromJson(string json, string origin = null)
        {
            if (json == null) throw new ArgumentNullException(nameof(json));

            var where = origin ?? "the given text";
            var document = JsonSerializer.Deserialize<TopologyDocument>(json, Options);
            if (document == null)
                throw new InvalidDataException($"{where} does not contain a topology document");
            if (document.Format != FormatVersion)
                throw new InvalidDataException($"unsupported topology format version {document.Format}");

            return FromDocument(document);
        }

        private static TopologyDocument ToDocument(Topology topology)
        {
            var doc = new TopologyDocument
            {
                Format = FormatVersion,
                Cols = topology.ColsCount,
                Rows = topology.RowsCount,
                ServiceAreaBorderColIndex = topology.ServiceAreaBorderColIndex,
            };

            for (var y = 0; y < topology.RowsCount; y++)
            {
                var row = new List<string>(topology.ColsCount);
                for (var x = 0; x < topology.ColsCount; x++)
                {
                    var element = topology.GetElement(x, y);
                    row.Add(ElementCode(element));

                    switch (element)
                    {
                        case FuelTank tank:
                            doc.Tanks.Add(new TankState
                            {
                                Col = x, Row = y,
                                Volume = tank.Volume,
                                OccupiedVolume = tank.OccupiedVolume,
                                Fuel = new FuelState { Id = tank.Fuel.Id, Name = tank.Fuel.Name, Price = tank.Fuel.Price },
                            });
                            break;
                        case FuelDispenser dispenser:
                            doc.Dispensers.Add(new DispenserState { Col = x, Row = y, FeedRate = dispenser.FuelFeedRateInLitersPerMinute });
                            break;
                        case CashCounter counter:
                            doc.CashCounters.Add(new CashState { Col = x, Row = y, CashInRubles = counter.CashInRubles });
                            break;
                    }
                }

                doc.Cells.Add(row);
            }

            return doc;
        }

        private static Topology FromDocument(TopologyDocument doc)
        {
            if (doc.Cells == null || doc.Cells.Count != doc.Rows)
                throw new InvalidDataException("the cell grid does not match the declared row count");
            foreach (var row in doc.Cells)
            {
                if (row.Count != doc.Cols)
                    throw new InvalidDataException("the cell grid does not match the declared column count");
            }

            var cells = new IGasStationElement[doc.Rows, doc.Cols];
            for (var y = 0; y < doc.Rows; y++)
            for (var x = 0; x < doc.Cols; x++)
                cells[y, x] = FromCode(doc.Cells[y][x]);

            var topology = new Topology(cells, doc.ServiceAreaBorderColIndex);

            // Setters validate their input, so details are applied through them rather than by hand.
            foreach (var tank in doc.Tanks)
            {
                if (cells[tank.Row, tank.Col] is FuelTank target && tank.Fuel != null)
                {
                    target.Volume = tank.Volume;
                    target.OccupiedVolume = tank.OccupiedVolume;
                    target.Fuel = new FuelModel(tank.Fuel.Id, tank.Fuel.Name, tank.Fuel.Price);
                }
            }
            foreach (var dispenser in doc.Dispensers)
            {
                if (cells[dispenser.Row, dispenser.Col] is FuelDispenser target)
                    target.FuelFeedRateInLitersPerMinute = dispenser.FeedRate;
            }
            foreach (var counter in doc.CashCounters)
            {
                if (cells[counter.Row, counter.Col] is CashCounter target)
                    target.CashInRubles = counter.CashInRubles;
            }

            return topology;
        }

        private static string ElementCode(IGasStationElement element) => element switch
        {
            null => "blank",
            Road => "road",
            ServiceArea => "serviceArea",
            Entry => "entry",
            Exit => "exit",
            FuelDispenser => "fuelDispenser",
            FuelTank => "fuelTank",
            CashCounter => "cashCounter",
            _ => throw new InvalidDataException($"unknown topology element {element.GetType().Name}"),
        };

        private static IGasStationElement FromCode(string code) => code switch
        {
            "blank" => null,
            "road" => new Road(),
            "serviceArea" => new ServiceArea(),
            "entry" => new Entry(),
            "exit" => new Exit(),
            "fuelDispenser" => new FuelDispenser(),
            "fuelTank" => new FuelTank(),
            "cashCounter" => new CashCounter(),
            _ => throw new InvalidDataException($"unknown element code \"{code}\""),
        };

        private sealed class TopologyDocument
        {
            public int Format { get; set; }
            public int Cols { get; set; }
            public int Rows { get; set; }
            public int ServiceAreaBorderColIndex { get; set; }
            public List<List<string>> Cells { get; set; } = new List<List<string>>();
            public List<TankState> Tanks { get; set; } = new List<TankState>();
            public List<DispenserState> Dispensers { get; set; } = new List<DispenserState>();
            public List<CashState> CashCounters { get; set; } = new List<CashState>();
        }

        private sealed class TankState
        {
            public int Col { get; set; }
            public int Row { get; set; }
            public int Volume { get; set; }
            public int OccupiedVolume { get; set; }
            public FuelState Fuel { get; set; }
        }

        private sealed class FuelState
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public double Price { get; set; }
        }

        private sealed class DispenserState
        {
            public int Col { get; set; }
            public int Row { get; set; }
            public int FeedRate { get; set; }
        }

        private sealed class CashState
        {
            public int Col { get; set; }
            public int Row { get; set; }
            public int CashInRubles { get; set; }
        }
    }
}
