using System;
using System.Collections.Generic;
using System.Linq;
using GasStation.Core.Geometry;
using GasStation.Core.Model;
using GasStation.Core.Models;
using GasStation.Core.TemplateElements;
using GasStation.Core.Topology;

namespace GasStation.Core.Modeling
{
    public enum VehicleKind
    {
        Car,
        Truck,
        Tanker,
        Collector,
    }

    public enum VehicleStage
    {
        WaitingForAPump,
        DrivingToPump,
        Refuelling,
        DrivingToCashier,
        Paying,
        DrivingOut,
        Gone,
        PassingThrough,
        DrivingToTank,
        Filling,
    }

    // A vehicle of a run: where it stands, where it is going, and how much fuel it is buying.
    public sealed class Vehicle
    {
        public Vehicle(int id, VehicleKind kind, int capacityInLitres)
        {
            Id = id;
            Kind = kind;
            CapacityInLitres = capacityInLitres;
            NeededInLitres = capacityInLitres;
        }

        public int Id { get; }

        public VehicleKind Kind { get; }

        public VehicleStage Stage { get; internal set; }

        public Point2D Position { get; internal set; }

        public int CapacityInLitres { get; }

        public int NeededInLitres { get; internal set; }

        public int TakenInLitres { get; internal set; }

        public double PricePerLitre { get; internal set; }

        public FuelModel Fuel { get; internal set; }

        public int PumpIndex { get; internal set; } = -1;

        public int SecondsLeft { get; internal set; }

        // How long this vehicle has been standing at the entry without a pump.
        public int WaitedSeconds { get; internal set; }

        internal double PendingLitres { get; set; }

        internal List<Point2D> Route { get; set; }

        internal int RouteIndex { get; set; }

        public int CostInRubles => (int)Math.Round(TakenInLitres * PricePerLitre, MidpointRounding.AwayFromZero);
    }

    public readonly struct RunStats
    {
        public int Seconds { get; internal init; }

        public int Entered { get; internal init; }

        public int PassedThrough { get; internal init; }

        public int Refuelled { get; internal init; }

        public int LitresSold { get; internal init; }

        public int RublesSold { get; internal init; }

        public int TankerVisits { get; internal init; }

        public int CollectorVisits { get; internal init; }

        public int WaitingForAPump { get; internal init; }

        public int OnStation { get; internal init; }

        public int TurnedAway { get; internal init; }
    }

    // A run of the station, second by second, over the domain objects the desktop application and the
    // command line use: the same tanks, pumps and cash counter, the same arrival law, the same ground a
    // car may drive on.
    //
    // Two numbers here do not come from the 2019 code, and the code says so rather than hiding it. The
    // fuel-tank sizes of the vehicles (50-100 litres for a car, 125-600 for a truck) come from the 2019
    // specification, which the code of that year never enforced: the model moved pictures, not litres.
    // The speed of one cell per second is a scale chosen so that a run can be watched; the 2019 movement
    // was pixel based and had no cell clock at all. Everything else - the arrival law, the stopping
    // probability, the pump rate, the 15 % refuelling trigger and the cash limit - is read from the
    // classes that declare them.
    public sealed class StationRun
    {
        public const int CarTankMinLitres = 50;
        public const int CarTankMaxLitres = 100;
        public const int TruckTankMinLitres = 125;
        public const int TruckTankMaxLitres = 600;
        public const int SecondsPerCell = 1;
        private const int SecondsToPay = 10;

        // The 2019 desktop view called the collection car above 90 % of the desk limit
        // (CashCounterView.WhenDrawMoneyInPercentage), not at 100 %; the run keeps that number.
        private const int CollectionTriggerInPercent = 90;

        private readonly GasStation.Core.Topology.Topology topology;
        private readonly TrafficFlow trafficFlow;
        private readonly IRandomSource source;
        private readonly List<FuelModel> catalogue;
        private readonly List<Vehicle> vehicles = new List<Vehicle>();
        private readonly List<string> log = new List<string>();
        private readonly List<Point2D> pumpPositions = new List<Point2D>();
        private readonly Dictionary<int, Point2D> pumpServingCell = new Dictionary<int, Point2D>();
        private readonly List<FuelTank> tanks = new List<FuelTank>();
        private readonly List<bool> pumpBusy = new List<bool>();

