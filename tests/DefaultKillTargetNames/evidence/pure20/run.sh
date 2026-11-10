#!/bin/bash
set -euo pipefail
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
s=/workspace/scratch/82170c2f696a/main-integration-validation-20261109/default-kill-target-names-20261110
[[ "$1" == first && "$2" == names-first01 && "$(pwd -P)" == "$s" ]]
[[ -f "$s/reserved-$2" && ! -e "$s/started-$2" ]]; touch "$s/started-$2"
export TRACKER_MANIFEST="$s/manifest.json" POPULATION_INPUT="/workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108/config/new-configured-world/population.packed.v1.json"
export HOME="$s/home"
export TMPDIR="$s/tmp"
export TMP="$s/tmp"
export TEMP="$s/tmp"
export DOTNET_CLI_HOME="$s/cli-home"
export NUGET_PACKAGES="$s/nuget-packages"
export NUGET_HTTP_CACHE_PATH="$s/nuget-http"
export NUGET_PLUGINS_CACHE_PATH="$s/nuget-plugins"
export NUGET_SCRATCH="$s/nuget-scratch"
export XDG_DATA_HOME="$s/user-data"
export XDG_CONFIG_HOME="$s/user-config"
export XDG_CACHE_HOME="$s/user-cache"
export XDG_RUNTIME_DIR="$s/runtime-dir"
export DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE=true
mkdir -p "$TMPDIR" "$XDG_RUNTIME_DIR"; chmod 700 "$XDG_RUNTIME_DIR"
python - <<'CHECK'
import os,pathlib
root=pathlib.Path(os.environ['TRACKER_MANIFEST']).parent
paths={'HOME': 'home', 'TMPDIR': 'tmp', 'TMP': 'tmp', 'TEMP': 'tmp', 'DOTNET_CLI_HOME': 'cli-home', 'NUGET_PACKAGES': 'nuget-packages', 'NUGET_HTTP_CACHE_PATH': 'nuget-http', 'NUGET_PLUGINS_CACHE_PATH': 'nuget-plugins', 'NUGET_SCRATCH': 'nuget-scratch', 'XDG_DATA_HOME': 'user-data', 'XDG_CONFIG_HOME': 'user-config', 'XDG_CACHE_HOME': 'user-cache', 'XDG_RUNTIME_DIR': 'runtime-dir'}
for key,leaf in paths.items():
 assert pathlib.Path(os.environ[key])==root/leaf,key
 print('BOUNDED_CACHE',key,os.environ[key])
v=os.environ.get('DOTNET_GCHeapHardLimit','');assert int(v,16)==402653184;print('ACTUAL_MANAGED_HEAP_BYTES',int(v,16))
CHECK
python "$s/check_inputs.py"
dotnet build "$s/NamesHarness.csproj" -m:1 -p:DirectoryBuildPropsPath="$s/OutPaths.props" -p:UseSharedCompilation=false -p:BuildInParallel=false -v:minimal
dotnet "$s/build/out/NamesHarness.dll"
