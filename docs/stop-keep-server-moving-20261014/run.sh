#!/bin/bash
set -euo pipefail
cd "$(dirname "$0")"
D=/tmp/jianxia-toolchain-20261014/dotnet-8.0.425/dotnet
export DOTNET_CLI_HOME="$PWD/dotnet-home" NUGET_PACKAGES="$PWD/nuget-packages" MSBUILDDISABLENODEREUSE=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1
export LD_LIBRARY_PATH="/tmp/jianxia-runtime-dependencies-20261014/native-build${LD_LIBRARY_PATH:+:$LD_LIBRARY_PATH}"
export TMPDIR="$PWD/tmp"
mkdir -p logs "$TMPDIR"
python3 - <<'PY'
from pathlib import Path
import hashlib,json
s=Path('source');rows=[]
for p in sorted(s.rglob('*')):
 if p.is_file() and not any(x in ('bin','obj') for x in p.parts):rows.append({'path':str(p.relative_to(s)),'bytes':p.stat().st_size,'sha256':hashlib.sha256(p.read_bytes()).hexdigest()})
Path('BUILD_INPUTS.json').write_text(json.dumps(rows,indent=2)+'\n')
PY
for C in Debug Release; do
 for P in MobileCriticalPacketContracts MobileMovementClient MobileRepeatedClient MobileMetricWire MobileRepeatedProfile; do
  "$D" build "source/tests/$P/$P.csproj" -c "$C" --configfile source/NuGet.Config -m:1 -nr:false -p:UseSharedCompilation=false > "logs/$P-build-$C.log" 2>&1
  DLL="source/tests/$P/bin/$C/net8.0/$P.dll"
  case "$P" in
   MobileRepeatedProfile) "$D" "source/tests/$P/bin/$C/net8.0/Jianxia2.BusinessHost.Tests.dll" "$PWD/source" /tmp/jianxia-runtime-dependencies-20261014/maps/maps_s.pak "$PWD/results-$P-$C" > "logs/$P-run-$C.log" 2>&1;;
   MobileMovementClient) "$D" "$DLL" "$PWD/source/server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz" > "logs/$P-run-$C.log" 2>&1;;
   MobileMetricWire) "$D" "$DLL" "$PWD/source/docs/mobile-movement-protocol-20261014/fixtures/source-fixtures.json" "$PWD/source/server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz" > "logs/$P-run-$C.log" 2>&1;;
   *) "$D" "$DLL" > "logs/$P-run-$C.log" 2>&1;;
  esac
  echo "$C $P";tail -1 "logs/$P-run-$C.log"
 done
done
printf "%s\n" "All owned foreground build/run processes completed; no global build-server shutdown (two-slot isolation policy)." > logs/owned-process-completion.log
