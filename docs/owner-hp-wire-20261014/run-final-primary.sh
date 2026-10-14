#!/bin/bash
set -euo pipefail
cd "$(dirname "$0")"
source env.sh
python3 snapshot_inputs.py
for C in Debug Release; do
 "$D" build source/tests/MobileAttributeAdmission/MobileAttributeAdmission.csproj -c "$C" --configfile source/NuGet.Config -m:1 -nr:false -p:UseSharedCompilation=false > "logs/restored-MobileAttributeAdmission-build-$C.log" 2>&1
 "$D" source/tests/MobileAttributeAdmission/bin/$C/net8.0/Jianxia2.BusinessHost.Tests.dll "$PWD/source" /tmp/jianxia-runtime-dependencies-20261014/maps/maps_s.pak "$PWD/results-restored-MobileAttributeAdmission-$C" > "logs/restored-MobileAttributeAdmission-run-$C.log" 2>&1
 tail -1 "logs/restored-MobileAttributeAdmission-run-$C.log"
done
bash build-godot.sh
bash run-godot.sh godot-final > logs/godot-final-summary.log 2>&1
"$D" build-server shutdown > logs/shutdown.log 2>&1
python3 audit_outputs.py
