using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GasStation.Bll.Services.Interfaces;
using GasStation.CommonLayer.Dto;
using GasStation.Data;
using GasStation.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace GasStation.Bll.Services
{
    // The fuel reference book. The desktop front end opens the database, reads or writes a few rows
    // and closes it again, so a context per operation keeps that lifetime explicit instead of
    // hanging a change tracker over the whole form.
    public class FuelService : IFuelService
    {
        private readonly Func<GasStationContext> _newContext;

        public FuelService(Func<GasStationContext> newContext)
        {
            _newContext = newContext ?? throw new ArgumentNullException(nameof(newContext));
        }

        public IEnumerable<FuelDto> GetAllFuels()
        {
            using (var context = _newContext())
            {
                return context.Fuels
                    .AsNoTracking()
                    .OrderBy(f => f.Id)
                    .Select(f => new FuelDto { Id = f.Id, Name = f.Name, Price = f.Price })
                    .ToList();
            }
        }

        public async Task<FuelDto> GetFuelByIdAsync(int fuelId)
        {
            using (var context = _newContext())
            {
                var fuel = await context.Fuels
                    .AsNoTracking()
                    .FirstOrDefaultAsync(f => f.Id == fuelId);

                return fuel == null ? null : ToDto(fuel);
            }
        }

        public async Task<FuelDto> AddFuelAsync(FuelDto fuelDto)
        {
            if (fuelDto == null) throw new ArgumentNullException(nameof(fuelDto));

            var name = fuelDto.Name == null ? null : fuelDto.Name.Trim();
            if (string.IsNullOrEmpty(name))
                throw new ArgumentException("a fuel needs a name", nameof(fuelDto));
            if (name.Length > Fuel.MaxNameLength)
                throw new ArgumentException("a fuel name is at most " + Fuel.MaxNameLength + " characters", nameof(fuelDto));

            using (var context = _newContext())
            {
                var fuel = new Fuel { Name = name, Price = fuelDto.Price };

                context.Fuels.Add(fuel);
                await context.SaveChangesAsync();

                // The identifier is assigned by the database, so it comes back on the same DTO.
                fuelDto.Id = fuel.Id;
                fuelDto.Name = name;

                return fuelDto;
            }
        }

        // A false answer means "there was no such fuel". A fuel that cars still refer to raises a
        // constraint error: the schema forbids removing a row the reference book depends on.
        public async Task<bool> DeleteFuelAsync(int fuelId)
        {
            using (var context = _newContext())
            {
                return await context.Fuels
                    .Where(f => f.Id == fuelId)
                    .ExecuteDeleteAsync() > 0;
            }
        }

        private static FuelDto ToDto(Fuel fuel)
        {
            return new FuelDto { Id = fuel.Id, Name = fuel.Name, Price = fuel.Price };
        }
    }
}
