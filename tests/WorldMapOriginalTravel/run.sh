#!/usr/bin/env bash
set -euo pipefail
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
root="$(cd "$(dirname "$0")/../.." && pwd)"
shared=/workspace/scratch/82170c2f696a/map-zoom-center-20261108/tests/WorldMapInputReview/.godot/mono/temp/bin/Debug/Jianxia2.Shared.dll
echo "65af5e86020539edbcb38303509a1382b574ff02ff8ed897f649999b24ed6b4d  $shared" | sha256sum -c -
dotnet build "$root/tests/WorldMapOriginalTravel/WorldMapOriginalTravel.csproj" -c Release -m:1 /p:BuildInParallel=false /p:UseSharedCompilation=false /p:SharedAssembly="$shared"
dotnet "$root/tests/WorldMapOriginalTravel/bin/Release/net8.0/WorldMapOriginalTravel.dll" "$root" /workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108 "$1"
