using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using GasStation.Data.Entities;

namespace GasStation.Data.PresetData
{
    internal class FuelPreset
    {
        // Identifier of the ordinary petrol in the list below; the preset car refers to it by name.
        internal const int RegularPetrolId = 1;

        internal static IEnumerable<Fuel> GetPresetFuels()
        {
            int id = RegularPetrolId;
            return new List<Fuel>()
            {
                new Fuel() {Id = id++, Name = "АИ-92", Price = 42.30},
                new Fuel() {Id = id++, Name = "АИ-92+", Price = 43.30},
                new Fuel() { Id = id++, Name = "АИ-95", Price = 45.90 },
                new Fuel() { Id = id++, Name = "АИ-95+", Price = 46.90 },
                new Fuel() { Id = id++, Name = "АИ-98", Price = 48.10 },
                new Fuel() { Id = id++, Name = "АИ-100", Price = 51.80 },
                new Fuel() { Id = id++, Name = "ДТ", Price = 46.30},
                new Fuel() { Id = id++, Name = "Пропан", Price = 20.90}
            };
        }
    }
}
