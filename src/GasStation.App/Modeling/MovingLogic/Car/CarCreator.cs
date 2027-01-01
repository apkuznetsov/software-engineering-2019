using System;
using GasStation.Core.Modeling;
using GasStation.Core.Models;

namespace GasStationMs.App.Modeling.MovingLogic.Car
{
    internal static class CarCreator
    {
        internal static void SpawnCar( /*CarModel carModel*/)
        {
            var carView = ElementViewProducer.CreateCarView( /*carModel*/);
            var car = ElementPictureBoxProducer.CreateCarPictureBox(carView);

            // Some Distribution law here
            if (ModelSettings.RandomSource.NextDouble() <= ModelSettings.TrafficFlow.ProbabilityOfStoppingAtGasStation)
            {
                car.IsGoesFilling = true;
            }


            if (!car.IsGoesFilling)
            {
                car.AddDestinationPoint(DestinationPointsDefiner.LeavePointNoFilling);
            }
        }

        internal static void SpawnCollector()
        {
            var collectorView = ElementViewProducer.CreateCollectorView();
            ElementPictureBoxProducer.CreateCollectorPictureBox(collectorView);
        }
    }
}
