#!/bin/bash
set -euo pipefail
cd "$(dirname "$0")"; source env.sh
mkdir -p dotnet-home nuget-packages tmp logs
TAG=${1:-v2-positive}
for C in Debug Release; do
 for P in MobileReadySubjectAdmission MobilePlayerBacking MobileRuntimeAdmission MobileMetricTransaction MobileRepeatedProfile MobileAttributeAdmissionServer; do
  LOG="$TAG-$P-$C"
  test ! -e "logs/$LOG-build.log" && test ! -e "results-$LOG"
  "$D" build "source/tests/$P/$P.csproj" -c "$C" --configfile source/NuGet.Config -m:1 -nr:false -p:UseSharedCompilation=false --disable-build-servers > "logs/$LOG-build.log" 2>&1
  NAME=$(python3 -c 'import sys,xml.etree.ElementTree as E; print(next((x.text for x in E.parse(sys.argv[1]).iter("AssemblyName")),sys.argv[2]))' "source/tests/$P/$P.csproj" "$P")
  DLL="source/tests/$P/bin/$C/net8.0/$NAME.dll"
  if [[ "$P" == MobileAttributeAdmissionServer ]]; then
   "$D" "$DLL" > "logs/$LOG-run.log" 2>&1
  else
   "$D" "$DLL" "$PWD/source" /tmp/jianxia-runtime-dependencies-20261014/maps/maps_s.pak "$PWD/results-$LOG" > "logs/$LOG-run.log" 2>&1
  fi
  echo "$C $P"; tail -1 "logs/$LOG-run.log"
 done
done
