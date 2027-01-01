using System;
using System.IO;
using System.Text.Json;
using GasStation.Core.TemplateElements;
using GasStation.Core.Topology;
using Xunit;

namespace GasStation.Tests
{
    // The saved document is the interface of the model: what a topology file promises has to survive
    // a save and a load, and a file that breaks the promise has to be refused rather than guessed at.
    public class TopologyJsonTests : IDisposable
    {
        private readonly string _directory;

        public TopologyJsonTests()
        {
            _directory = TopologySamples.TempDirectory("gas-station-json");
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
        public void SavedTopologyLoadsBackElementByElement()
        {
            var path = Path.Combine(_directory, "station." + TopologySaverAndLoader.Ext);

            TopologySaverAndLoader.Save(path, TopologySamples.Valid());
            var loaded = TopologySaverAndLoader.Load(path);

            Assert.Equal(TopologySamples.Cols, loaded.ColsCount);
            Assert.Equal(TopologySamples.Rows, loaded.RowsCount);
            Assert.Equal(TopologySamples.Border, loaded.ServiceAreaBorderColIndex);

            var written = TopologySamples.Cells();
            for (var y = 0; y < TopologySamples.Rows; y++)
            {
                for (var x = 0; x < TopologySamples.Cols; x++)
                {
                    // The raw array is [row, column]; the topology indexes it as [x, y].
                    Assert.Equal(Name(written[y, x]), Name(loaded[x, y]));
                }
            }
        }

        [Fact]
        public void DetailsOfTheElementsComeBack()
        {
            var path = Path.Combine(_directory, "details." + TopologySaverAndLoader.Ext);

            TopologySaverAndLoader.Save(path, TopologySamples.Valid());
            var loaded = TopologySaverAndLoader.Load(path);

            var tank = (FuelTank)loaded[6, 2];
            Assert.Equal(FuelTankVolume(), tank.Volume);
            Assert.Equal("АИ-92", tank.Fuel.Name);
            Assert.Equal(42.9, tank.Fuel.Price, 2);
            Assert.Equal(1, tank.Fuel.Id);

            var dispenser = (FuelDispenser)loaded[5, 1];
            Assert.Equal(60, dispenser.FuelFeedRateInLitersPerMinute);

            var counter = (CashCounter)loaded[TopologySamples.Cols - 2, TopologySamples.Rows - 2];
            Assert.Equal(0, counter.CashInRubles);
        }

        [Fact]
        public void DocumentCarriesTheFormatVersionAndTheGrid()
        {
            var path = Path.Combine(_directory, "shape." + TopologySaverAndLoader.Ext);
            TopologySaverAndLoader.Save(path, TopologySamples.Valid());

            using var json = JsonDocument.Parse(File.ReadAllText(path));
            var root = json.RootElement;

            Assert.Equal(TopologySaverAndLoader.FormatVersion, root.GetProperty("format").GetInt32());
            Assert.Equal(TopologySamples.Cols, root.GetProperty("cols").GetInt32());
            Assert.Equal(TopologySamples.Rows, root.GetProperty("rows").GetInt32());
            Assert.Equal(TopologySamples.Rows, root.GetProperty("cells").GetArrayLength());
            Assert.Equal(TopologySamples.Cols, root.GetProperty("cells")[0].GetArrayLength());
            Assert.Equal("road", root.GetProperty("cells")[TopologySamples.RoadRow][0].GetString());
            Assert.Equal("blank", root.GetProperty("cells")[0][TopologySamples.Cols - 1].GetString());
        }

        [Fact]
        public void SavingTheSameTopologyTwiceWritesTheSameBytes()
        {
            var first = Path.Combine(_directory, "first.json");
            var second = Path.Combine(_directory, "second.json");

            TopologySaverAndLoader.Save(first, TopologySamples.Valid());
            TopologySaverAndLoader.Save(second, TopologySamples.Valid());

            Assert.Equal(File.ReadAllBytes(first), File.ReadAllBytes(second));
        }

        [Fact]
        public void FutureFormatVersionIsRefused()
        {
            var path = Rewrite("\"format\": " + TopologySaverAndLoader.FormatVersion, "\"format\": 99");

            var error = Assert.Throws<InvalidDataException>(() => TopologySaverAndLoader.Load(path));
            Assert.Contains("unsupported topology format version", error.Message);
        }

        [Fact]
        public void UnknownElementCodeIsRefused()
        {
            var path = Rewrite("\"road\"", "\"motorway\"");

            var error = Assert.Throws<InvalidDataException>(() => TopologySaverAndLoader.Load(path));
            Assert.Contains("unknown element code", error.Message);
        }

        [Fact]
        public void GridThatDoesNotMatchItsDeclarationIsRefused()
        {
            var path = Rewrite("\"rows\": " + TopologySamples.Rows, "\"rows\": " + (TopologySamples.Rows + 1));

            Assert.Throws<InvalidDataException>(() => TopologySaverAndLoader.Load(path));
        }

        [Fact]
        public void SameTextLoadsAsTheFileItCameFrom()
        {
            var path = Path.Combine(_directory, "station." + TopologySaverAndLoader.Ext);
            TopologySaverAndLoader.Save(path, TopologySamples.Valid());

            var fromFile = TopologySaverAndLoader.Load(path);
            var fromText = TopologySaverAndLoader.LoadFromJson(File.ReadAllText(path));

            Assert.Equal(fromFile.ColsCount, fromText.ColsCount);
            Assert.Equal(fromFile.RowsCount, fromText.RowsCount);
            Assert.Equal(fromFile.ServiceAreaBorderColIndex, fromText.ServiceAreaBorderColIndex);
            for (var y = 0; y < fromFile.RowsCount; y++)
            for (var x = 0; x < fromFile.ColsCount; x++)
                Assert.Equal(Name(fromFile.GetElement(x, y)), Name(fromText.GetElement(x, y)));
        }

        [Fact]
        public void TextWithAnUnknownElementCodeIsRefused()
        {
            var path = Path.Combine(_directory, "source.json");
            TopologySaverAndLoader.Save(path, TopologySamples.Valid());
            var tampered = File.ReadAllText(path).Replace("\"road\"", "\"motorway\"");

            Assert.NotEqual(File.ReadAllText(path), tampered);
            var error = Assert.Throws<InvalidDataException>(
                () => TopologySaverAndLoader.LoadFromJson(tampered, "tampered.json"));
            Assert.Contains("unknown element code", error.Message);
        }

        [Fact]
        public void TextThatIsNotADocumentNamesItsOrigin()
        {
            var error = Assert.Throws<InvalidDataException>(
                () => TopologySaverAndLoader.LoadFromJson("null", "station.json"));
            Assert.Contains("station.json does not contain a topology document", error.Message);
        }

        [Fact]
        public void MissingTextIsRefused()
        {
            Assert.Throws<ArgumentNullException>(() => TopologySaverAndLoader.LoadFromJson(null));
        }

        private string Rewrite(string from, string to)
        {
            var source = Path.Combine(_directory, "source.json");
            TopologySaverAndLoader.Save(source, TopologySamples.Valid());

            var original = File.ReadAllText(source);
            var tampered = original.Replace(from, to);
            Assert.NotEqual(original, tampered);

            var path = Path.Combine(_directory, "tampered.json");
            File.WriteAllText(path, tampered);
            return path;
        }

        private static int FuelTankVolume()
        {
            return FuelTank.MinVolumeInLiters;
        }

        private static string Name(IGasStationElement element)
        {
            return element == null ? "blank" : element.GetType().Name;
        }
    }
}
