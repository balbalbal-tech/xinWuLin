#!/usr/bin/env bash
set -euo pipefail
if [[ $# -lt 2 || $2 != --lease-granted ]]; then echo 'Usage: check-task273-navigation-model.sh <baseline-root> --lease-granted' >&2; exit 2; fi
root=$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)
baseline=$(cd "$1" && pwd)
if [[ -n ${JIANXIA_TOOLCHAIN_ENV:-} ]]; then source "$JIANXIA_TOOLCHAIN_ENV"; fi
export DOTNET_CLI_USE_MSBUILD_SERVER=0 MSBUILDDISABLENODEREUSE=1
mkdir -p "$root/verification/model-r1"
dotnet build "$root/tests/Task273Navigation/Task273Navigation.Tests.csproj" --disable-build-servers -m:1 /nodeReuse:false /p:UseSharedCompilation=false "/p:BaselineRoot=$baseline" "/p:RestoreConfigFile=$root/tests/Task273Navigation/NuGet.Config" -v:minimal | tee "$root/verification/model-r1/build.log"
dotnet "$root/tests/Task273Navigation/bin/Debug/net8.0/Task273Navigation.Tests.dll" | tee "$root/verification/model-r1/result.json"
