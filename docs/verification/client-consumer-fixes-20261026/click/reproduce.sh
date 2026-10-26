#!/usr/bin/env bash
set -euo pipefail
cd /workspace/scratch/82170c2f696a
source cumulative-compile-20261025/env.sh
r="$PWD/verify-combat-reply-route-20261026"
python "$r/checks/extract_selector.py"
DOTNET_CLI_HOME="$r/dotnet-home" dotnet build "$r/checks/Checks.csproj" -c Release -p:NuGetAudit=false
# Pure source-slice + real skill buffers/default-attack selector. Not full controller/UI/network.
dotnet "$r/checks/bin/Release/net8.0/Checks.dll"
