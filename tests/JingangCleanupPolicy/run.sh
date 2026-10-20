#!/usr/bin/env bash
set -euo pipefail
here=$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)
: "${DOTNET_ROOT:?Set recovered SDK root}"; : "${NUGET_PACKAGES:?Set existing cache}"
extra=()
if [[ $# -gt 0 ]]; then extra+=("-p:QiReducerSnapshot=$1"); fi
"$DOTNET_ROOT/dotnet" build "$here/JingangCleanupPolicy.csproj" -m:1 -p:NuGetAudit=false "${extra[@]}"
"$DOTNET_ROOT/dotnet" "$here/bin/Debug/net8.0/JingangCleanupPolicy.dll"
