using System;
using System.Collections.Generic;
using GasStation.Core.Model;
using GasStation.Core.Models;
namespace GasStation.Core.Modeling
{
    public static class ModelSettings
    {
        public static List<FuelModel> Fuels { get; private set; }

        // One source of randomness for a run: the laws, the views and the car creators draw from it
        // instead of each building a generator of its own.
        public static IRandomSource RandomSource { get; } = new SeededRandomSource(Environment.TickCount);

        // The seed the current run uses. A start without an explicit seed keeps the old behaviour of a
        // different run every time, but reports which seed produced it, so the run can be replayed.
        public static int Seed
        {
            get { return RandomSource.Seed; }
        }

        public static void SetUpModelSettings(TrafficFlow trafficFlow)
        {
            SetUpModelSettings(trafficFlow, Environment.TickCount);
        }

        public static void SetUpModelSettings(TrafficFlow trafficFlow, int seed)
        {
            TrafficFlow = trafficFlow;
            Fuels = new List<FuelModel>();
            RandomSource.Reseed(seed);
        }

        public static TrafficFlow TrafficFlow { get; set; }

        public static void AddUniqueFuel(FuelModel fuel)
        {
            if (!Fuels.Contains(fuel))
            {
                Fuels.Add(fuel);
            }
        }
    }
}
