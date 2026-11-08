#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/../.."
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export XDG_RUNTIME_DIR="$CLOUD_TOOLCHAIN_ROOT/xdg-runtime"
echo "7790066cf15dbdfe2143b4eed163d89160cdc86b640d7a7346280ed593d4bf6a  tools/map518-npc-source/client-code/NpcPanelCache.cs" | sha256sum -c -
dotnet build tests/Map518PanelSelection/Map518PanelSelection.csproj -c Release -m:1 /p:BuildInParallel=false /p:UseSharedCompilation=false
dotnet tests/Map518PanelSelection/bin/Release/net8.0/Map518PanelSelection.dll
