using System.Collections.Generic;
using System.Threading.Tasks;
using GasStation.CommonLayer.Dto;

namespace GasStation.Bll.Services.Interfaces
{
    public interface IFuelService
    {
        IEnumerable<FuelDto> GetAllFuels();
        Task<FuelDto> GetFuelByIdAsync(int fuelId);
        Task<FuelDto> AddFuelAsync(FuelDto fuelDto);
        Task<bool> DeleteFuelAsync(int fuelId);
    }
}
