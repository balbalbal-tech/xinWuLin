#!/bin/bash
set -euo pipefail
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export TMPDIR=/workspace/scratch/82170c2f696a/main-integration-validation-20261109/map-zoom-preview-union-pure/tmp
mkdir -p "$TMPDIR"
cd /workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108
dotnet build tests/WorldMapZoomCenter/WorldMapZoomCenter.csproj -p:DirectoryBuildPropsPath=/workspace/scratch/82170c2f696a/main-integration-validation-20261109/map-zoom-preview-union-pure/OutPaths.props -c Release -m:1 -p:UseSharedCompilation=false --configfile tests/ActorViewThinBaseline/NuGet.Config -v:minimal
dotnet /workspace/scratch/82170c2f696a/main-integration-validation-20261109/map-zoom-preview-union-pure/build/WorldMapZoomCenter/bin/Release/net8.0/WorldMapZoomCenter.dll config/configured-world/maps.NEW168-170.v1.json
