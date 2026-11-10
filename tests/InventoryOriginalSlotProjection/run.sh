#!/bin/bash
set -euo pipefail
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export TMPDIR="/workspace/scratch/82170c2f696a/inventory-source-slot-validation-20261110/tmp"
mkdir -p "$TMPDIR"
python "/workspace/scratch/82170c2f696a/inventory-source-slot-validation-20261110/verify_sources.py"
dotnet build "/workspace/scratch/82170c2f696a/inventory-source-slot-validation-20261110/Slots.csproj" --disable-build-servers -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false -nodeReuse:false -p:NuGetAudit=false -v:minimal
dotnet "/workspace/scratch/82170c2f696a/inventory-source-slot-validation-20261110/bin/Debug/net8.0/Slots.dll" "/workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108/components/ConfiguredMobileItemDirectory/source-records.json" "/workspace/scratch/82170c2f696a/inventory-source-slot-preparation-20261110/column-rows.json"
