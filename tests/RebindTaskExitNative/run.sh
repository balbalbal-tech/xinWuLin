#!/bin/bash
set -euo pipefail
repo="$1";stage="$2";output="$3";native="${4:-native.log}"
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export XDG_DATA_HOME="$stage/user-data" XDG_CONFIG_HOME="$stage/user-config" XDG_CACHE_HOME="$stage/user-cache"
dotnet build "$stage/NativeTask.csproj" -m:1 /p:BuildInParallel=false /p:UseSharedCompilation=false /p:ClientAssemblyDirectory="$stage/assemblies" /p:Repository="$repo" -v:minimal
"$GODOT_MONO" --headless --max-fps 60 --path "$stage" > "$output/$native" 2>&1
cat "$output/$native"
