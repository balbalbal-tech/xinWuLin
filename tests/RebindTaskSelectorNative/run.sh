#!/bin/bash
set -euo pipefail
repo="$1";stage="$2";out="$3"
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export XDG_DATA_HOME="$stage/user-data" XDG_CONFIG_HOME="$stage/user-config" XDG_CACHE_HOME="$stage/user-cache"
host=/workspace/scratch/82170c2f696a/cloud-build-validation-20261108/source/server-business/Online/bin/Release/net8.0
baseline=/workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108
maps="$repo/client/assets/maps"
dotnet build "$repo/tests/CombinedProfileWorldFactory/Test.csproj" -m:1 /p:BuildInParallel=false /p:UseSharedCompilation=false /p:HostAssemblyDirectory="$host" -v:minimal
dotnet build "$stage/NativeTask.csproj" -m:1 /p:BuildInParallel=false /p:UseSharedCompilation=false /p:ClientAssemblyDirectory="$stage/assemblies" /p:Repository="$repo" -v:minimal
export NATIVE_TASK_PORT_FILE="$out/server.port"
dotnet "$repo/tests/CombinedProfileWorldFactory/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" --native-rebind-lifetime-server "$repo" "$baseline" "$stage/selector-fresh-save-20261109" "$maps" "$NATIVE_TASK_PORT_FILE" > "$out/server.log" 2>&1 &
server=$!;trap 'kill "$server" 2>/dev/null || true' EXIT
"$GODOT_MONO" --headless --max-fps 60 --path "$stage" > "$out/native.log" 2>&1
wait "$server";trap - EXIT
cat "$out/server.log";cat "$out/native.log"
