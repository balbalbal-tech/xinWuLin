#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/../.."
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export XDG_DATA_HOME="$CLOUD_TOOLCHAIN_ROOT/xdg-data"
python3 tests/Map518RuntimeDependencies/audit_sources.py > /workspace/scratch/82170c2f696a/map518-runtime-source-dependencies.json
dotnet build tests/Map518RuntimeDependencies/Map518RuntimeDependencies.csproj -c Release -m:1 /p:BuildInParallel=false /p:UseSharedCompilation=false
dotnet tests/Map518RuntimeDependencies/bin/Release/net8.0/Map518RuntimeDependencies.dll > /workspace/scratch/82170c2f696a/map518-runtime-metadata.json
cat /workspace/scratch/82170c2f696a/map518-runtime-metadata.json
