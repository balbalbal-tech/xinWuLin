set -eu
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
TARGET="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
EXPECTED=/workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108/tests/OrdinaryChaseDirectRecovery
test "$TARGET" = "$EXPECTED"
test "$PWD" = /workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108
export HOME="$TARGET/cache/home" XDG_DATA_HOME="$TARGET/cache/xdg-data" XDG_CONFIG_HOME="$TARGET/cache/xdg-config"
export NUGET_PLUGINS_CACHE_PATH="$TARGET/cache/nuget-plugins"
export DOTNET_CLI_HOME="$TARGET/cache/dotnet-home"
export XDG_CACHE_HOME="$TARGET/cache/xdg"
export XDG_RUNTIME_DIR="$TARGET/cache/xdg-runtime"
export NUGET_PACKAGES="$TARGET/cache/nuget-packages"
export NUGET_HTTP_CACHE_PATH="$TARGET/cache/nuget-http"
export NUGET_SCRATCH="$TARGET/cache/nuget-scratch"
export TMPDIR="$TARGET/tmp" TMP="$TARGET/tmp" TEMP="$TARGET/tmp"
export DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE=true DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 DOTNET_GENERATE_ASPNET_CERTIFICATE=false DOTNET_NOLOGO=1 MSBUILDDISABLENODEREUSE=1
mkdir -p "$TMPDIR" "$XDG_RUNTIME_DIR" "$DOTNET_CLI_HOME"
chmod 700 "$XDG_RUNTIME_DIR"
for name in HOME DOTNET_CLI_HOME XDG_CACHE_HOME XDG_RUNTIME_DIR XDG_DATA_HOME XDG_CONFIG_HOME NUGET_PACKAGES NUGET_HTTP_CACHE_PATH NUGET_SCRATCH NUGET_PLUGINS_CACHE_PATH TMPDIR TMP TEMP; do
 value="${!name}"
 case "$value" in "$TARGET"/*) ;; *) printf 'OUTSIDE_TARGET_CACHE %s\n' "$name"; exit 2;; esac
 printf 'ACTUAL_CACHE %s=%s\n' "$name" "$value"
done
printf 'ACTUAL_GUARD_HEAP DOTNET=%s COMPlus=%s\n' "${DOTNET_GCHeapHardLimit-}" "${COMPlus_GCHeapHardLimit-}"
test "${DOTNET_GCHeapHardLimit-}" = 0x18000000
export COMPlus_GCHeapHardLimit=0x18000000
printf 'BOUND_TARGET=%s CWD=%s CACHE_ROOT=%s\n' "$TARGET" "$PWD" "$TARGET/cache"
python tests/OrdinaryChaseDirectRecovery/verify_inputs.py
mkdir "$TARGET/donor"
cp tests/CurrentSharedIdentity/Build/bin/Release/net8.0/Jianxia2.Shared.dll "$TARGET/donor/"
cp tests/CurrentSharedIdentity/Build/bin/Release/net8.0/Jianxia2.Shared.pdb "$TARGET/donor/"
cp client/assets/maps/10001_wulingmeng/navigation.json.gz "$TARGET/donor/map1-navigation.json.gz"
for phase in Baseline Candidate; do
 dotnet build "$TARGET/$phase/$phase.csproj" -c Release -m:1 -p:UseSharedCompilation=false --configfile "$TARGET/NuGet.Config" -v:q
 dotnet "$TARGET/$phase/bin/Release/net8.0/Chase$phase.dll" "$phase"
done
python tests/OrdinaryChaseDirectRecovery/verify_inputs.py
