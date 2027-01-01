using System;
using System.Collections.Generic;
using System.Text;

namespace GasStation.CommonLayer.Dto
{
    public class CarDto
    {
        public int? Id { get; set; }
        public string Name { get; set; }
        public int TankVolume { get; set; }
        public bool IsTruck { get; set; }
        public string FuelTypeName { get; set; }
    }
}
