#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/../.."
source /workspace/scratch/82170c2f696a/cloud-toolchain-20261108/env.sh
export XDG_DATA_HOME="$CLOUD_TOOLCHAIN_ROOT/xdg-data"
shared=/workspace/scratch/82170c2f696a/map-zoom-center-20261108/tests/WorldMapInputReview/.godot/mono/temp/bin/Debug/Jianxia2.Shared.dll
echo "65af5e86020539edbcb38303509a1382b574ff02ff8ed897f649999b24ed6b4d  $shared" | sha256sum -c -
dotnet build tests/Map518AdmissionCandidate/Map518AdmissionCandidate.csproj -c Release -m:1 /p:BuildInParallel=false /p:UseSharedCompilation=false /p:SharedAssembly="$shared"
dotnet tests/Map518AdmissionCandidate/bin/Release/net8.0/Map518AdmissionCandidate.dll "$PWD" docs/map518-admission-preflight-20261108/candidate.json
