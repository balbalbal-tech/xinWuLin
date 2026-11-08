#!/usr/bin/env bash
set -euo pipefail
stage="$1"
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export XDG_DATA_HOME="$CLOUD_TOOLCHAIN_ROOT/xdg-data" XDG_CONFIG_HOME="$CLOUD_TOOLCHAIN_ROOT/xdg-config"
dotnet build "$stage/Map518JailerClientLoader.csproj" -c Debug -m:1 /p:BuildInParallel=false /p:UseSharedCompilation=false
"$GODOT_MONO" --headless --path "$stage"
