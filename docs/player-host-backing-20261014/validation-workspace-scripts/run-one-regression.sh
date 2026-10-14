#!/bin/bash
set -euo pipefail
cd "$(dirname "$0")"; source env.sh
C=$1; P=$2; tag=$3
"$D" build "source/tests/$P/$P.csproj" -c "$C" --configfile source/NuGet.Config -m:1 -nr:false -p:UseSharedCompilation=false --disable-build-servers > "logs/$tag-$P-build-$C.log" 2>&1
NAME=$(python3 -c 'import sys,xml.etree.ElementTree as E; t=E.parse(sys.argv[1]); print(next((x.text for x in t.iter("AssemblyName")),sys.argv[2]))' "source/tests/$P/$P.csproj" "$P")
DLL="source/tests/$P/bin/$C/net8.0/$NAME.dll"
if [[ "$P" == MobileAttributeAdmissionServer ]]; then
 "$D" "$DLL" > "logs/$tag-$P-run-$C.log" 2>&1
else
 "$D" "$DLL" "$PWD/source" /tmp/jianxia-runtime-dependencies-20261014/maps/maps_s.pak "$PWD/results-$tag-$P-$C" > "logs/$tag-$P-run-$C.log" 2>&1
fi
cat "logs/$tag-$P-run-$C.log"
