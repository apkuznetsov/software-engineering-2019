using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using GasStation.Bll.Services;
using GasStation.CommonLayer.Dto;
using GasStation.Data;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace GasStation.Tests
{
    // The services are the only way the front end reaches the database, so both the read and the
    // write path are executed here against a temporary SQLite file with the real migrations applied.
    public class ServiceTests : IDisposable
    {
        private readonly string _databaseFile;

        public ServiceTests()
        {
            _databaseFile = Path.Combine(Path.GetTempPath(),
                "gas-station-services-" + Guid.NewGuid().ToString("N") + ".db");

            using (var context = NewContext())
            {
                context.Database.Migrate();
            }
        }

        [Fact]
        public void CarServiceReportsCarsTogetherWithTheirFuelName()
        {
            var car = new CarService(NewContext).GetAllCars().Single();

            Assert.Equal("Ford Focus", car.Name);
            Assert.Equal(90, car.TankVolume);
            Assert.False(car.IsTruck);
            Assert.Equal("АИ-92", car.FuelTypeName);
        }

        [Fact]
        public void FuelServiceListsTheSeededReferenceBook()
        {
            var fuels = new FuelService(NewContext).GetAllFuels().ToList();

            Assert.Equal(8, fuels.Count);
            Assert.Equal(1, fuels[0].Id);
            Assert.Equal("АИ-92", fuels[0].Name);
        }

        [Fact]
        public async Task AddedFuelComesBackWithTheIdentifierAssignedByTheDatabase()
        {
            var service = new FuelService(NewContext);

            var added = await service.AddFuelAsync(new FuelDto { Name = " ДТ-10 ", Price = 55.40 });

            Assert.NotNull(added.Id);
            Assert.Equal("ДТ-10", added.Name);

            var read = await service.GetFuelByIdAsync(added.Id.Value);
            Assert.Equal("ДТ-10", read.Name);
            Assert.Equal(55.40, read.Price, 2);
        }

        [Fact]
        public async Task DeletedFuelStopsBeingReturned()
        {
            var service = new FuelService(NewContext);
            var added = await service.AddFuelAsync(new FuelDto { Name = "Временное", Price = 60.00 });

            Assert.True(await service.DeleteFuelAsync(added.Id.Value));
            Assert.False(await service.DeleteFuelAsync(added.Id.Value));
            Assert.Null(await service.GetFuelByIdAsync(added.Id.Value));
        }

        [Fact]
        public async Task FuelWithoutANameIsRejectedBeforeItReachesTheDatabase()
        {
            var service = new FuelService(NewContext);

            await Assert.ThrowsAsync<ArgumentException>(() => service.AddFuelAsync(new FuelDto { Name = "   ", Price = 10.0 }));
            await Assert.ThrowsAsync<ArgumentException>(() =>
                service.AddFuelAsync(new FuelDto { Name = "a fuel name longer than the schema allows", Price = 10.0 }));

            Assert.Equal(8, service.GetAllFuels().Count());
        }

        [Fact]
        public async Task SeededFuelCannotBeDeletedWhileThePresetCarRefersToIt()
        {
            var service = new FuelService(NewContext);

            await Assert.ThrowsAnyAsync<Exception>(() => service.DeleteFuelAsync(1));
            Assert.NotNull(await service.GetFuelByIdAsync(1));
        }

        private GasStationContext NewContext()
        {
            return new GasStationContext(DatabaseLocation.CreateOptions(_databaseFile));
        }

        public void Dispose()
        {
            foreach (var candidate in new[] { _databaseFile, _databaseFile + "-journal", _databaseFile + "-wal", _databaseFile + "-shm" })
            {
                try
                {
                    File.Delete(candidate);
                }
                catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
                {
                    // Leftovers in the system temp folder are not a test failure.
                }
            }
        }
    }
}
