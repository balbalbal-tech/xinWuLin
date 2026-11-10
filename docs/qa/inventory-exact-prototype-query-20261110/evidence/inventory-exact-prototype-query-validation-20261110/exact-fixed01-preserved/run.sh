#!/bin/bash
set -euo pipefail
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export TMPDIR="/workspace/scratch/82170c2f696a/inventory-exact-prototype-query-validation-20261110/tmp"
mkdir -p "$TMPDIR"
python "/workspace/scratch/82170c2f696a/inventory-exact-prototype-query-validation-20261110/verify_sources.py"
dotnet build "/workspace/scratch/82170c2f696a/inventory-exact-prototype-query-validation-20261110/Query.csproj" --disable-build-servers -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false -nodeReuse:false -p:NuGetAudit=false -v:minimal
dotnet "/workspace/scratch/82170c2f696a/inventory-exact-prototype-query-validation-20261110/bin/Debug/net8.0/Query.dll"
