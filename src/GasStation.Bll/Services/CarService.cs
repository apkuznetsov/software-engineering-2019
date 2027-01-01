using System;
using System.Collections.Generic;
using System.Linq;
using GasStation.Bll.Services.Interfaces;
using GasStation.CommonLayer.Dto;
using GasStation.Data;
using Microsoft.EntityFrameworkCore;

namespace GasStation.Bll.Services
{
    // The car reference book, read only: the model draws cars from its own presets and never
    // writes them back, which is why the interface has exactly this one method.
    public class CarService : ICarService
    {
        private readonly Func<GasStationContext> _newContext;

        public CarService(Func<GasStationContext> newContext)
        {
            _newContext = newContext ?? throw new ArgumentNullException(nameof(newContext));
        }

        public IEnumerable<CarDto> GetAllCars()
        {
            using (var context = _newContext())
            {
                // The fuel name comes from the projection, so the database resolves the link.
                return context.Cars
                    .AsNoTracking()
                    .OrderBy(c => c.Id)
                    .Select(c => new CarDto
                    {
                        Id = c.Id,
                        Name = c.Name,
                        TankVolume = c.TankVolume,
                        IsTruck = c.IsTruck,
                        FuelTypeName = c.FuelType.Name
                    })
                    .ToList();
            }
        }
    }
}
