using System;
using GasStation.Core.Model;
using GasStationMs.App.Modeling.Models.Views;
using GasStation.Core.Modeling;
using GasStation.Core.TemplateElements;

namespace GasStationMs.App.Modeling
{
    internal static class ElementViewProducer
    {
        internal static CashCounterView CreateCashCounterView(string name, int currentCashVolume, int maxCashVolume)
        {
            return new CashCounterView(name, currentCashVolume, maxCashVolume);
        }

        internal static CarView CreateCarView( /*CarModel*/)
        {
            var id = 0;
            var name = "mycar";
            var tankVolume = 80;
            var fuelRemained = 20;
            FuelModel fuel = ModelSettings.Fuels[ModelSettings.RandomSource.Next(0, ModelSettings.Fuels.Count)];
            var isTruck = false;

            return new CarView(id, name, tankVolume, fuelRemained,
                fuel, isTruck);
        }

        internal static CollectorView CreateCollectorView()
        {
            var speedOfCashCollectingPerSecond = 10000;
            return new CollectorView(speedOfCashCollectingPerSecond);
        }

        public static RefuelerView CreateRefuelerView(FuelTankView fuelTank)
        {
            var speedOfRefillingPerSecond = 5000;
            return new RefuelerView(speedOfRefillingPerSecond)
            {
                FuelTank = fuelTank
            };
        }

        internal static FuelDispenserView CreateFuelDispenserView(string name, int speedOfFilling)
        {
            return new FuelDispenserView(name, speedOfFilling);
        }

        internal static FuelTankView CreateFuelTankView(string name, int volume, double currentFullness, FuelModel fuel)
        {
            return new FuelTankView(name, volume, currentFullness, fuel);
        }
    }
}
