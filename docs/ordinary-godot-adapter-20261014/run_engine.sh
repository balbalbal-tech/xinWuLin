#!/usr/bin/env bash
# Run only with the root's explicit runtime/build slot allocation.
set -euo pipefail
cd "$(dirname "$0")"
: "${1:?fresh absolute output path required}"
[[ "$1" == /* && ! -e "$1" ]] || { echo fresh_output_required >&2; exit 2; }
mkdir -p "$PWD/runtime-home" "$PWD/runtime-cache" "$PWD/runtime-data" "$PWD/runtime-config"
export HOME="$PWD/runtime-home" XDG_CACHE_HOME="$PWD/runtime-cache" XDG_DATA_HOME="$PWD/runtime-data" XDG_CONFIG_HOME="$PWD/runtime-config"
export DOTNET_ROOT=/tmp/jianxia-toolchain-20261014/dotnet-8.0.425
export PATH="$DOTNET_ROOT:$PATH"
export DOTNET_CLI_HOME="$PWD/dotnet-home" NUGET_PACKAGES="$PWD/nuget-packages" TMPDIR="$PWD/tmp"
export LD_LIBRARY_PATH="/tmp/jianxia-runtime-dependencies-20261014/native-build${LD_LIBRARY_PATH:+:$LD_LIBRARY_PATH}"
G=/tmp/jianxia-godot-toolchain-20261014/godot-4.6.3-mono/Godot_v4.6.3-stable_mono_linux_x86_64/Godot_v4.6.3-stable_mono_linux.x86_64
"$G" --headless --path "$PWD/adapter-validation/client" res://QA/OrdinaryObjectsAcceptance.tscn -- --ordinary-qa-output "$1"
