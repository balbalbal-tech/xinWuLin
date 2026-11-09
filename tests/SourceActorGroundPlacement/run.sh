#!/bin/bash
set -euo pipefail
stage="$1"
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export XDG_DATA_HOME="$stage/data"
export XDG_CONFIG_HOME="$stage/config"
export XDG_CACHE_HOME="$stage/cache"
mkdir -p "$XDG_DATA_HOME" "$XDG_CONFIG_HOME" "$XDG_CACHE_HOME"
export MAP_CATALOG=/workspace/scratch/82170c2f696a/npc-journal-selection-20261108/config/configured-world/maps.NEW168-170.v1.json
export GROUND_FILE=/workspace/scratch/82170c2f696a/npc-journal-selection-20261108/client/assets/maps/10001_wulingmeng/ground.json.gz
dotnet build "$stage/GroundPlacement.csproj" -m:1 /p:BuildInParallel=false /p:UseSharedCompilation=false -v:minimal
"$GODOT_MONO" --headless --path "$stage" --audio-driver Dummy 2>&1 | tee "$stage/native.log"
if grep -q "^ERROR:" "$stage/native.log"; then exit 1; fi
