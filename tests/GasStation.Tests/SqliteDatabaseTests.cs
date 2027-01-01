using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GasStation.Data;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace GasStation.Tests
{
    // Whether the schema can be applied to a real file, and whether the reference books arrive with
    // it, is not visible from a green build: both are executed here against a temporary SQLite file
    // that the test deletes.
    public class SqliteDatabaseTests : IDisposable
    {
        private readonly List<string> _tempPaths = new List<string>();
        private readonly string _databaseFile;

        public SqliteDatabaseTests()
        {
            _databaseFile = TempFile("gas-station-db");
        }

        [Fact]
        public void MigrateCreatesSchemaAndSeedsFuels()
        {
            using (var context = new GasStationContext(DatabaseLocation.CreateOptions(_databaseFile)))
            {
                context.Database.Migrate();

                Assert.True(File.Exists(_databaseFile), "the database file was not created");

                var fuels = context.Fuels.OrderBy(f => f.Id).ToList();
                Assert.Equal(8, fuels.Count);

                var regular = fuels.Single(f => f.Name == "АИ-92");
                Assert.Equal(42.30, regular.Price, 2);
                Assert.Equal(20.90, fuels.Single(f => f.Name == "Пропан").Price, 2);
            }
        }

        [Fact]
        public void MigrateLeavesNoPendingMigration()
        {
            using (var context = new GasStationContext(DatabaseLocation.CreateOptions(_databaseFile)))
            {
                context.Database.Migrate();

                var applied = context.Database.GetAppliedMigrations().ToList();
                Assert.Single(applied);
                Assert.EndsWith("_InitialSqlite", applied[0]);
                Assert.Empty(context.Database.GetPendingMigrations());
            }
        }

        [Fact]
        public void SeedCarIsLinkedToAnExistingFuel()
        {
            using (var context = new GasStationContext(DatabaseLocation.CreateOptions(_databaseFile)))
            {
                context.Database.Migrate();

                var car = context.Cars.Include(c => c.FuelType).Single();

                Assert.Equal("Ford Focus", car.Name);
                Assert.NotNull(car.FuelType);
                Assert.True(car.FuelType.Id >= 1 && car.FuelType.Id <= 8);
            }
        }

        [Fact]
        public void DataPathInAppSettingsWinsOverTheDefault()
        {
            var directory = Path.Combine(Path.GetTempPath(), "gas-station-settings-" + Guid.NewGuid().ToString("N"));
            var settingsFile = Path.Combine(directory, "appsettings.json");
            var databaseFile = Path.Combine(directory, "elsewhere", "station.db");
            _tempPaths.Add(directory);
            Directory.CreateDirectory(directory);

            File.WriteAllText(settingsFile,
                "{ \"Data\": { \"Path\": \"" + databaseFile.Replace("\\", "\\\\") + "\" } }");

            Assert.Equal(databaseFile, DatabaseLocation.DatabaseFile(settingsFile));
            Assert.True(Directory.Exists(Path.GetDirectoryName(databaseFile)),
                "the folder of a configured database is expected to be created");
        }

        [Fact]
        public void DefaultDatabaseFileIsUnderLocalData()
        {
            var file = DatabaseLocation.DatabaseFile();

            Assert.True(Path.IsPathRooted(file), "the resolved database file must be an absolute path");
            Assert.EndsWith(Path.Combine("data", "local", "gas-station.db"), file);
        }

        private string TempFile(string prefix)
        {
            var path = Path.Combine(Path.GetTempPath(), prefix + "-" + Guid.NewGuid().ToString("N") + ".db");
            _tempPaths.Add(path);
            return path;
        }

        public void Dispose()
        {
            foreach (var path in _tempPaths)
            {
                // SQLite keeps sidecar files next to the database while a pooled connection is alive.
                foreach (var candidate in new[] { path, path + "-journal", path + "-wal", path + "-shm" })
                {
                    TryDelete(() => File.Delete(candidate));
                }

                if (Directory.Exists(path))
                {
                    TryDelete(() => Directory.Delete(path, true));
                }
            }
        }

        private static void TryDelete(Action delete)
        {
            try
            {
                delete();
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
            {
                // Leftovers in the system temp folder are not a test failure.
            }
        }
    }
}
