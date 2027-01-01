using System;
using System.Linq;
using GasStation.Core.DistributionLaws;
using GasStation.Core.Model;
using GasStation.Core.Modeling;
using GasStation.Core.Models;
using GasStation.Core.TemplateElements;
using Xunit;

namespace GasStation.Tests
{
    // A run over the domain objects: the vehicles come from the arrival law, they drive on the ground
    // the validator calls drivable, they buy litres at the declared pump rate and pay the declared
    // price, and the two level-triggered calls happen when the classes say they must.
    public class StationRunTests
    {
        private const int Seed = 42;

        [Fact]
        public void TheSameSeedReplaysTheSameRun()
        {
            var first = Run(300);
            var second = Run(300);

            Assert.Equal(first.Stats.Entered, second.Stats.Entered);
            Assert.Equal(first.Stats.Refuelled, second.Stats.Refuelled);
            Assert.Equal(first.Stats.LitresSold, second.Stats.LitresSold);
            Assert.Equal(first.Stats.RublesSold, second.Stats.RublesSold);
            Assert.Equal(first.Log.ToArray(), second.Log.ToArray());
        }

        [Fact]
        public void RefuellingDrainsATankAndFillsTheCounter()
        {
            var topology = TopologySamples.Valid();
            var untouched = Tanks(topology).Single().OccupiedVolume;

            var run = NewRun(topology);
            for (var tick = 0; tick < 3000 && run.Counter.CashInRubles == 0; tick++) run.Tick();

            Assert.True(run.Stats.Refuelled >= 1, "no vehicle was served in 3000 seconds");
            Assert.True(run.Tanks[0].OccupiedVolume < run.Tanks[0].Volume, "the run tank did not give away fuel");
            Assert.True(run.Counter.CashInRubles > 0, "the counter stayed empty");
            Assert.True(run.Stats.RublesSold >= run.Counter.CashInRubles, "revenue booked less than what the desk holds");
            Assert.Equal(untouched, Tanks(topology).Single().OccupiedVolume);
            Assert.Equal(0, CounterOf(topology).CashInRubles);
        }

        [Fact]
        public void AnEmptyTankBringsTheTankerBeforeTheNextSale()
        {
            var topology = TopologySamples.Valid();
            var sourceTank = Tanks(topology).Single();
            sourceTank.OccupiedVolume = 0;

            var run = NewRun(topology);
            for (var tick = 0; tick < 600 && run.Stats.TankerVisits == 0; tick++) run.Tick();

            Assert.Equal(1, run.Stats.TankerVisits);
            Assert.Equal(run.Tanks[0].Volume, run.Tanks[0].OccupiedVolume);
            Assert.Equal(0, sourceTank.OccupiedVolume);
            Assert.Contains(run.Log, line => line.Contains("tanker is called"));
        }

        [Fact]
        public void ATankerComesWhenATankFallsToItsCriticalLevel()
        {
            var run = NewRun(TopologySamples.Valid());
            var tank = run.Tanks[0];
            tank.OccupiedVolume = tank.CriticalVolume;
            for (var tick = 0; tick < 600 && run.Stats.TankerVisits == 0; tick++) run.Tick();

            Assert.Equal(1, run.Stats.TankerVisits);
            Assert.Equal(tank.Volume, tank.OccupiedVolume);
            Assert.Contains(run.Log, line => line.Contains("tanker is called"));
        }

        [Fact]
        public void TheCounterIsEmptiedWhenItReachesItsLimit()
        {
            var run = NewRun(TopologySamples.Valid());
            var counter = run.Counter;
            counter.CashInRubles = CashCounter.MaxCashInRubles;
            for (var tick = 0; tick < 600 && run.Stats.CollectorVisits == 0; tick++) run.Tick();

            Assert.Equal(1, run.Stats.CollectorVisits);
            Assert.Equal(0, counter.CashInRubles);
            Assert.True(run.Stats.RublesSold > 0 || counter.CashInRubles == 0);
            Assert.Contains(run.Log, line => line.Contains("collection car is called"));
        }

        [Fact]
        public void ARunNeverTouchesTheStationItWasGiven()
        {
            var topology = TopologySamples.Valid();
            var tank = Tanks(topology).Single();
            tank.OccupiedVolume = tank.Volume - 1;

            var run = NewRun(topology);
            for (var tick = 0; tick < 200; tick++) run.Tick();

            Assert.Equal(tank.Volume - 1, tank.OccupiedVolume);
            Assert.NotSame(tank, run.Tanks[0]);
        }

        [Fact]
        public void ACarThatCannotWaitAnyLongerLeavesWithoutBuying()
        {
            var cells = TopologySamples.Cells();

            cells[0, 5] = new FuelTank();
            cells[2, 5] = new FuelTank();
            cells[1, 4] = new FuelTank();
            cells[1, 6] = new FuelTank();

            var run = NewRun(TopologySamples.From(cells));
            for (var tick = 0; tick < 1200; tick++) run.Tick();

            Assert.Equal(0, run.Stats.Refuelled);
            Assert.True(run.Stats.TurnedAway > 0, "nobody gave up and left");

            // With a car arriving every two seconds and patience of 120 seconds, the queue at the entry
            // is bounded by sixty: waiting that keeps growing would mean nobody ever leaves.
            var waiting = run.Stats.WaitingForAPump;
            Assert.True(waiting <= 61, "the entry queue is unbounded: " + waiting);
            Assert.True(run.Stats.Entered > waiting, "no vehicle ever got out of the queue");
        }

        [Fact]
        public void ASealedPumpIsNeverAssigned()
        {
            var cells = TopologySamples.Cells();

            cells[0, 5] = new FuelTank();
            cells[2, 5] = new FuelTank();
            cells[1, 4] = new FuelTank();
            cells[1, 6] = new FuelTank();

            var topology = TopologySamples.From(cells);
            var run = NewRun(topology);
            for (var tick = 0; tick < 600; tick++) run.Tick();

            Assert.Equal(0, run.Stats.Refuelled);
        }

        private static StationRun Run(int ticks)
        {
            var run = NewRun(TopologySamples.Valid());
            for (var tick = 0; tick < ticks; tick++) run.Tick();

            return run;
        }

        private static StationRun NewRun(GasStation.Core.Topology.Topology topology)
        {
            var flow = new TrafficFlow(new DeterminedDistribution(TrafficFlow.MinParamForDeterminedFlow), 0.9);

            return new StationRun(topology, flow, new SeededRandomSource(Seed), new[] { Fuel() });
        }

        private static FuelModel Fuel() => new FuelModel(1, "АИ-92", 42.9);

        private static System.Collections.Generic.List<FuelTank> Tanks(GasStation.Core.Topology.Topology topology)
        {
            var found = new System.Collections.Generic.List<FuelTank>();

            for (var y = 0; y < topology.RowsCount; y++)
            {
                for (var x = 0; x < topology.ColsCount; x++)
                {
                    if (topology.GetElement(x, y) is FuelTank tank) found.Add(tank);
                }
            }

            return found;
        }

        private static CashCounter CounterOf(GasStation.Core.Topology.Topology topology)
        {
            for (var y = 0; y < topology.RowsCount; y++)
            {
                for (var x = 0; x < topology.ColsCount; x++)
                {
                    if (topology.GetElement(x, y) is CashCounter counter) return counter;
                }
            }

            throw new InvalidOperationException("the sample carries no cash counter");
        }
    }
}
