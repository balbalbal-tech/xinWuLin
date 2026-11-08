#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/../.."
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export XDG_DATA_HOME="$CLOUD_TOOLCHAIN_ROOT/xdg-data"
export PYTHONPATH=/workspace/scratch/82170c2f696a/map-bundle-python-20261108
python3 tests/Map518ClientGround/prepare.py
dotnet build tests/Map518ClientGround/Map518ClientGround.csproj -c Release -m:1 /p:BuildInParallel=false /p:UseSharedCompilation=false
dotnet tests/Map518ClientGround/bin/Release/net8.0/Map518ClientGround.dll tests/Map518ClientGround/resources/ground.json.gz tests/Map518ClientNavigation/resources/navigation.json.gz
