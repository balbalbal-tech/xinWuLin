#!/bin/bash
set -euo pipefail
cd "$(dirname "$0")"; source env.sh
for C in Debug Release; do
 for P in MobileReceiveBoundary MobileAttributeAdmission MobileAttributeAdmissionServer MobileBootstrapPresentation MobileBootstrapGodotControl MobileMovementClient MobileRepeatedClient MobileRunAnimation MobileClockContract MobileNativePing MobileRepeatedProfile MobileDisconnectFaultCleanup MobileMapSessionIsolation MobileBootstrapHost MobileTransportLifecycle MobileDisconnectLifecycle MobileMetricWire; do
  "$D" build "source/tests/$P/$P.csproj" -c "$C" --configfile source/NuGet.Config -m:1 -nr:false -p:UseSharedCompilation=false > "logs/final-$P-build-$C.log" 2>&1
  NAME=$(python3 -c 'import sys,xml.etree.ElementTree as E; t=E.parse(sys.argv[1]); print(next((x.text for x in t.iter("AssemblyName")),sys.argv[2]))' "source/tests/$P/$P.csproj" "$P")
  DLL="source/tests/$P/bin/$C/net8.0/$NAME.dll"
  case "$P" in
   MobileReceiveBoundary|MobileAttributeAdmission|MobileNativePing|MobileRepeatedProfile|MobileDisconnectFaultCleanup|MobileDisconnectLifecycle) "$D" "$DLL" "$PWD/source" /tmp/jianxia-runtime-dependencies-20261014/maps/maps_s.pak "$PWD/results-final-$P-$C" > "logs/final-$P-run-$C.log" 2>&1;;
   MobileBootstrapHost) "$D" "$DLL" "$PWD/source" /tmp/jianxia-runtime-dependencies-20261014/maps/maps_s.pak "$PWD/source/tests/MobileBootstrapHost/projection/test-projection.json" "$PWD/results-final-$P-$C" > "logs/final-$P-run-$C.log" 2>&1;;
   MobileMetricWire) "$D" "$DLL" "$PWD/source/docs/mobile-movement-protocol-20261014/fixtures/source-fixtures.json" "$PWD/source/server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz" > "logs/final-$P-run-$C.log" 2>&1;;
   *) "$D" "$DLL" > "logs/final-$P-run-$C.log" 2>&1;;
  esac
  echo "$C $P"; tail -1 "logs/final-$P-run-$C.log"
 done
done
