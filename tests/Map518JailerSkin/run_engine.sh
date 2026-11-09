#!/usr/bin/env bash
set -euo pipefail
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export XDG_RUNTIME_DIR="$CLOUD_TOOLCHAIN_ROOT/xdg-runtime" XDG_DATA_HOME="$CLOUD_TOOLCHAIN_ROOT/xdg-data" XDG_CONFIG_HOME="$CLOUD_TOOLCHAIN_ROOT/xdg-config"
export JAILER_RESOURCES="$1"
"$CLOUD_TOOLCHAIN_ROOT/godot/Godot_v4.6.3-stable_mono_linux_x86_64/Godot_v4.6.3-stable_mono_linux.x86_64" --headless --path "$(dirname "$0")" --script "${2:-res://probe.gd}"
