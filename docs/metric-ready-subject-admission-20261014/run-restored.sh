#!/bin/bash
set -euo pipefail
cd "$(dirname "$0")"; source env.sh
python3 - <<'PY'
from pathlib import Path
import hashlib,json
r=Path('.')
pins=json.loads((r/'review-snapshot-v2/MANIFEST.json').read_text())['files']
for x in pins: assert hashlib.sha256((r/'source'/x['path']).read_bytes()).hexdigest()==x['sha256'],x['path']
(r/'FINAL_INPUTS_UNCHANGED.json').write_text(json.dumps({'matchesReviewedV2':True,'files':pins},indent=2)+'\n')
PY
for C in Debug Release; do
 for P in MobileReadySubjectAdmission MobilePlayerBacking; do
  TAG=restored-$P-$C
  test ! -e "logs/$TAG-build.log" && test ! -e "results-$TAG"
  "$D" build "source/tests/$P/$P.csproj" -c "$C" --configfile source/NuGet.Config -m:1 -nr:false -p:UseSharedCompilation=false --disable-build-servers > "logs/$TAG-build.log" 2>&1
  "$D" "source/tests/$P/bin/$C/net8.0/Jianxia2.BusinessHost.Tests.dll" "$PWD/source" /tmp/jianxia-runtime-dependencies-20261014/maps/maps_s.pak "$PWD/results-$TAG" > "logs/$TAG-run.log" 2>&1
  echo "$C $P restored";tail -1 "logs/$TAG-run.log"
 done
done
