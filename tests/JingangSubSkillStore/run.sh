#!/usr/bin/env bash
set -euo pipefail
if [ "$#" -ne 3 ]; then echo 'usage: run.sh CHECKOUT ORIGINAL_MAPS_S_PAK FRESH_OUTPUT' >&2; exit 2; fi
root=$(realpath "$1")
pak=$(realpath "$2")
out=$3
: "${DOTNET:=dotnet}"
# Caller supplies the verified rebuilt business Lua bridge via LD_LIBRARY_PATH.
# No original GS executable, socket or existing save is used.
"$DOTNET" build "$root/tests/JingangSubSkillStore/JingangSubSkillStore.csproj" -c Release -m:1 -p:BuildInParallel=false
"$DOTNET" "$root/tests/JingangSubSkillStore/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll" "$root" "$pak" "$out"