        private bool hasEntry;
        private bool hasExit;
        private Point2D entry;
        private Point2D exit;
        private Point2D cashier;
        private Point2D? cashierServingCell;
        private readonly Dictionary<int, FuelTank> tanksByCell = new Dictionary<int, FuelTank>();
        private bool[,] reachable;
        private double nextArrivalInSeconds;
        private int seconds;
        private int nextId = 1;
        private int entered;
        private int passedThrough;
        private int refuelled;
        private int litresSold;
        private int rublesSold;
        private int tankerVisits;
        private int collectorVisits;
        private int turnedAway;

        public StationRun(GasStation.Core.Topology.Topology topology, TrafficFlow trafficFlow, IRandomSource source, IEnumerable<FuelModel> catalogue)
        {
            if (topology == null) throw new ArgumentNullException(nameof(topology));

            // A run spends fuel and takes money, so it works on its own copy: the station the caller
            // holds is left exactly as it was, and the same sample can be restarted a hundred times.
            this.topology = Clone(topology);
            this.trafficFlow = trafficFlow ?? throw new ArgumentNullException(nameof(trafficFlow));
            this.source = source ?? throw new ArgumentNullException(nameof(source));
            this.catalogue = (catalogue ?? Enumerable.Empty<FuelModel>()).Where(fuel => fuel != null).ToList();

            if (this.catalogue.Count == 0) throw new ArgumentException("a run needs at least one fuel", nameof(catalogue));

            SetUp();
        }

        public IReadOnlyList<Vehicle> Vehicles => vehicles;

        public IReadOnlyList<string> Log => log;

        public int Seconds => seconds;

        public IReadOnlyList<FuelModel> Fuels => catalogue;

        public RunStats Stats => new RunStats
        {
            Seconds = seconds,
            Entered = entered,
            PassedThrough = passedThrough,
            Refuelled = refuelled,
            LitresSold = litresSold,
            RublesSold = rublesSold,
            TankerVisits = tankerVisits,
            CollectorVisits = collectorVisits,
            WaitingForAPump = vehicles.Count(vehicle => vehicle.Stage == VehicleStage.WaitingForAPump),
            TurnedAway = turnedAway,
            OnStation = vehicles.Count(vehicle => vehicle.Stage != VehicleStage.Gone),
        };

        public CashCounter Counter { get; private set; }

        // The 2019 specification had the highway next to the station, outside the editable grid, and the
        // desktop front end spawned its cars there. The run keeps that: vehicles appear one row below the
        // grid and disappear there again, so a driver is never born on the entry cell.
        public Point2D Approach => new Point2D(entry.X, topology.RowsCount);

        public Point2D Departure => new Point2D(exit.X, topology.RowsCount);

        private static GasStation.Core.Topology.Topology Clone(GasStation.Core.Topology.Topology source)
        {
            var cells = new IGasStationElement[source.RowsCount, source.ColsCount];

            for (var y = 0; y < source.RowsCount; y++)
            {
                for (var x = 0; x < source.ColsCount; x++) cells[y, x] = Copy(source.GetElement(x, y));
            }

            return new GasStation.Core.Topology.Topology(cells, source.ServiceAreaBorderColIndex);
        }

        private static IGasStationElement Copy(IGasStationElement element)
        {
            switch (element)
            {
                case FuelTank tank:
                    return new FuelTank
                    {
                        Volume = tank.Volume,
                        OccupiedVolume = tank.OccupiedVolume,
                        Fuel = tank.Fuel == null ? null : new FuelModel(tank.Fuel.Id, tank.Fuel.Name, tank.Fuel.Price),
                    };
                case FuelDispenser pump:
                    return new FuelDispenser { FuelFeedRateInLitersPerMinute = pump.FuelFeedRateInLitersPerMinute };
                case CashCounter counter:
                    return new CashCounter { CashInRubles = counter.CashInRubles };
                case Road road: return new Road();
                case ServiceArea area: return new ServiceArea();
                case Entry entry: return new Entry();
                case Exit exit: return new Exit();
                default: return null;
            }
        }

        public IReadOnlyList<FuelTank> Tanks => tanks;

        public IReadOnlyList<FuelDispenser> Pumps => pumpPositions
            .Select(position => (FuelDispenser)topology.GetElement(position))
            .ToList();

        // One simulated second: arrivals first, then the vehicles move, then the helpers are called.
        public void Tick()
        {
            seconds++;

            if (seconds >= nextArrivalInSeconds) Arrive();

            foreach (var vehicle in vehicles.ToArray()) Step(vehicle);

            vehicles.RemoveAll(vehicle => vehicle.Stage == VehicleStage.Gone);

            CallHelpersIfTheStationNeedsThem();
        }

