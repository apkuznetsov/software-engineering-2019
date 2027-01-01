using GasStation.Core.TemplateElements;
namespace GasStationMs.App.Modeling.Models.Views
{
    public class RefuelerView
    {
        public int SpeedOfRefillingPerSecond { get; }
        public double SpeedOfRefillingPerTick { get; }
        public double FuelRemaining { get; private set; }
        public FuelTankView FuelTank { get; set; }

        public RefuelerView(int speedOfRefillingPerSecond)
        {
            SpeedOfRefillingPerSecond = speedOfRefillingPerSecond;
            // Since 20ms is 1 tick, 1second = 1000ms = 50 ticks
            SpeedOfRefillingPerTick = (double)speedOfRefillingPerSecond / 50;

            FuelRemaining = 30000;
        }

        public void RefillFuelTank()
        {
            FuelTank.CurrentFullness += SpeedOfRefillingPerTick;
            FuelRemaining -= SpeedOfRefillingPerTick;
        }

        public void ReturnFuelFromFuelTank(double fuelSurplus)
        {
            FuelTank.CurrentFullness = FuelTank.Volume;
            FuelRemaining += fuelSurplus;
        }
    }
}
