#!/usr/bin/env bash
set -euo pipefail
# Args: frozen source-built Host bin directory; prior synthetic test world JSON.
# This never launches the Host or writes the supplied world file.
here=$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)
: "${DOTNET_ROOT:?Set recovered .NET SDK root}"; : "${NUGET_PACKAGES:?Set existing package cache}"
"$DOTNET_ROOT/dotnet" build "$here/JingangRootArithmetic.csproj" -m:1 -p:UseSharedCompilation=false -p:NuGetAudit=false -p:HostSnapshot="$1" -p:ContractsInHost="${CONTRACTS_IN_HOST:-false}"
"$DOTNET_ROOT/dotnet" "$here/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" "$2"
