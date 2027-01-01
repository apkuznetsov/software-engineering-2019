# Verifying this repository

One command runs every check the repository claims:

```
./scripts/smoke.sh
```

It needs `git`, `python3` and a .NET 10 SDK on `PATH` (the version is pinned in
[`global.json`](../global.json), which allows newer feature bands). The script clones the current
branch into a temporary directory, restores packages into an empty cache, and works only inside that
clone, so nothing in your checkout changes.

## What each step of the script proves

| Step | The claim it checks |
| --- | --- |
| `dotnet tool restore` | the migration tool comes from the repository, not from a machine |
| `dotnet restore` into an empty cache | every package is public and resolvable from scratch |
| `dotnet build -c Release` | the whole solution compiles, including the `net10.0-windows` project |
| `dotnet test -c Release` | 96 tests pass: topology rules, JSON storage, distribution laws, seeded reproducibility, the services against a real SQLite file, the geometry library, and the command-line front end run with arguments, the layout page and the run page rendered against the domain |
| `dotnet ef database update` | a database is created from the migrations alone, and the fuel catalogue and the preset car arrive with it |
| `info`, `validate`, `selftest` | the command-line front end reads the samples, agrees they are correct, and repeats its own output for one seed |
| `emit-samples` then `cmp` | regenerating the four sample stations reproduces the committed files byte for byte |
| `scripts/static-checks.py --stage strict` | no non-ascii paths, no duplicate content, no commented-out code left behind |
| `scripts/check-doc-links.py` | every path the documents point at exists |
| `du -sh .git` | the history stayed small: media and data files were moved to the release |

The same build and tests also run on every push in
[`ci.yml`](../.github/workflows/ci.yml), on `ubuntu-latest`.

## Doing it by hand

```
dotnet tool restore
dotnet build software-engineering.slnx
dotnet test software-engineering.slnx
dotnet run --project src/GasStation.Cli -- selftest --dir data/topologies
```

To see the model layer without the command line: run the tests and read
[`docs/gas-station.md`](gas-station.md), which lists the bounds the domain refuses and names the file
that declares each one.

## What is not verified here

- **The desktop interface does not run on Linux.** It builds as a Windows target, and this is the
  part that draws the station and moves the cars: the layout of the forms and the loading of their
  embedded pictures are checked by compilation only, never by running them on a system that can
  display them.
- **The appearance of the generated pictogram** in `assets/icons/` is produced by
  `scripts/make-icons.py`, and its regeneration is deterministic; whether it looks right is a
  judgement for a person.
- **The 2021 boiler panels** need SIMATIC WinCC OA, which is proprietary and is not part of this
  repository; see [`docs/gas-boiler.md`](gas-boiler.md).
- **The 2020 plugin** cannot be run at all: what survives is its design diagrams and the geometry
  library; see [`docs/itsgis-plugin.md`](itsgis-plugin.md).
- **The old binary topology files** cannot be read by this code; the format they used was removed
  from the platform. They are in the release as what they are.