        private void SetUp()
        {
            var positions = new List<Point2D>();

            for (var y = 0; y < topology.RowsCount; y++)
            {
                for (var x = 0; x < topology.ColsCount; x++)
                {
                    switch (topology.GetElement(x, y))
                    {
                        case Entry found:
                            entry = new Point2D(x, y);
                            hasEntry = true;
                            break;
                        case Exit found:
                            exit = new Point2D(x, y);
                            hasExit = true;
                            break;
                        case FuelDispenser found:
                            positions.Add(new Point2D(x, y));
                            break;
                        case FuelTank tank:
                            tanks.Add(tank);
                            tanksByCell[y * 1000 + x] = tank;
                            break;
                        case CashCounter counter:
                            Counter = counter;
                            cashier = new Point2D(x, y);
                            break;
                    }
                }
            }

            if (!hasEntry || !hasExit) throw new ArgumentException("a run needs an entry and an exit", nameof(topology));

            pumpPositions.AddRange(positions.OrderBy(position => position.Y).ThenBy(position => position.X));

            reachable = GridRoute.ReachableFrom(topology, entry);

            for (var index = 0; index < pumpPositions.Count; index++)
            {
                pumpBusy.Add(false);
                var serving = GridRoute.ServingCell(topology, reachable, pumpPositions[index]);
                if (serving.HasValue) pumpServingCell[index] = serving.Value;
            }

            cashierServingCell = GridRoute.ServingCell(topology, reachable, cashier);

            nextArrivalInSeconds = NextGapInSeconds();
        }

        private double NextGapInSeconds()
        {
            var gap = trafficFlow.TimeBetweenCars;

            if (double.IsNaN(gap) || double.IsInfinity(gap)) return SecondsPerCell;
            if (gap < SecondsPerCell) return SecondsPerCell;

            return gap;
        }

        private void Arrive()
        {
            nextArrivalInSeconds = seconds + NextGapInSeconds();

            var truck = source.Next(0, 2) == 1;
            var minimum = truck ? TruckTankMinLitres : CarTankMinLitres;
            var maximum = truck ? TruckTankMaxLitres : CarTankMaxLitres;
            var capacity = source.Next(minimum, maximum + 1);

            var vehicle = new Vehicle(nextId++, truck ? VehicleKind.Truck : VehicleKind.Car, capacity)
            {
                Position = Approach,
                Stage = VehicleStage.WaitingForAPump,
            };

            // The 2019 interface asked for fuel in 5 % steps while a car drove; the run draws one gap
            // per vehicle at the entrance, between a half and a full tank.
            vehicle.NeededInLitres = (int)Math.Round(capacity * (0.5 + 0.4 * source.NextDouble()));

            if (source.NextDouble() > trafficFlow.ProbabilityOfStoppingAtGasStation)
            {
                vehicle.Stage = VehicleStage.PassingThrough;
                vehicle.Route = WithApproach(GridRoute.Path(topology, entry, exit));
                vehicle.Position = Approach;
                vehicle.RouteIndex = 0;
                passedThrough++;
                vehicles.Add(vehicle);
                return;
            }

            entered++;

            if (!AssignAPump(vehicle))
            {
                log.Add(seconds + "s: vehicle " + vehicle.Id + " waits for a free pump");
            }

            vehicles.Add(vehicle);
        }

        private bool AssignAPump(Vehicle vehicle)
        {
            var wanted = catalogue[source.Next(0, catalogue.Count)];

            for (var index = 0; index < pumpPositions.Count; index++)
            {
                if (pumpBusy[index]) continue;
                if (!pumpServingCell.ContainsKey(index)) continue;
                if (!HasFuelFor(wanted)) continue;

                var start = InsideGrid(vehicle.Position) ? vehicle.Position : entry;
                var route = GridRoute.Path(topology, start, pumpServingCell[index]);
                if (route == null) continue;

                pumpBusy[index] = true;
                vehicle.PumpIndex = index;
                vehicle.Fuel = wanted;
                vehicle.PricePerLitre = wanted.Price;
                vehicle.Stage = VehicleStage.DrivingToPump;
                vehicle.Route = route;
                vehicle.RouteIndex = InsideGrid(vehicle.Position) ? 0 : -1;

                return true;
            }

            return false;
        }

