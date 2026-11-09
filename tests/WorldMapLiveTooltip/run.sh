#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/../.."
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export XDG_RUNTIME_DIR="$CLOUD_TOOLCHAIN_ROOT/xdg-runtime"
export XDG_DATA_HOME="$CLOUD_TOOLCHAIN_ROOT/xdg-data" XDG_CONFIG_HOME="$CLOUD_TOOLCHAIN_ROOT/xdg-config"
dotnet build tests/WorldMapLiveTooltip/WorldMapLiveTooltip.csproj -c Debug -m:1 /p:BuildInParallel=false /p:UseSharedCompilation=false
"$CLOUD_TOOLCHAIN_ROOT/godot/Godot_v4.6.3-stable_mono_linux_x86_64/Godot_v4.6.3-stable_mono_linux.x86_64" --headless --path tests/WorldMapLiveTooltip
