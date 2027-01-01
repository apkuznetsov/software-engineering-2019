using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GasStation.Data.Entities.Configurations
{
    class FuelConfiguration : IEntityTypeConfiguration<Fuel>
    {
        public void Configure(EntityTypeBuilder<Fuel> builder)
        {
            //----------Properties------------
            //Name
            builder
                .Property(f => f.Name)
                .IsRequired()
                .HasMaxLength(Fuel.MaxNameLength);

            //Price
            builder
                .Property(f => f.Price)
                .IsRequired();

        }
    }
}
