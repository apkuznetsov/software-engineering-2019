# Software engineering projects, 2019–2021

[Русская версия](README-ru.md)

[![build](https://img.shields.io/github/actions/workflow/status/apkuznetsov/software-engineering-2019/ci.yml?branch=main&label=build)](https://github.com/apkuznetsov/software-engineering-2019/actions/workflows/ci.yml)
![license](https://img.shields.io/github/license/apkuznetsov/software-engineering-2019)
![.NET](https://img.shields.io/badge/.NET-10-blue?logo=dotnet&logoColor=white)
![EF Core](https://img.shields.io/badge/EF%20Core-10.0.16-green)
![xUnit](https://img.shields.io/badge/xUnit-2.9.3-orange)
![Blazor WebAssembly](https://img.shields.io/badge/Blazor%20WebAssembly-10.0.16-blue)


Three university projects in one buildable solution: a gas-station simulation (2019), a brown-sign
plugin for a mapping system (2020), and a boiler gas-air duct modelled in a SCADA environment (2021).

The 2019 model is the part that was rebuilt: its domain, its storage, and its command-line front end all
build, run, and pass tests on any operating system. The other two products are kept as archives — the
surviving pieces of a proprietary GIS plugin and of a proprietary SCADA project — and every gap in them
is named in the notes rather than left for the reader to discover.

| Product | Year | Code | Notes |
| --- | --- | --- | --- |
| Gas station simulation | 2019 | [`src/`](src) | domain, SQLite storage, services, command line, the 2019 Windows interface |
| ITS.GIS brown sign plugin | 2020 | [`itsgis-plugin-2020/`](itsgis-plugin-2020) | geometry library, 18 design diagrams, one legacy drawing file |
| Gas boiler simulation | 2021 | [`gas-boiler-simulation-2021/`](gas-boiler-simulation-2021) | WinCC OA panels, pictures, and control script |

## Live demo

[Gas station topology workshop](https://apkuznetsov.github.io/software-engineering-2019/) —
`GasStation.Core` running in the browser, on two pages. **Layout**: paint a station cell by cell and
read which rule refuses it. **Run**: vehicles come along the highway below the grid, drive in, take a
free pump, buy litres at the rate that pump declares, pay at the cash counter and leave; a tanker is
called when a tank falls to its 15 % mark and a collection car when the counter passes 90 %. It
demonstrates the domain and does not host the product: the 2019 desktop interface is not part of it, and
the four sample stations are embedded from [`data/topologies/`](data/topologies) rather than copied. The
source is [`src/GasStation.Demo`](src/GasStation.Demo) over
[`StationRun`](src/GasStation.Core/Modeling/StationRun.cs) and
[`GridRoute`](src/GasStation.Core/Topology/GridRoute.cs), published by
[`deploy-pages.yml`](.github/workflows/deploy-pages.yml), asserted by
[`tests/GasStation.Demo.Tests`](tests/GasStation.Demo.Tests). Both pipelines install the `wasm-tools`
workload before publishing, so the assembly is size-optimised in CI the same way it is measured at home:
the workshop downloads about 1.9 MB gzipped before the first frame. Pages has no server-side fallback for
single-page routes, so the two halves are views of one document, and opening the site shows the station
**already running**; `?view=layout` opens the editor, `?autoplay=0` stops the clock from starting. The
refusal list is shown in English, with the string the domain produced kept in each line's tooltip. A vehicle that finds no pump within 120 seconds of the run's own clock drives away
without buying: the 2019 code never had to queue, so that patience is a choice of this run and is named
where it is used.

## Run in 3 commands

```
dotnet tool restore
dotnet build software-engineering.slnx
dotnet run --project src/GasStation.Cli -- selftest --dir data/topologies
```

The first line is not decoration: `dotnet-ef` comes from [`.config/dotnet-tools.json`](.config/dotnet-tools.json),
and without it the migrations cannot be applied from a fresh clone. You need a .NET 10 SDK, pinned in
[`global.json`](global.json) with `rollForward: latestFeature`.

One script runs every check the repository claims: [`scripts/smoke.sh`](scripts/smoke.sh). It works in a
fresh clone and with an empty package cache, so nothing in your checkout is touched. What each of its
steps proves is in [`docs/VERIFY.md`](docs/VERIFY.md).

## Example run

```
$ dotnet run --project src/GasStation.Cli -- validate data/topologies/medium.json
topology is correct

$ dotnet run --project src/GasStation.Cli -- info data/topologies/small.json
grid: 10x7
serviceAreaBorderColIndex: 4
blank: 32
cashCounter: 1
entry: 1
exit: 1
fuelDispenser: 1
fuelTank: 2
road: 8
serviceArea: 24
tank 6,0: АИ-92 10000 total, 10000 left, critical 1500
tank 6,5: АИ-95 40000 total, 20000 left, critical 6000

$ dotnet run --project src/GasStation.Cli -- selftest --dir data/topologies --seed 42
selftest: 4 samples load, validate, and survive a round trip
selftest: seed 42 draws 0.668106 87.100000 0.959202 0.260245 95.480000 4.733453 0.692590 91.100000 0.104712
```

`emit-samples [--out <dir>]`, `info <file>`, `validate <file>`, and `selftest [--dir <path>] [--seed <n>]`
are the four commands; a missing or unknown command prints the usage line and exits with code 2. The four
sample topologies in [`data/topologies/`](data/topologies) are produced by the tool itself and reproduce
byte for byte when regenerated.

What `selftest` does, in the order the code does it:

```mermaid
sequenceDiagram
    participant U as operator
    participant C as GasStation.Cli
    participant L as TopologySaverAndLoader
    participant V as TopologyValidator
    participant R as SeededRandomSource
    U->>C: selftest --dir data/topologies --seed 42
    C->>L: load each of the four samples
    L-->>C: a topology, or a refusal
    C->>V: check the topology rules
    V-->>C: the list of problems
    C->>L: save what was loaded to a temporary file
    L-->>C: bytes identical to the sample
    C->>R: three draws from each law, from one seed
    R-->>C: the same sequence on the second attempt
    C-->>U: one line per stage, exit code 0
```

## How the code is laid out

```
src/GasStation.Core/          grid, template elements, distribution laws, model rules
src/GasStation.Data/          Entity Framework Core over a SQLite file, migration InitialSqlite
src/GasStation.Bll/           IFuelService and ICarService: the only way to that storage
src/GasStation.CommonLayer/   DTOs shared by the layers
src/GasStation.Cli/           command-line front end, runs on any operating system
src/GasStation.App/           the 2019 Windows interface: grid editor and modelling window
src/GasStation.Demo/          the browser workshop over the core, published to GitHub Pages
itsgis-plugin-2020/           src/ItsGis.Geometry, diagrams/, legacy/CardinalPointsDrawing.cs
gas-boiler-simulation-2021/   panels/, pictures/, scripts/Model.ctl, and a README naming every file
tests/ scripts/ docs/ data/topologies/
```

Eleven projects in [`software-engineering.slnx`](software-engineering.slnx). The desktop folder is
`src/GasStation.App/` while the project file and the assembly name remain `GasStationMs.*`: the 2019 name
is kept on purpose, because changing it would rewrite the resource manifests the forms depend on. The
2019 product has no folder of its own — its code lives in `src/`, while the 2020 and 2021 products keep
theirs.

The arrows are the `<ProjectReference>` edges of those files, and nothing else:

```mermaid
flowchart LR
    App["GasStation.App — the 2019 Windows interface"] --> Core["GasStation.Core — grid, elements, laws, validator"]
    App --> Bll["GasStation.Bll — IFuelService, ICarService"]
    Bll --> Data["GasStation.Data — EF Core over SQLite"]
    Bll --> Common["GasStation.CommonLayer — DTOs"]
    Cli["GasStation.Cli — command-line front end"] --> Core
    Demo["GasStation.Demo — browser workshop"] --> Core
    Data --> Db[("data/local/gas-station.db")]
    Core --> Files[("data/topologies/*.json")]
```

The desktop project is the only consumer of both the domain and the services; the command line touches
the domain alone, which is why it runs everywhere. Neither of them opens the database file directly:
[`GasStation.Bll`](src/GasStation.Bll) is the only way to [`GasStation.Data`](src/GasStation.Data), and
[`CompositionRoot`](src/GasStation.App/CompositionRoot.cs) is the one place where the desktop front end
turns a service interface into an object.

## Storage

```
dotnet ef database update --project src/GasStation.Data
```

creates `data/local/gas-station.db` from the migrations alone. The fuel catalogue and the sample car are
seed data inside the `InitialSqlite` migration, so a fresh clone has both without any extra script. The
file the layer opens comes from `Data:Path` in [`appsettings.json`](appsettings.json).

## What is checked in

111 tests: 72 in [`tests/GasStation.Tests/`](tests/GasStation.Tests) (topology correctness rules, one
problem per check; the JSON document and its refusals; the bounds of each distribution law;
reproducibility of a seeded run; the services against a temporary SQLite file; and the command-line front
end run with arguments) and 8 in [`tests/ItsGis.Geometry.Tests/`](tests/ItsGis.Geometry.Tests) (the four
extreme points of a sign figure: north, south, east and west) and 31 in
[`tests/GasStation.Demo.Tests/`](tests/GasStation.Demo.Tests) (both workshop views: grid bounds, brush codes,
refusal wording, the four embedded samples, the seeded nine, and the run driven through its step button
instead of a wall clock).

The workshop is tested as a component: [`tests/GasStation.Demo.Tests`](tests/GasStation.Demo.Tests)
renders each page with bunit against the real domain assembly, so loading an embedded sample, reading a
refusal, drawing nine values and stepping a run are gated by `dotnet test`. The run page exposes a step
entry point for exactly that reason: a browser clock cannot be driven from a test. The renderer is a desktop one, not a
browser; the published page is additionally checked on the Pages URL before the deployment counts.

[`ci.yml`](.github/workflows/ci.yml) runs restore, build, test, the repository checks, and the
documented-path checks on `ubuntu-latest` for every push to `main` and `refactoring`. No badge is placed here until the first green
run on the default branch.

## What does not work here

- **The 2019 interface does not run on Linux or macOS.** It compiles as `net10.0-windows`, and it is the
  only part of the solution that needs Windows. Its resource resolution and its runtime behaviour have
  never been exercised: CI builds it on Linux with `EnableWindowsTargeting`, which proves that it
  compiles, not that it runs. The interface is scheduled for replacement rather than repair.
- **The ITS.GIS plugin cannot be run.** The code that talked to the map system, its commands, and its
  installation belonged to a single proprietary environment and are not published. What survives here is
  the tested geometry and the design documentation.
- **The WinCC OA fragment cannot be run.** A project in that environment keeps its point configuration,
  message texts, and databases next to the panels; those belonged to a single machine and a single
  installation. The panels and the control script are kept because they are readable text.
- **The original explanatory notes are not published.** The PDF course documents name people who are not
  parties to this repository, so [`docs/`](docs) retells them from the code, the specification, and the
  diagrams, without naming anyone.
- **There are no screenshots in this tree.** The interface capture lives in the release below as the
  record of what the 2019 window looked like. A re-shoot is not planned: the interface is historical, and
  what a station does while it runs is what the browser workshop shows.

## Where the code and the original specification disagree

| The specification asked for | The code does | Where |
| --- | --- | --- |
| a grid from 10 to 35 columns and from 7 to 25 rows | 10–20 columns, 7–13 rows | `src/GasStation.Core/Topology/TopologyConstants.cs` |
| tank volume up to 750 000 litres | 10 000–75 000 litres | `src/GasStation.Core/TemplateElements/FuelTank.cs` |
| a dispenser placed only on the station area, and a warning that says so | the check looks at the grid edge and at empty neighbours only | `src/GasStation.App/Grid/TopologyBuilderFuelDispenser.cs` |

These are inherited differences, recorded here instead of being smoothed over. The one rule the 2019
specification asked for and the code never had — that a car can drive from the entry to a dispenser and
from there to the exit — is now implemented: `TopologyValidator.CheckRouteConnectivity` walks the grid
from the entry and refuses a topology whose exit, dispenser or cash counter cannot be reached.

## Historical media

The screens of the 2019 interface, the animated captures, the four topology files in the old binary
format, and the database file that the application attached are part of the release
[Legacy media and 2019 data files](https://github.com/apkuznetsov/software-engineering-2019/releases/tag/legacy-media-2019-2022).
The 2019 topology format was binary serialization of an object graph; that API has been removed from
modern .NET, so those files cannot be read by this code at all.

## Versions

Every line is read from a build file, not from memory.

| Component | Version | Declared in |
| --- | --- | --- |
| .NET SDK | 10.0.405, `rollForward: latestFeature` | `global.json` |
| Target frameworks | `net10.0`, and `net10.0-windows` for the desktop project | `*.csproj` |
| Entity Framework Core | 10.0.16 (`Sqlite`, `Design`) | `src/GasStation.Data/GasStation.Data.csproj` |
| Microsoft.Extensions | 10.0.16 (`Configuration.Json`, `Logging.Console`) | `src/GasStation.Data/GasStation.Data.csproj` |
| SimpleInjector | 5.7.0 | `src/GasStation.App/GasStationMs.App.csproj` |
| System.Resources.Extensions | 10.0.16 | `src/GasStation.App/GasStationMs.App.csproj` |
| xUnit | 2.9.3, runner 4.0.2, test SDK 18.13.0 | `tests/*/*.csproj` |
| bunit | 2.16.3 | `tests/GasStation.Demo.Tests/GasStation.Demo.Tests.csproj` |

The .NET line is 10.0.x on purpose: 11.0.x is on NuGet and is the short-term-support channel, and the
next long-term-support release arrives with .NET 12.
| Blazor WebAssembly | 10.0.16 | `src/GasStation.Demo/GasStation.Demo.csproj` |
| dotnet-ef tool | 10.0.16 | `.config/dotnet-tools.json` |

## Notes

[`docs/README.md`](docs/README.md) indexes the three per-product notes; they say what each folder holds,
what it is missing, and which numbers the domain refuses to accept.

## Artwork

Every picture the application loads is drawn in this repository:
[`scripts/make-icons.py`](scripts/make-icons.py) writes them in place at the size each resource expects,
and `--check` fails if a committed file no longer matches its own output. The workshop glyphs are inline
SVG from the same hand, and the 2020 design diagrams and the help screens of the 2019 window are material
made for these projects. Where code and artwork part company is stated in [`NOTICE`](NOTICE).

## License

Apache-2.0 — see [`LICENSE`](LICENSE) and [`NOTICE`](NOTICE).
