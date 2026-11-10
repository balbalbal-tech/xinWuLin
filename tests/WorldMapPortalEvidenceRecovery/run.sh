#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/../.."
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export PYTHONDONTWRITEBYTECODE=1 TMPDIR="$PWD/tests/WorldMapPortalEvidenceRecovery/tmp"
mkdir -p "$TMPDIR"
python tests/WorldMapPortalEvidenceRecovery/check_bindings.py
dotnet build tests/WorldMapPortalEvidenceRecovery/WorldMapPortalEvidenceRecovery.csproj -c Release -m:1 /p:BuildInParallel=false /p:UseSharedCompilation=false
dotnet tests/WorldMapPortalEvidenceRecovery/bin/Release/net8.0/WorldMapPortalEvidenceRecovery.dll
