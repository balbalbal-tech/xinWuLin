#!/usr/bin/env bash
set -euo pipefail
repo="$1"; stage="$2"; hostdeps="$3"
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export XDG_DATA_HOME="$stage/user-data" XDG_CONFIG_HOME="$stage/user-config" XDG_CACHE_HOME="$stage/user-cache"
dotnet build "$stage/NativeDialogue.csproj" -m:1 /p:BuildInParallel=false /p:UseSharedCompilation=false /p:HostAssemblyDirectory="$hostdeps" -v:minimal
"$GODOT_MONO" --headless --max-fps 60 --path "$stage" -- "$repo" "$stage/fresh-root" "$repo/client/assets/maps"
