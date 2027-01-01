using System;
using System.Collections.Generic;
using System.Text;

namespace GasStation.Data.Entities
{
    public class Fuel
    {
        // The name limit is a schema rule, declared once here and read both by the entity
        // configuration and by the service that writes a fuel.
        public const int MaxNameLength = 20;

        public int Id { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }


        public ICollection<Car> Cars { get; set; }

        public Fuel()
        {
            Cars = new HashSet<Car>();
        }
    }
}
