#!/usr/bin/env bash
set -euo pipefail
cd /workspace/scratch/82170c2f696a
export DOTNET_ROOT="$PWD/recovery-20261024/sdk"
export PATH="$DOTNET_ROOT:$PATH"
export DOTNET_CLI_HOME=/tmp/new-configured-world-dotnet
export NUGET_PACKAGES="$PWD/endurance-camp-host/nuget-packages"
dotnet build new-world-source-motion-host-r2-20261026/build/client/Client.csproj -c Release --configfile new-world-source-motion-host-r2-20261026/build/NuGet.Config --disable-build-servers -p:UseSharedCompilation=false 2>&1 | tee new-world-source-motion-host-r2-20261026/results/client-build.log
