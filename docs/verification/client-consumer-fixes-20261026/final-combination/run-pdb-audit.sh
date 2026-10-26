#!/usr/bin/env bash
set -euo pipefail
cd /workspace/scratch/82170c2f696a
source cumulative-compile-20261025/env.sh
p="$PWD/client-consumer-fixes-20261026/final-combination"
client="$PWD/npc-configured-click-reach-20261026/client-build/.godot/mono/temp/bin/Release"
dotnet "$p/pdb-audit/bin/Release/net8.0/PdbAudit.dll" "$client/Jianxia2.Client.pdb" "$client/Jianxia2.Client.dll" "$p/client-source-inputs.json" "$p"
