#!/bin/bash
set -euo pipefail
cd "$(dirname "$0")"; source env.sh
mkdir -p dotnet-home nuget-packages tmp logs
C=${1:-Debug}
for TREE in baseline-source source; do
 TAG=initial-$TREE-$C
 test ! -e "logs/$TAG-build.log" && test ! -e "results-$TAG"
 "$D" build "$TREE/tests/MobileReadySubjectAdmission/MobileReadySubjectAdmission.csproj" -c "$C" --configfile "$TREE/NuGet.Config" -m:1 -nr:false -p:UseSharedCompilation=false --disable-build-servers > "logs/$TAG-build.log" 2>&1
 EXTRA=(); if [[ "$TREE" == baseline-source ]]; then EXTRA=(--baseline-proof); fi
 "$D" "$TREE/tests/MobileReadySubjectAdmission/bin/$C/net8.0/Jianxia2.BusinessHost.Tests.dll" "$PWD/$TREE" /tmp/jianxia-runtime-dependencies-20261014/maps/maps_s.pak "$PWD/results-$TAG" "${EXTRA[@]}" > "logs/$TAG-run.log" 2>&1
 tail -8 "logs/$TAG-run.log"
done
