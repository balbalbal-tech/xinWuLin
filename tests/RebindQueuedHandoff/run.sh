#!/bin/bash
set -euo pipefail
repo=$(cd "$(dirname "$0")/../.." && pwd)
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
dotnet run --project "$1/Test.csproj" -p:HostAssemblyDirectory=/workspace/scratch/82170c2f696a/cloud-build-validation-20261108/source/server-business/Online/bin/Release/net8.0 -p:UseSharedCompilation=false -p:BuildInParallel=false -- "$repo" "$1/fresh-root" "$repo/client/assets/maps"
