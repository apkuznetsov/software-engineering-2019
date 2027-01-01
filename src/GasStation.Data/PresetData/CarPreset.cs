using System;
using System.Collections.Generic;
using System.Text;
using GasStation.Data.Entities;

namespace GasStation.Data.PresetData
{
    class CarPreset
    {
        public static IEnumerable<Car> GetPresetCars()
        {
            int id = 1;

            // Seed rows belong to the model, so they must not be random: the fuel used to be picked
            // with new Random(), which made the EF model different on every build and stopped
            // Migrate() with PendingModelChangesWarning.
            return new List<Car>()
            {
                new Car {Id = id++, Name = "Ford Focus", TankVolume = 90, FuelTypeId = FuelPreset.RegularPetrolId, IsTruck = false}
            };
        }
    }
}
