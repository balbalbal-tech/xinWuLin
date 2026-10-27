#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
# Requires .NET 8 SDK already installed; no network package dependencies.
dotnet build Review.csproj --configfile NuGet.Config --nologo -m:1 --disable-build-servers -p:UseSharedCompilation=false > build.log
dotnet bin/Debug/net8.0/Review.dll config/quest1201-policy.json config/monster-registry.json "${1:-fixtures}" > tests-final.json
python3 - <<'PY2'
import json
r=json.load(open('tests-final.json'));print(r['status'], r['passed'], r['failed'])
assert r['failed']==0
PY2
