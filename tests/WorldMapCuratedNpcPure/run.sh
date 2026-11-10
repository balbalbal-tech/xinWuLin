#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export PYTHONDONTWRITEBYTECODE=1 TMPDIR="$PWD/tmp"
mkdir -p "$TMPDIR"
python verify.py
python verify-source.py
dotnet build WorldMapCuratedNpcPure.csproj -c Debug -m:1 /p:BuildInParallel=false /p:UseSharedCompilation=false
set +e
dotnet bin/Debug/net8.0/WorldMapCuratedNpcPure.dll
result=$?
set -e
python verify.py
exit "$result"
