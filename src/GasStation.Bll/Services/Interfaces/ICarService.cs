using System.Collections.Generic;
using GasStation.CommonLayer.Dto;

namespace GasStation.Bll.Services.Interfaces
{
    // The external contract consists only of GetAllCars: the model creates its cars itself, so the
    // other methods are not required for the program logic.
    public interface ICarService
    {
        IEnumerable<CarDto> GetAllCars();
    }
}
