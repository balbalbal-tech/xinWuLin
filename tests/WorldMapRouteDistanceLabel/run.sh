#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/../.."
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export TMPDIR="$PWD/tests/WorldMapRouteDistanceLabel/tmp"
mkdir -p "$TMPDIR"
dotnet build tests/WorldMapRouteDistanceLabel/WorldMapRouteDistanceLabel.csproj -c Release -m:1 /p:BuildInParallel=false /p:UseSharedCompilation=false
dotnet tests/WorldMapRouteDistanceLabel/bin/Release/net8.0/WorldMapRouteDistanceLabel.dll
