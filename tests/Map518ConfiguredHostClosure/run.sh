#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/../.."
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export XDG_DATA_HOME="$CLOUD_TOOLCHAIN_ROOT/xdg-data"
python3 tests/Map518ConfiguredHostClosure/prepare.py
host=/workspace/scratch/82170c2f696a/cloud-build-validation-20261108/source/server-business/Online/bin/Release/net8.0
dotnet build tests/Map518ConfiguredHostClosure/Map518ConfiguredHostClosure.csproj -c Release -m:1 /p:BuildInParallel=false /p:UseSharedCompilation=false /p:HostAssemblyDirectory="$host"
dotnet tests/Map518ConfiguredHostClosure/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll "$@"
