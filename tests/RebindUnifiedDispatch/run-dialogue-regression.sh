#!/bin/bash
set -euo pipefail
cd /workspace/scratch/82170c2f696a/inventory-armor-work-20261108
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
dotnet run --project tests/RebindGuideDialogue/Test.csproj -p:HostAssemblyDirectory=/workspace/scratch/82170c2f696a/cloud-build-validation-20261108/source/server-business/Online/bin/Release/net8.0 -p:UseSharedCompilation=false -p:BuildInParallel=false -- "$PWD" /workspace/scratch/82170c2f696a/rebind-unified-dialogue-regression-fresh-01 /workspace/scratch/82170c2f696a/npc-journal-selection-20261108/client/assets/maps replay
