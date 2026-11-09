#!/usr/bin/env bash
set -euo pipefail
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
here="$(cd "$(dirname "$0")" && pwd)"
for name in WorldMapNearbyPortals WorldMapRouteFirstEntry; do
 dotnet build "$here/../$name/$name.csproj" -c Release -m:1 /p:BuildInParallel=false /p:UseSharedCompilation=false
 dotnet "$here/../$name/bin/Release/net8.0/$name.dll"
done
