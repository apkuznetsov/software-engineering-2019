# Gas station simulation

A discrete-event model of a fuel station: cars arrive along a road, some of them pull into the
station, choose a dispenser, fill, pay at the cash counter and leave. The model was written in
2019 as a desktop application; this repository keeps the domain, the data layer and a
command-line front end that runs on any operating system, while the original Windows forms
interface stays in the tree as the historical front end.

## The domain

| Concept | Class | Notes |
| --- | --- | --- |
| The grid of a station | [`Topology`](../src/GasStation.Core/Topology/Topology.cs) | a rectangular field of cells, one element per cell, plus the column where the service area begins |
| Elements | [`TemplateElements`](../src/GasStation.Core/TemplateElements) | `Road`, `ServiceArea`, `Entry`, `Exit`, `FuelDispenser`, `FuelTank`, `CashCounter` |
| Arrival flow | [`TrafficFlow`](../src/GasStation.Core/Models/TrafficFlow.cs) | the interval between cars comes from a distribution law, and each car decides independently whether it stops |
| Distribution laws | [`DistributionLaws`](../src/GasStation.Core/DistributionLaws) | uniform, normal (sum of thirteen draws), exponential, and a constant one |
| Run settings | [`ModelSettings`](../src/GasStation.Core/Modeling/ModelSettings.cs) | the fuel catalogue of the run and one seeded source of randomness |

Numbers the domain refuses to accept, taken from the files that declare them:

| Bound | Value | Where |
| --- | --- | --- |
| grid | 10-20 columns, 7-13 rows | `TopologyConstants.cs` |
| share of the service area | 0.25 of the grid | `TopologyConstants.cs` |
| dispensers per station | 1-6 | `TopologyConstants.cs` |
| tanks per station | 1 up to a quarter of the grid | `TopologyConstants.cs` |
| entries, exits, cash counters | exactly one each | `TopologyConstants.cs` |
| tank volume | 10 000-75 000 litres | `FuelTank.cs` |
| refuelling trigger | 15 % of the tank volume | `FuelTank.cs` |
| dispenser feed rate | 25-160 litres per minute | `FuelDispenser.cs` |
| cash in the counter | 0-100 000 roubles | `CashCounter.cs` |
| price per litre | 10-100 roubles | `CashCounter.cs` |
| arrival interval, determined flow | 2.0-10.0 | `TrafficFlow.cs` |
| stopping probability | 0.1-0.99 | `TrafficFlow.cs` |

## What makes a topology correct

[`TopologyValidator`](../src/GasStation.Core/Topology/TopologyValidator.cs) states the rules, and
both the command-line front end and the desktop constructor ask it the same question:

- the count of each element sits inside the bounds above;
- the entry and the exit are on the road, and the entry is not left of the exit;
- a route exists: walking the grid from the entry over the ground a car can drive on reaches the
  exit, and every dispenser and the cash counter have a cell on that reachable set next to them.

The four sample stations in [`data/topologies`](../data/topologies) are produced by the command
line tool, pass these rules, and are byte-identical when regenerated.

## How a topology is stored

JSON, one document per station:
[`TopologySaverAndLoader`](../src/GasStation.Core/Topology/TopologySaverAndLoader.cs) writes a
format version, the grid as element codes, and the state of every tank, dispenser and cash counter.

The 2019 format was binary serialization of the object graph. That API was removed from modern
.NET, so those files cannot be read by this code at all; the originals of that era are attached to
the project release instead, and the samples here were regenerated from the same parameters.

## Reference books and storage

[`src/GasStation.Data`](../src/GasStation.Data) is an Entity Framework Core layer over a SQLite
file. The fuel catalogue and the sample car are seed data inside the migration
`InitialSqlite`, so a fresh checkout has both without a script. The file the layer opens comes from
`Data:Path` in [`appsettings.json`](../appsettings.json); by default it is
`data/local/gas-station.db`, which the application creates and fills on its own.

[`src/GasStation.Bll`](../src/GasStation.Bll) is the only way to that storage: `IFuelService` reads
and writes the fuel catalogue, `ICarService` reads the cars with the fuel each one runs on. The
desktop application assembles them in one place,
[`CompositionRoot`](../src/GasStation.App/CompositionRoot.cs), and passes the interfaces to the
forms.

## Front ends

**Command line** ([`src/GasStation.Cli`](../src/GasStation.Cli)) - runs everywhere, and is the part
of the product that can be checked on any system:

| Command | What it does |
| --- | --- |
| `emit-samples [--out <dir>]` | writes the four sample stations |
| `info <file>` | prints the grid, the counts and the tanks of a station |
| `validate <file>` | applies the rules above and reports each problem |
| `selftest [--dir <dir>] [--seed <n>]` | loads, validates, round-trips the samples and prints the values a seed produced |

**Windows forms** ([`src/GasStation.App`](../src/GasStation.App)) - the 2019 interface: a grid
editor for laying out a station and a modelling window that shows the cars moving. It is part of
the solution and compiles as a `net10.0-windows` target, but it needs Windows to run, and the
movement of the model is built on the drawing controls of that interface. Its appearance was
recorded in the release media; the screenshots in this tree are gone on purpose, and the interface
is scheduled for a replacement rather than a repair.

**Browser workshop** ([`src/GasStation.Demo`](../src/GasStation.Demo)) - the same domain assembly
compiled to WebAssembly: paint a grid, read which rule refuses it, and draw the numbers one seed
produces. The four samples are embedded from `data/topologies`, so no second copy of any document
exists in the tree. The project is built by the solution and published by
[`.github/workflows/deploy-pages.yml`](../.github/workflows/deploy-pages.yml) to the Pages site linked
from the readme. It has two views of one document, because Pages has no fallback for routed addresses:
`?view=layout` for the grid and `?view=run` for the second by second run over `StationRun`, and a page
opened with `?view=run&autoplay=1` starts on its own. The desktop interface is not part of either. The
pages themselves are asserted by
[`tests/GasStation.Demo.Tests`](../tests/GasStation.Demo.Tests): bunit renders the component against
the real domain assembly, so the embedded samples, the refusal messages and the seeded nine are gated
by `dotnet test` rather than by a look.

## Tests

[`tests/GasStation.Tests`](../tests/GasStation.Tests) covers the domain and the data layer: the
topology rules one problem at a time, the JSON document and its refusals, the bounds of each
distribution law, the reproducibility of a seeded run, the services against a temporary SQLite
file, and the command-line front end executed with arguments. [`tests/ItsGis.Geometry.Tests`](../tests/ItsGis.Geometry.Tests)
belongs to the second product, described next.

## Where the code and the original specification disagree

- The specification asked for a grid up to 35 by 25; the constants allow 20 by 13
  (`TopologyConstants.cs`).
- The specification asked for tanks up to 750 000 litres; the code stops at 75 000
  (`FuelTank.cs`).
- The constructor warns that a dispenser can only stand on the station area, but its check looks
  only at the grid edge and at empty neighbours (`Grid/TopologyBuilderFuelDispenser.cs`).

These are inherited differences, recorded rather than smoothed over.
