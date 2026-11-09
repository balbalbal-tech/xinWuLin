#!/bin/bash
set -euo pipefail
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export TMPDIR=/workspace/scratch/82170c2f696a/main-integration-validation-20261109/map-filter-pure/tmp
mkdir -p "$TMPDIR"
cd /workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108
dotnet build tests/WorldMapPortalFilter/WorldMapPortalFilter.csproj -p:DirectoryBuildPropsPath=/workspace/scratch/82170c2f696a/main-integration-validation-20261109/map-filter-pure/OutPaths.props -c Release -m:1 -p:UseSharedCompilation=false --configfile tests/ActorViewThinBaseline/NuGet.Config -v:minimal
dotnet /workspace/scratch/82170c2f696a/main-integration-validation-20261109/map-filter-pure/build/WorldMapPortalFilter/bin/Release/net8.0/WorldMapPortalFilter.dll config/configured-world/maps.NEW168-170.v1.json
python3 -B tests/WorldMapPortalFilter/check_binding.py
