using System;
using Microsoft.EntityFrameworkCore;

namespace GasStation.Data
{
    // Brings the database file in line with the model. The desktop front end calls this once at
    // startup, so a fresh clone works without anyone running the migration tool by hand; a test
    // calls the same thing with a factory pointing at a temporary file.
    public static class GasStationDatabase
    {
        public static void Migrate(Func<GasStationContext> newContext)
        {
            if (newContext == null) throw new ArgumentNullException(nameof(newContext));

            using (var context = newContext())
            {
                context.Database.Migrate();
            }
        }
    }
}
