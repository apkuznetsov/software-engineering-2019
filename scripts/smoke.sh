#!/usr/bin/env bash
# Run this repository the way a stranger does.
#
# It clones the current branch into a temporary directory, restores with an empty package cache,
# builds, tests, creates the database from the migrations, runs the command-line front end,
# compares the regenerated samples with the committed ones and counts the repository checks.
# Everything happens in the clone: the working tree is not touched.
#
# Needs: git, .NET 10 SDK on PATH, python3.
#
#   ./scripts/smoke.sh
set -euo pipefail

root=$(git rev-parse --show-toplevel)
branch=$(git rev-parse --abbrev-ref HEAD)
work=$(mktemp -d "${TMPDIR:-/tmp}/cc-XXXXXX")
cleanup() { rm -rf "$work"; }
trap cleanup EXIT

say() { printf '\n== %s ==\n' "$1"; }

if ! command -v dotnet >/dev/null 2>&1; then
  echo "FAIL: dotnet is not on PATH; install the .NET 10 SDK" >&2
  exit 1
fi

say "clone of ${branch}"
git clone --quiet --branch "$branch" "file://${root}" "${work}/repo"
cd "${work}/repo"

say "command-line tools"
dotnet tool restore

say "restore into an empty package cache"
dotnet restore software-engineering.slnx --packages "${work}/pkgs"

say "build"
dotnet build software-engineering.slnx -c Release --no-restore

say "test"
dotnet test software-engineering.slnx -c Release --no-build --nologo

say "database from migrations"
rm -f data/local/gas-station.db
dotnet ef database update --project src/GasStation.Data
python3 - <<'PY'
import sqlite3
db = sqlite3.connect("data/local/gas-station.db")
fuels = db.execute("select count(*) from Fuels").fetchone()[0]
cars = db.execute("select count(*) from Cars").fetchone()[0]
applied = [row[0] for row in db.execute("select MigrationId from __EFMigrationsHistory")]
print("fuels:", fuels, "cars:", cars, "migrations:", applied)
assert fuels == 8, "the fuel catalogue did not arrive with the schema"
assert cars == 1, "the preset car did not arrive with the schema"
assert any(name.endswith("_InitialSqlite") for name in applied), applied
PY

say "command-line front end"
dotnet run --project src/GasStation.Cli --no-build -c Release -- info data/topologies/medium.json
dotnet run --project src/GasStation.Cli --no-build -c Release -- validate data/topologies/medium.json
dotnet run --project src/GasStation.Cli --no-build -c Release -- selftest --dir data/topologies --seed 42

say "regenerated samples match the committed ones"
dotnet run --project src/GasStation.Cli --no-build -c Release -- emit-samples --out "${work}/samples" >/dev/null
for name in small test medium big; do
  cmp "data/topologies/${name}.json" "${work}/samples/${name}.json"
  echo "${name}.json identical"
done

say "repository checks"
python3 scripts/static-checks.py --stage strict
python3 scripts/check-doc-links.py

say "size of the git directory"
du -sh .git

say "smoke passed"
