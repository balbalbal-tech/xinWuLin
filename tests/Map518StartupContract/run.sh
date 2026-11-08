#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/../.."
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export XDG_DATA_HOME="$CLOUD_TOOLCHAIN_ROOT/xdg-data"
assembly=/workspace/scratch/82170c2f696a/map-zoom-center-20261108/tests/WorldMapInputReview/.godot/mono/temp/bin/Debug
printf '%s  %s\n' 09980b2db14ba79fce3ed092ca97ba3c30e2eaf62d7e540ddd03bca26ebde672 "$assembly/Jianxia2.Client.dll" 65af5e86020539edbcb38303509a1382b574ff02ff8ed897f649999b24ed6b4d "$assembly/Jianxia2.Shared.dll" | sha256sum -c -
host=/workspace/scratch/82170c2f696a/cloud-build-validation-20261108/source/server-business/Online/bin/Release/net8.0
python3 tests/Map518StartupContract/prepare.py
dotnet build tests/Map518StartupContract/Map518StartupContract.csproj -c Release -m:1 /p:BuildInParallel=false /p:UseSharedCompilation=false /p:ClientAssemblyDirectory="$assembly" /p:HostAssemblyDirectory="$host" /p:GodotSharp="$CLOUD_TOOLCHAIN_ROOT/dotnet-home/.nuget/packages/godotsharp/4.6.3/lib/net8.0/GodotSharp.dll"
dotnet tests/Map518StartupContract/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll "$PWD" /workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108 "${1:-}"
