#!/bin/bash
set -euo pipefail
cd "$(dirname "$0")"
source env.sh
C=${1:?Debug or Release}
LABEL=${2:-final}
build() { "$D" build "source/tests/$1/$1.csproj" -c "$C" --configfile source/NuGet.Config -m:1 -nr:false -p:UseSharedCompilation=false > "logs/$LABEL-$1-build-$C.log" 2>&1; }
exe() { local name; name=$(python3 -c 'import sys,xml.etree.ElementTree as E; t=E.parse(sys.argv[1]); print(next((x.text for x in t.iter("AssemblyName")),sys.argv[2]))' "source/tests/$1/$1.csproj" "$1"); printf 'source/tests/%s/bin/%s/net8.0/%s.dll' "$1" "$C" "$name"; }
for P in MobileAttributeAdmission MobileAttributeAdmissionServer MobileBootstrapPresentation MobileBootstrapGodotControl MobileMovementClient MobileRepeatedClient MobileRunAnimation MobileClockContract; do
 build "$P"
 if [[ "$P" == MobileAttributeAdmission ]]; then
  "$D" "$(exe "$P")" "$PWD/source" /tmp/jianxia-runtime-dependencies-20261014/maps/maps_s.pak "$PWD/results-$LABEL-$P-$C" > "logs/$LABEL-$P-run-$C.log" 2>&1
 else
  "$D" "$(exe "$P")" > "logs/$LABEL-$P-run-$C.log" 2>&1
 fi
 echo "$C $P"; tail -1 "logs/$LABEL-$P-run-$C.log"
done
for P in MobileNativePing MobileRepeatedProfile; do
 build "$P"
 "$D" "$(exe "$P")" "$PWD/source" /tmp/jianxia-runtime-dependencies-20261014/maps/maps_s.pak "$PWD/results-$LABEL-$P-$C" > "logs/$LABEL-$P-run-$C.log" 2>&1
 echo "$C $P"; tail -1 "logs/$LABEL-$P-run-$C.log"
done
