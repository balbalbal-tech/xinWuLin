#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/../.."
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export TMPDIR="$PWD/tests/WorldMapExactIdSearch/tmp"
mkdir -p "$TMPDIR"
dotnet build tests/WorldMapExactIdSearch/WorldMapExactIdSearch.csproj -c Release -m:1 /p:BuildInParallel=false /p:UseSharedCompilation=false
dotnet tests/WorldMapExactIdSearch/bin/Release/net8.0/WorldMapExactIdSearch.dll
