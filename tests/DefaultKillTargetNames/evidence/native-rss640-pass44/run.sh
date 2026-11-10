#!/bin/bash
set -euo pipefail
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
s=/workspace/scratch/82170c2f696a/main-integration-validation-20261109/default-kill-target-names-native-20261110
[[ "$1" == rss640 && "$2" == names-native-rss640-first01 && "$(pwd -P)" == "$s" ]]
[[ -f "$s/reserved-$2" && ! -e "$s/started-$2" ]]; touch "$s/started-$2"
export TMPDIR="$s/tmp" TRACKER_MANIFEST="$s/manifest.json"
export DOTNET_CLI_HOME="$s/cli-home" NUGET_PACKAGES="$s/nuget-packages" NUGET_HTTP_CACHE_PATH="$s/nuget-http" NUGET_PLUGINS_CACHE_PATH="$s/nuget-plugins" NUGET_SCRATCH="$s/nuget-scratch"
export HOME="$s/home" XDG_RUNTIME_DIR="$s/runtime-dir" TEMP="$s/tmp" TMP="$s/tmp"
export XDG_DATA_HOME="$s/user-data" XDG_CONFIG_HOME="$s/user-config" XDG_CACHE_HOME="$s/user-cache"
export DOTNET_GCHeapHardLimit=0x18000000 # Keep384MiB: shared RSS guard otherwise derives480MiB from process640.
export DOTNET_GENERATE_ASPNET_CERTIFICATE=false
export DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE=true
python - <<'CHECKENV'
import os,pathlib
root=pathlib.Path(os.environ['TRACKER_MANIFEST']).parent
assert os.environ.get('DOTNET_GENERATE_ASPNET_CERTIFICATE')=='false'
print('ASPNET_CERTIFICATE_GENERATION_DISABLED')
for key,leaf in {'HOME':'home','XDG_RUNTIME_DIR':'runtime-dir','TEMP':'tmp','TMP':'tmp','TMPDIR':'tmp','DOTNET_CLI_HOME':'cli-home','NUGET_PACKAGES':'nuget-packages','NUGET_HTTP_CACHE_PATH':'nuget-http','NUGET_PLUGINS_CACHE_PATH':'nuget-plugins','NUGET_SCRATCH':'nuget-scratch','XDG_DATA_HOME':'user-data','XDG_CONFIG_HOME':'user-config','XDG_CACHE_HOME':'user-cache'}.items():
 assert pathlib.Path(os.environ[key])==root/leaf,key
 print('BOUNDED_CACHE',key,str(root/leaf))
CHECKENV
mkdir -p "$TMPDIR" "$HOME" "$XDG_RUNTIME_DIR"
chmod 700 "$XDG_RUNTIME_DIR"
python -c 'import os;v=os.environ.get("DOTNET_GCHeapHardLimit","");assert int(v,16)==402653184,v;print("ACTUAL_MANAGED_HEAP_BYTES",int(v,16))'
python "$s/check_inputs.py"
dotnet build "$s/NativeNames.csproj" -m:1 -p:DirectoryBuildPropsPath="$s/OutPaths.props" -p:UseSharedCompilation=false -p:BuildInParallel=false -p:RestoreConfigFile="$s/NuGet.Config" -v:minimal
"$GODOT_MONO" --headless --max-fps 60 --path "$s"
