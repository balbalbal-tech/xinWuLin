#!/bin/bash
set -euo pipefail
T=/workspace/scratch/82170c2f696a/training-rejection-guidance-validation-20261110
[ "$#" -eq 2 ] && [ "$1" = first ] && [ "$2" = first01 ]
[ "$(realpath "$PWD")" = "$T" ] && [ "$(realpath "${BASH_SOURCE[0]}")" = "$T/run.sh" ]
python "$T/verify_inputs.py" --started first first01
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export HOME="$T/home" DOTNET_CLI_HOME="$T/dotnet-home" NUGET_PACKAGES="$T/nuget-packages" NUGET_HTTP_CACHE_PATH="$T/nuget-http-cache" NUGET_SCRATCH="$T/nuget-scratch" NUGET_PLUGINS_CACHE_PATH="$T/nuget-plugins-cache"
export XDG_CONFIG_HOME="$T/user-config" XDG_DATA_HOME="$T/user-data" XDG_CACHE_HOME="$T/user-cache" XDG_RUNTIME_DIR="$T/xdg-runtime"
export TMPDIR="$T/tmp" TEMP="$T/tmp" TMP="$T/tmp" DOTNET_BUNDLE_EXTRACT_BASE_DIR="$T/bundle" MSBuildUserExtensionsPath="$T/msbuild-user"
export DOTNET_GCHeapHardLimit=0x10000000 DOTNET_GENERATE_ASPNET_CERTIFICATE=false DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE=true
mkdir -p "$HOME" "$DOTNET_CLI_HOME" "$NUGET_HTTP_CACHE_PATH" "$NUGET_SCRATCH" "$NUGET_PLUGINS_CACHE_PATH" "$XDG_CONFIG_HOME" "$XDG_DATA_HOME" "$XDG_CACHE_HOME" "$XDG_RUNTIME_DIR" "$TMPDIR" "$DOTNET_BUNDLE_EXTRACT_BASE_DIR" "$MSBuildUserExtensionsPath"
python "$T/verify_inputs.py" --environment
dotnet build "$T/Notice.csproj" --disable-build-servers -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false -nodeReuse:false -p:NuGetAudit=false -v:minimal
dotnet "$T/bin/Debug/net8.0/TrainingRejectionGuidance.dll"
