#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
test "$PWD" = "/workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108/tests/WorldMapCuratedAllMapsPure"
test -f first-01.started
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export PYTHONDONTWRITEBYTECODE=1 DOTNET_GCHeapHardLimit=0x18000000 COMPlus_GCHeapHardLimit=0x18000000
export TMPDIR="$PWD/tmp"
mkdir -p "$TMPDIR"
python3 verify.py
dotnet build WorldMapCuratedAllMapsPure.csproj -c Release -m:1 /p:BuildInParallel=false /p:UseSharedCompilation=false
dotnet bin/Release/net8.0/WorldMapCuratedAllMapsPure.dll
python3 verify.py
