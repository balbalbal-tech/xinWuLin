#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
test "$PWD" = "/workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108/tests/WorldMapOriginalPortalLabelsNative"
test -f first-01.started
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export PYTHONDONTWRITEBYTECODE=1 DOTNET_GCHeapHardLimit=0x18000000 COMPlus_GCHeapHardLimit=0x18000000
export HOME="$PWD/home" DOTNET_CLI_HOME="$PWD/cli-home" TMPDIR="$PWD/tmp" TMP="$PWD/tmp" TEMP="$PWD/tmp"
export NUGET_PACKAGES="$PWD/local-packages" NUGET_HTTP_CACHE_PATH="$PWD/nuget-http" NUGET_SCRATCH="$PWD/nuget-scratch" NUGET_PLUGINS_CACHE_PATH="$PWD/nuget-plugins"
export XDG_DATA_HOME="$PWD/xdg-data" XDG_CONFIG_HOME="$PWD/xdg-config" XDG_CACHE_HOME="$PWD/xdg-cache" XDG_RUNTIME_DIR="$PWD/xdg-runtime"
export DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE=true DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 DOTNET_GENERATE_ASPNET_CERTIFICATE=false DOTNET_ADD_GLOBAL_TOOLS_TO_PATH=false DOTNET_NOLOGO=true
mkdir -p "$HOME" "$DOTNET_CLI_HOME" "$TMPDIR" "$NUGET_HTTP_CACHE_PATH" "$NUGET_SCRATCH" "$NUGET_PLUGINS_CACHE_PATH" "$XDG_DATA_HOME" "$XDG_CONFIG_HOME" "$XDG_CACHE_HOME"
mkdir -m 700 "$XDG_RUNTIME_DIR"
python3 prepare.py prepare
dotnet restore WorldMapOriginalPortalLabelsNative.csproj --configfile "$PWD/NuGet.Config" /p:NuGetAudit=false
dotnet build WorldMapOriginalPortalLabelsNative.csproj --no-restore -c Debug -m:1 /p:BuildInParallel=false /p:UseSharedCompilation=false /p:CreateSymbolicLinksForCopyLocalIfPossible=true
python3 prepare.py verify
set +e
"$GODOT_MONO" --headless --max-fps 60 --path "$PWD"
result=$?
set -e
python3 prepare.py verify
exit "$result"
