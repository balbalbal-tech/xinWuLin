#!/usr/bin/env bash
set -euo pipefail
ROOT=$(cd "$(dirname "$0")" && pwd)
REG="$ROOT/../new-world-all31-combat-registry-20261026/config/registry.v1.json"
python "$ROOT/verify.py"
flock /tmp/new-world-combat-build.lock dotnet build "$ROOT/tests/Tests.csproj" --configfile "$ROOT/NuGet.Config" -m:1 --disable-build-servers -p:UseSharedCompilation=false
dotnet "$ROOT/tests/bin/Debug/net8.0/Tests.dll" "$REG"
WORK=$(mktemp -d /tmp/all31-core-process-replay-XXXXXX)
dotnet "$ROOT/tests/bin/Debug/net8.0/Tests.dll" "$REG" --write-restart-fixture "$WORK/mutation.json"
dotnet "$ROOT/tests/bin/Debug/net8.0/Tests.dll" "$REG" --read-restart-fixture "$WORK/mutation.json"
flock /tmp/new-world-combat-build.lock dotnet build "$ROOT/coexist/Coexist.csproj" --configfile "$ROOT/NuGet.Config" -m:1 --disable-build-servers -p:UseSharedCompilation=false
dotnet "$ROOT/coexist/bin/Debug/net8.0/Coexist.dll"
