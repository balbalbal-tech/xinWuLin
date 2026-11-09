#!/usr/bin/env bash
set -euo pipefail
stage="$1"
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export XDG_DATA_HOME="$stage/user-data" XDG_CONFIG_HOME="$stage/user-config" XDG_CACHE_HOME="$stage/user-cache"
dotnet build "$stage/Map518RealLoader.csproj" -c Debug -m:1 /p:BuildInParallel=false /p:UseSharedCompilation=false /p:ClientAssemblyDirectory="$stage/assemblies"
"$CLOUD_TOOLCHAIN_ROOT/godot/Godot_v4.6.3-stable_mono_linux_x86_64/Godot_v4.6.3-stable_mono_linux.x86_64" --headless --path "$stage"
