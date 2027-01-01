using GasStation.Data.Entities;
using GasStation.Data.Entities.Configurations;
using GasStation.Data.PresetData;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace GasStation.Data
{
    public class GasStationContext : DbContext
    {
        // AddConsole() is obsolete on .NET 10; AddSimpleConsole() is its replacement.
        public static readonly ILoggerFactory ConsoleLoggerFactory =
            LoggerFactory.Create(builder => builder.AddSimpleConsole().SetMinimumLevel(LogLevel.Information));

        public GasStationContext()
        {
        }

        public GasStationContext(DbContextOptions<GasStationContext> options)
            : base(options)
        {
        }

        public DbSet<Fuel> Fuels { get; set; }
        public DbSet<Car> Cars { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // A host that supplied options — the application, or a test on a temporary file — has
            // already chosen the provider and the logging, and it must not be overridden here.
            if (optionsBuilder.IsConfigured)
            {
                return;
            }

            // The file location comes from appsettings.json ("Data:Path") instead of a hard-coded
            // SQL Server Express instance that no part of this repository could create or move.
            optionsBuilder
                .UseLoggerFactory(ConsoleLoggerFactory)
                .UseSqlite(DatabaseLocation.ConnectionString());
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new FuelConfiguration());
            modelBuilder.ApplyConfiguration(new CarConfiguration());

            modelBuilder.Entity<Fuel>().HasData
            (
                FuelPreset.GetPresetFuels()
            );

            modelBuilder.Entity<Car>().HasData
            (
                CarPreset.GetPresetCars()
            );
        }
    }
}
