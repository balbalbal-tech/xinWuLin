#!/usr/bin/env bash
set -euo pipefail
root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
: "${MAPS_S_PAK:?Set MAPS_S_PAK to the verified original maps_s.pak}"
: "${LD_LIBRARY_PATH:?Set LD_LIBRARY_PATH to the built ordinary-growth-compatible native bridge}"
report="${1:?Pass a new result directory}"
cd "$root"
dotnet build tests/NoviceHuntingHost/NoviceHuntingHost.Tests.csproj -m:1 -nodeReuse:false -p:UseSharedCompilation=false
mkdir -p "$(dirname "$report")"
dotnet tests/NoviceHuntingHost/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll "$root" "$MAPS_S_PAK" "$report"
