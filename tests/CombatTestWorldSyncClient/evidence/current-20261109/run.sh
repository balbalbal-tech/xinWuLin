#!/bin/bash
set -euo pipefail
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export TMPDIR=/workspace/scratch/82170c2f696a/equipment-worldsync-current-validation-20261109/tmp
mkdir -p "$TMPDIR"
dotnet build /workspace/scratch/82170c2f696a/equipment-worldsync-current-validation-20261109/WorldSync.csproj --configfile /workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108/tests/CombatTestItemGate/NuGet.Config --disable-build-servers -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false -nodeReuse:false -p:NuGetAudit=false -v:minimal
dotnet /workspace/scratch/82170c2f696a/equipment-worldsync-current-validation-20261109/bin/Debug/net8.0/WorldSync.dll
