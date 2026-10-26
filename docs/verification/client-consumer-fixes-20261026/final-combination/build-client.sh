#!/usr/bin/env bash
set -euo pipefail
cd /workspace/scratch/82170c2f696a
source cumulative-compile-20261025/env.sh
p="$PWD/npc-configured-click-reach-20261026"
# Full actual Godot source build, existing cache/output directories. No Shared project build.
# Unlike historical reproduction, no warning-code demotion or suppression is requested.
NUGET_HTTP_CACHE_PATH="$p/nuget-http" XDG_DATA_HOME="$p/nuget-data" dotnet build "$p/client-build/Client.csproj" -c Release -p:NuGetAudit=true
