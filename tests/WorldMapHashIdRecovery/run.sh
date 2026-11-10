#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export PYTHONDONTWRITEBYTECODE=1 TMPDIR="$PWD/tmp"
mkdir -p "$TMPDIR"
dotnet build WorldMapHashIdRecovery.csproj -c Release -m:1 /p:UseSharedCompilation=false
dotnet bin/Release/net8.0/WorldMapHashIdRecovery.dll
