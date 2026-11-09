#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/../.."
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
stage=$(mktemp -d /workspace/scratch/82170c2f696a/map518-auth-mount.XXXXXX)
rmdir "$stage"
trap 'rm -rf -- "$stage"' EXIT
python3 tests/Map518CompatibleMount/prepare.py --stage "$stage" --source /workspace/scratch/82170c2f696a/cloud-build-validation-20261108/source
cp tests/Map518AuthenticatedMount/Probe.cs "$stage/Probe.cs"
export XDG_DATA_HOME="$stage/user-data" XDG_CONFIG_HOME="$stage/user-config" XDG_CACHE_HOME="$stage/user-cache"
dotnet build "$stage/Map518ClientMountAdmission.csproj" -c Debug -m:1 /p:BuildInParallel=false /p:UseSharedCompilation=false
godot="$CLOUD_TOOLCHAIN_ROOT/godot/Godot_v4.6.3-stable_mono_linux_x86_64/Godot_v4.6.3-stable_mono_linux.x86_64"
"$godot" --headless --path "$stage" -- --identity-only
bash tests/Map518ConfiguredHostClosure/run.sh "$PWD" "$stage" --mount-handoff
"$godot" --headless --path "$stage"

# Preserve the established map1 selected/legacy authentication regression.
bash tests/Map518AuthenticatedTcp/run.sh