        private bool HasFuelFor(FuelModel wanted)
        {
            return tanks.Any(tank => tank.Fuel != null
                                                    && string.Equals(tank.Fuel.Name.Trim(), wanted.Name.Trim(), StringComparison.OrdinalIgnoreCase)
                                                    && tank.OccupiedVolume > 0);
        }

        private FuelTank TankWithFuel(FuelModel wanted)
        {
            return tanks
                .Where(tank => tank.Fuel != null
                               && string.Equals(tank.Fuel.Name.Trim(), wanted.Name.Trim(), StringComparison.OrdinalIgnoreCase)
                               && tank.OccupiedVolume > 0)
                .OrderByDescending(tank => tank.OccupiedVolume)
                .FirstOrDefault();
        }

        private void Step(Vehicle vehicle)
        {
            switch (vehicle.Stage)
            {
                case VehicleStage.DrivingToPump:
                case VehicleStage.DrivingToCashier:
                case VehicleStage.DrivingToTank:
                case VehicleStage.DrivingOut:
                case VehicleStage.PassingThrough:
                    MoveAlongRoute(vehicle);
                    break;

                case VehicleStage.Refuelling:
                    Refuel(vehicle);
                    break;

                case VehicleStage.Paying:
                    if (--vehicle.SecondsLeft > 0) break;
                    Pay(vehicle);
                    break;

                case VehicleStage.WaitingForAPump:
                    vehicle.WaitedSeconds++;

                    if (AssignAPump(vehicle))
                    {
                        log.Add(seconds + "s: vehicle " + vehicle.Id + " is sent to a pump");
                        break;
                    }

                    if (vehicle.WaitedSeconds > PatienceInSeconds) TurnAway(vehicle);
                    break;
            }
        }

        private void MoveAlongRoute(Vehicle vehicle)
        {
            if (vehicle.Route == null || vehicle.RouteIndex >= vehicle.Route.Count - 1)
            {
                FinishTheRoad(vehicle);
                return;
            }

            vehicle.RouteIndex++;
            vehicle.Position = vehicle.Route[vehicle.RouteIndex];

            if (vehicle.RouteIndex == vehicle.Route.Count - 1) FinishTheRoad(vehicle);
        }

        private void FinishTheRoad(Vehicle vehicle)
        {
            switch (vehicle.Stage)
            {
                case VehicleStage.DrivingToPump:
                    var pump = (FuelDispenser)topology.GetElement(PumpCell(vehicle));
                    vehicle.NeededInLitres = Math.Min(vehicle.NeededInLitres, AvailableIn(vehicle.Fuel));
                    vehicle.SecondsLeft = vehicle.NeededInLitres <= 0
                        ? 0
                        : (int)Math.Ceiling(vehicle.NeededInLitres / (double)pump.FuelFeedRateInLitersPerMinute * 60);
                    vehicle.Stage = vehicle.SecondsLeft == 0 ? VehicleStage.DrivingToCashier : VehicleStage.Refuelling;

                    if (vehicle.Stage == VehicleStage.DrivingToCashier)
                    {
                        ReleasePump(vehicle);
                        WalkToCashier(vehicle);
                    }
                    if (vehicle.Stage == VehicleStage.Refuelling)
                    {
                        log.Add(seconds + "s: vehicle " + vehicle.Id + " refuels " + vehicle.NeededInLitres
                                + " l at " + pump.FuelFeedRateInLitersPerMinute + " l/min");
                    }

                    break;

                case VehicleStage.DrivingToCashier:
                    if (vehicle.Kind == VehicleKind.Collector)
                    {
                        CollectMoney(vehicle);
                        break;
                    }

                    vehicle.Stage = VehicleStage.Paying;
                    vehicle.SecondsLeft = SecondsToPay;
                    break;

                case VehicleStage.DrivingToTank:
                    FillTheTank(vehicle);
                    break;

                case VehicleStage.DrivingOut:
                    vehicle.Stage = VehicleStage.Gone;
                    ReleasePump(vehicle);
                    log.Add(seconds + "s: vehicle " + vehicle.Id + " leaves, " + vehicle.TakenInLitres + " l for "
                            + vehicle.CostInRubles + " rubles");
                    break;

                case VehicleStage.PassingThrough:
                    vehicle.Stage = VehicleStage.Gone;
                    break;
            }
        }

