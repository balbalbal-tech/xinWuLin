#!/bin/bash
set -euo pipefail
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export TMPDIR="/workspace/scratch/82170c2f696a/inventory-training-producer-validation-20261110/tmp"
mkdir -p "$TMPDIR"
python "/workspace/scratch/82170c2f696a/inventory-training-producer-validation-20261110/verify.py"
dotnet build "/workspace/scratch/82170c2f696a/inventory-training-producer-validation-20261110/Producer.csproj" --disable-build-servers -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false -nodeReuse:false -p:NuGetAudit=false -v:minimal
cd "/workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108"
dotnet "/workspace/scratch/82170c2f696a/inventory-training-producer-validation-20261110/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll"
