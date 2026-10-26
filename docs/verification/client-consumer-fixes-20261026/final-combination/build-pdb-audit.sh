#!/usr/bin/env bash
set -euo pipefail
cd /workspace/scratch/82170c2f696a
source cumulative-compile-20261025/env.sh
p="$PWD/npc-configured-click-reach-20261026"
NUGET_HTTP_CACHE_PATH="$p/nuget-http" XDG_DATA_HOME="$p/nuget-data" dotnet build client-consumer-fixes-20261026/final-combination/pdb-audit/PdbAudit.csproj -c Release -p:NuGetAudit=true
