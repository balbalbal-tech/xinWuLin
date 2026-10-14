#!/bin/bash
set -euo pipefail
cd "$(dirname "$0")"; source env.sh
tag=${1:-final-v10}
run_one() {
 local C=$1 P=$2
 "$D" build "source/tests/$P/$P.csproj" -c "$C" --configfile source/NuGet.Config -m:1 -nr:false -p:UseSharedCompilation=false --disable-build-servers > "logs/$tag-$P-build-$C.log" 2>&1
 local NAME; NAME=$(python3 -c 'import sys,xml.etree.ElementTree as E; t=E.parse(sys.argv[1]); print(next((x.text for x in t.iter("AssemblyName")),sys.argv[2]))' "source/tests/$P/$P.csproj" "$P")
 local DLL="source/tests/$P/bin/$C/net8.0/$NAME.dll"
 case "$P" in
  MobileAttributeAdmissionServer) "$D" "$DLL" > "logs/$tag-$P-run-$C.log" 2>&1;;
  *) "$D" "$DLL" "$PWD/source" /tmp/jianxia-runtime-dependencies-20261014/maps/maps_s.pak "$PWD/results-$tag-$P-$C" > "logs/$tag-$P-run-$C.log" 2>&1;;
 esac
 echo "$C $P"; tail -1 "logs/$tag-$P-run-$C.log"
}
# First preserve the exact existing Idle fault/retirement regression.
run_one Debug MobileRuntimeAdmission
./run-smoke.sh Release "$tag-new"
for C in Debug Release; do
 for P in MobileRuntimeAdmission MobileMetricTransaction MobileRepeatedProfile MobileAttributeAdmissionServer; do
  if [[ "$C:$P" != Debug:MobileRuntimeAdmission ]]; then run_one "$C" "$P"; fi
 done
done
