#!/bin/bash
set -euo pipefail
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
repo="$1";stage="$2";out="$3";native="${4:-native.log}"
export XDG_DATA_HOME="$stage/user-data" XDG_CONFIG_HOME="$stage/user-config" XDG_CACHE_HOME="$stage/user-cache"
export COORDINATOR_REPO="$repo" COORDINATOR_FRESH="${5:-$stage/coordinator-fresh-root-20261109}"
[[ ! -e "$COORDINATOR_FRESH" ]]
dotnet build "$stage/NativeTask.csproj" -m:1 /p:BuildInParallel=false /p:UseSharedCompilation=false /p:HostAssemblyDirectory=/workspace/scratch/82170c2f696a/cloud-build-validation-20261108/source/server-business/Online/bin/Release/net8.0 -v:minimal
"$GODOT_MONO" --headless --max-fps 60 --path "$stage" > "$out/$native" 2>&1
cat "$out/$native"
