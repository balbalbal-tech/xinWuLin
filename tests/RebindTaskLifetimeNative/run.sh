#!/usr/bin/env bash
set -euo pipefail
repo="$1"; stage="$2"; baseline="$3"; maps="$4"; hostdeps="$5"
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export XDG_DATA_HOME="$stage/user-data" XDG_CONFIG_HOME="$stage/user-config" XDG_CACHE_HOME="$stage/user-cache"
dotnet build "$repo/tests/CombinedProfileWorldFactory/Test.csproj" -m:1 /p:BuildInParallel=false /p:UseSharedCompilation=false /p:HostAssemblyDirectory="$hostdeps" -v:minimal
dotnet build "$stage/NativeTask.csproj" -m:1 /p:BuildInParallel=false /p:UseSharedCompilation=false /p:ClientAssemblyDirectory="$stage/assemblies" /p:Repository="$repo" -v:minimal
export NATIVE_TASK_PORT_FILE="$stage/server.port"
dotnet "$repo/tests/CombinedProfileWorldFactory/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" --native-rebind-lifetime-server "$repo" "$baseline" "$stage/fresh-save" "$maps" "$NATIVE_TASK_PORT_FILE" > "$stage/server.log" 2>&1 &
server=$!
trap 'kill "$server" 2>/dev/null || true' EXIT
"$GODOT_MONO" --headless --max-fps 60 --path "$stage" > "$stage/native.log" 2>&1
wait "$server"
trap - EXIT
cat "$stage/server.log"
tail -40 "$stage/native.log"
