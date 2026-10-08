#!/usr/bin/env bash
set -euo pipefail
if [[ $# -lt 2 || ${2:-} != --lease-granted ]]; then
  echo 'Usage: check-detached-shaolin-quests.sh <baseline-repository> --lease-granted [output-directory]' >&2; exit 2
fi
root=$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)
baseline=$(cd "$1" && pwd)
out=${3:-"$root/verification/unit-r1"}
mkdir -p "$out"
if [[ -n ${JIANXIA_TOOLCHAIN_ENV:-} ]]; then source "$JIANXIA_TOOLCHAIN_ENV"; fi
export DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_CLI_USE_MSBUILD_SERVER=0 MSBUILDDISABLENODEREUSE=1
DOTNET=${DOTNET:-$(command -v dotnet || true)}
if [[ -z "$DOTNET" ]]; then echo 'dotnet not available in this executor' >&2; exit 42; fi
python3 "$root/scripts/verify-detached-shaolin-source.py" "$baseline" > "$out/source.json"
"$DOTNET" build "$root/tests/DetachedShaolinQuest/DetachedShaolinQuest.Tests.csproj" --disable-build-servers -m:1 /p:UseSharedCompilation=false /p:RestoreConfigFile="$root/tests/DetachedShaolinQuest/NuGet.Config" /nodeReuse:false -v:minimal 2>&1 | tee "$out/build.log"
"$DOTNET" "$root/tests/DetachedShaolinQuest/bin/Debug/net8.0/DetachedShaolinQuest.Tests.dll" \
  "$baseline/server-business/Online/StarterStory/Resources/original" \
  "$root/server-business/DetachedShaolinQuest/Resources/original/settings/item/quest.txt" | tee "$out/unit.json"
