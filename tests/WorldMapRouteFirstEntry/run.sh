#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/../.."
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export XDG_RUNTIME_DIR="$CLOUD_TOOLCHAIN_ROOT/xdg-runtime"
dotnet build tests/WorldMapRouteFirstEntry/WorldMapRouteFirstEntry.csproj -c Release -m:1 /p:BuildInParallel=false /p:UseSharedCompilation=false
dotnet tests/WorldMapRouteFirstEntry/bin/Release/net8.0/WorldMapRouteFirstEntry.dll