        private Point2D PumpCell(Vehicle vehicle)
        {
            return vehicle.PumpIndex >= 0 && vehicle.PumpIndex < pumpPositions.Count
                ? pumpPositions[vehicle.PumpIndex]
                : entry;
        }

        private int AvailableIn(FuelModel fuel)
        {
            var tank = TankWithFuel(fuel);

            return tank == null ? 0 : tank.OccupiedVolume;
        }

        private void Refuel(Vehicle vehicle)
        {
            var pump = (FuelDispenser)topology.GetElement(PumpCell(vehicle));
            var tank = TankWithFuel(vehicle.Fuel);

            vehicle.PendingLitres += pump.FuelFeedRateInLitersPerMinute / 60.0;
            var litres = (int)Math.Floor(vehicle.PendingLitres);
            vehicle.PendingLitres -= litres;

            if (tank == null)
            {
                log.Add(seconds + "s: vehicle " + vehicle.Id + " ran out of " + vehicle.Fuel.Name + " at the pump");
                vehicle.Stage = VehicleStage.DrivingToCashier;
                WalkToCashier(vehicle);
                return;
            }

            litres = Math.Min(litres, Math.Min(vehicle.NeededInLitres, tank.OccupiedVolume));
            if (litres > 0)
            {
                vehicle.TakenInLitres += litres;
                vehicle.NeededInLitres -= litres;
                tank.OccupiedVolume -= litres;
            }

            vehicle.SecondsLeft--;

            if (vehicle.NeededInLitres <= 0 || vehicle.SecondsLeft <= 0)
            {
                litresSold += vehicle.TakenInLitres;
                refuelled++;
                vehicle.Stage = VehicleStage.DrivingToCashier;
                ReleasePump(vehicle);
                WalkToCashier(vehicle);
            }
        }

        private void WalkToCashier(Vehicle vehicle)
        {
            if (!cashierServingCell.HasValue)
            {
                vehicle.Stage = VehicleStage.DrivingOut;
                vehicle.Route = WithDeparture(GridRoute.Path(topology, InsideGrid(vehicle.Position) ? vehicle.Position : entry, exit));
                vehicle.RouteIndex = 0;
                return;
            }

            vehicle.Route = GridRoute.Path(topology, vehicle.Position, cashierServingCell.Value);
            vehicle.RouteIndex = 0;
            vehicle.Stage = vehicle.Route == null ? VehicleStage.DrivingOut : VehicleStage.DrivingToCashier;
        }

        private void Pay(Vehicle vehicle)
        {
            var cost = vehicle.CostInRubles;
            var room = CashCounter.MaxCashInRubles - Counter.CashInRubles;

            // The desk cannot hold more than its declared limit, so a payment larger than the free space
            // is booked in full as revenue and only partly left in the cash counter. The 2019 code emptied
            // the counter earlier still: the collection car was called above 90 % of the limit.
            Counter.CashInRubles += Math.Min(cost, room);
            rublesSold += cost;
            vehicle.Stage = VehicleStage.DrivingOut;
            vehicle.Route = WithDeparture(GridRoute.Path(topology, InsideGrid(vehicle.Position) ? vehicle.Position : entry, exit));
            vehicle.RouteIndex = 0;

            log.Add(seconds + "s: vehicle " + vehicle.Id + " pays " + cost + " rubles"
                    + (cost > room ? " (" + (cost - room) + " collected at once, the desk holds " + CashCounter.MaxCashInRubles + ")" : string.Empty));
        }

        private void FillTheTank(Vehicle vehicle)
        {
            if (vehicle.Route == null || vehicle.RouteIndex < vehicle.Route.Count - 1) return;

            var adjacent = NearestTank(vehicle.Position);
            if (adjacent == null)
            {
                vehicle.Stage = VehicleStage.Gone;
                return;
            }

            adjacent.OccupiedVolume = adjacent.Volume;
            tankerVisits++;
            vehicle.Stage = VehicleStage.DrivingOut;
            vehicle.Route = WithDeparture(GridRoute.Path(topology, vehicle.Position, exit));
            vehicle.RouteIndex = 0;

            log.Add(seconds + "s: tanker fills the tank up to " + adjacent.Volume + " l");
        }

        private void CollectMoney(Vehicle vehicle)
        {
            if (vehicle.Route == null || vehicle.RouteIndex < vehicle.Route.Count - 1) return;

            Counter.CashInRubles = 0;
            collectorVisits++;
            vehicle.Stage = VehicleStage.DrivingOut;
            vehicle.Route = WithDeparture(GridRoute.Path(topology, vehicle.Position, exit));
            vehicle.RouteIndex = 0;

            log.Add(seconds + "s: collection car empties the counter");
        }

