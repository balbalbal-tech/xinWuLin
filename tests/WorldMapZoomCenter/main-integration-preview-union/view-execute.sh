#!/bin/bash
set -euo pipefail
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export TMPDIR=/workspace/scratch/82170c2f696a/main-integration-validation-20261109/map-zoom-preview-union-view/tmp
mkdir -p "$TMPDIR"
dotnet build /workspace/scratch/82170c2f696a/main-integration-validation-20261109/map-zoom-preview-union-view/View.csproj -c Release -m:1 -p:UseSharedCompilation=false --configfile /workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108/tests/ActorViewThinBaseline/NuGet.Config -v:minimal
