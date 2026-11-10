#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export PYTHONDONTWRITEBYTECODE=1
export TMPDIR="$PWD/tmp" XDG_DATA_HOME="$PWD/user-data" XDG_CONFIG_HOME="$PWD/user-config" XDG_CACHE_HOME="$PWD/user-cache"
mkdir -p "$TMPDIR" "$XDG_DATA_HOME" "$XDG_CONFIG_HOME" "$XDG_CACHE_HOME"
python ../verify.py native prepare
python ../pure/verify-extract.py
python verify-main-extract.py
dotnet build WorldMapRuntimeMonsterNative.csproj -c Debug -m:1 /p:BuildInParallel=false /p:UseSharedCompilation=false /p:CreateSymbolicLinksForCopyLocalIfPossible=true
python ../verify.py native verify
"$GODOT_MONO" --headless --max-fps 60 --path "$PWD"
python ../verify.py native verify