        private FuelTank NearestTank(Point2D cell)
        {
            foreach (var next in GridRoute.Neighbours(topology, cell))
            {
                if (topology.GetElement(next) is FuelTank tank) return tank;
            }

            return null;
        }

        // A driver does not queue forever. The 2019 code never had to decide this - its cars were
        // spawned only when the station could take them - so the patience is a choice of this run,
        // stated here rather than hidden in the loop.
        private const int PatienceInSeconds = 120;

        private void TurnAway(Vehicle vehicle)
        {
            var route = WithDeparture(GridRoute.Path(topology, InsideGrid(vehicle.Position) ? vehicle.Position : entry, exit));
            if (route == null)
            {
                vehicle.Stage = VehicleStage.Gone;
                return;
            }

            vehicle.Stage = VehicleStage.DrivingOut;
            vehicle.Route = route;
            vehicle.RouteIndex = 0;
            turnedAway++;

            log.Add(seconds + "s: vehicle " + vehicle.Id + " left without refuelling after " + vehicle.WaitedSeconds + " s");
        }

        private void ReleasePump(Vehicle vehicle)
        {
            if (vehicle.PumpIndex < 0 || vehicle.PumpIndex >= pumpBusy.Count) return;

            pumpBusy[vehicle.PumpIndex] = false;
            vehicle.PumpIndex = -1;
        }

        // Two visits the specification ties to levels rather than to time: a tanker comes when a tank
        // falls to its 15 % mark, an armoured collection car when the counter is full. Both are vehicles:
        // they drive in, do their work on the spot, and drive out, so a run shows them moving.
        private void CallHelpersIfTheStationNeedsThem()
        {
            if (!vehicles.Any(vehicle => vehicle.Kind == VehicleKind.Tanker))
            {
                foreach (var pair in tanksByCell)
                {
                    var tank = pair.Value;
                    if (tank.OccupiedVolume > tank.CriticalVolume) continue;

                    var serving = GridRoute.ServingCell(topology, reachable, CellOf(pair.Key));
                    if (!serving.HasValue) continue;

                    var tanker = new Vehicle(nextId++, VehicleKind.Tanker, tank.Volume - tank.OccupiedVolume)
                    {
                        Position = entry,
                        Stage = VehicleStage.DrivingToTank,
                        Route = GridRoute.Path(topology, entry, serving.Value),
                        RouteIndex = 0,
                        Fuel = tank.Fuel,
                    };

                    if (tanker.Route == null) continue;

                    vehicles.Add(tanker);
                    log.Add(seconds + "s: tanker is called for the tank at " + CellOf(pair.Key).X + "," + CellOf(pair.Key).Y);
                    break;
                }
            }

            if (Counter == null) return;
            if (Counter.CashInRubles < CashCounter.MaxCashInRubles * CollectionTriggerInPercent / 100.0) return;
            if (vehicles.Any(vehicle => vehicle.Kind == VehicleKind.Collector)) return;
            if (!cashierServingCell.HasValue) return;

            var collectorRoute = GridRoute.Path(topology, entry, cashierServingCell.Value);
            if (collectorRoute == null) return;

            vehicles.Add(new Vehicle(nextId++, VehicleKind.Collector, 0)
            {
                Position = entry,
                Stage = VehicleStage.DrivingToCashier,
                Route = collectorRoute,
                RouteIndex = 0,
            });

            log.Add(seconds + "s: collection car is called for the full counter");
        }

        private static long Key(int x, int y) => (long)y * 1000 + x;

        private bool InsideGrid(Point2D at)
        {
            return at.X >= 0 && at.X <= topology.LastX && at.Y >= 0 && at.Y <= topology.LastY;
        }

        private List<Point2D> WithApproach(List<Point2D> path)
        {
            if (path == null) return null;

            var route = new List<Point2D> { Approach };
            route.AddRange(path);
            return route;
        }

        private List<Point2D> WithDeparture(List<Point2D> path)
        {
            if (path == null) return null;

            var route = new List<Point2D>(path);
            route.Add(Departure);
            return route;
        }

        private static Point2D CellOf(int packed) => new Point2D(packed % 1000, packed / 1000);
    }
}
