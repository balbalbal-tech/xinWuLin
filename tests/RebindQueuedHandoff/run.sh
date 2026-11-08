#!/bin/bash
set -euo pipefail
repo=$(cd "$(dirname "$0")/../.." && pwd)
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
fresh=${2:-"$1/fresh-root"}
# A reusable build directory must never reuse a saved world.
if [[ -e "$fresh" || -L "$fresh" ]]; then echo "fresh_root_required" >&2; exit 2; fi
dotnet run --project "$1/Test.csproj" -p:HostAssemblyDirectory=/workspace/scratch/82170c2f696a/cloud-build-validation-20261108/source/server-business/Online/bin/Release/net8.0 -p:UseSharedCompilation=false -p:BuildInParallel=false -- "$repo" "$fresh" "$repo/client/assets/maps"
