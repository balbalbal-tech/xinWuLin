#!/usr/bin/env bash
set -euo pipefail
# Build Shared and Host serially before this script. Never run against a mixed output directory.
# Usage: bash run-actual-dlls.sh ABS_SOURCE ABS_MAPS_PAK ABS_SOURCE_CONFIG ABS_FRESH_OUTPUT [25|8]
source_root="$(realpath "$1")"
pak="$(realpath "$2")"
config="$(realpath "$3")"
out="$4"
map="${5:-8}"
case "$out" in /*) ;; *) echo 'output must be absolute' >&2; exit 2;; esac
[ ! -e "$out" ] || { echo 'fresh output required' >&2; exit 2; }
bin="$source_root/server-business/Online/bin/Debug/net8.0"
for file in Jianxia2.BusinessHost.dll Jianxia2.Shared.dll Jianxia2.BusinessHost.deps.json Jianxia2.BusinessHost.runtimeconfig.json; do
  [ -f "$bin/$file" ] || { echo "missing actual build: $file" >&2; exit 2; }
done
# This project references actual output DLLs and does not silently rebuild product projects.
dotnet build "$source_root/tests/SourceWorldTcp/SourceWorldTcp.csproj" -m:1 --disable-build-servers -p:UseSharedCompilation=false -p:NuGetAudit=false
cp "$source_root/tests/SourceWorldTcp/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" "$bin/"
cp "$source_root/tests/SourceWorldTcp/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.pdb" "$bin/"
dotnet exec --depsfile "$bin/Jianxia2.BusinessHost.deps.json" --runtimeconfig "$bin/Jianxia2.BusinessHost.runtimeconfig.json" \
  "$bin/Jianxia2.BusinessHost.Tests.dll" "$source_root" "$pak" "$config" "$out" "$map"
# private-auth-result-*.json contains ephemeral isolated fixture tokens; never publish these files.
