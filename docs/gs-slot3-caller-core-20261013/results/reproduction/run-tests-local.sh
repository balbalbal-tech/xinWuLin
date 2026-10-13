#!/usr/bin/env bash
set -euo pipefail
CANDIDATE="${SLOT3_CANDIDATE_ROOT:-$(cd "$(dirname "$0")" && pwd)}"
while [[ ! -d "$CANDIDATE/overlay/server/GS/Slot3AttributeCaller" && "$CANDIDATE" != / ]]; do CANDIDATE="$(dirname "$CANDIDATE")"; done
[[ -d "$CANDIDATE/overlay/server/GS/Slot3AttributeCaller" ]] || { echo "Set SLOT3_CANDIDATE_ROOT to the local candidate directory"; exit 2; }
ROOT="$(dirname "$CANDIDATE")"
SDK="$ROOT/recovered-toolchain-20261012/dotnet-8.0.425/dotnet"
exec 9>"$ROOT/.sdk-owner.lock"
flock -n 9 || { echo 'SDK lock busy'; exit 75; }
if pgrep -x dotnet >/dev/null; then echo 'Existing dotnet process; refusing concurrent SDK use'; exit 75; fi
printf 'gs-slot3-caller build/tests %s\n' "$(date -u +%FT%TZ)" > "$ROOT/.sdk-owner"
trap 'printf "released by gs-slot3-caller build/tests at %s\n" "$(date -u +%FT%TZ)" > "$ROOT/.sdk-owner"' EXIT
export DOTNET_ROOT="$(dirname "$SDK")" DOTNET_CLI_HOME="$CANDIDATE/dotnet-home"
export DOTNET_NOLOGO=1 DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 DOTNET_CLI_TELEMETRY_OPTOUT=1
export DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE=true MSBUILDDISABLENODEREUSE=1
export SLOT3_ACTUAL_RESULTS="$CANDIDATE/logs/actual-slot3-results.json"
export SLOT3_FIXTURE="$CANDIDATE/overlay/docs/gs-slot3-caller-core-20261013/source/oracle/source_scenarios.json"
export SLOT3_LINKED_FIXTURE="$CANDIDATE/overlay/docs/gs-slot3-caller-core-20261013/source/oracle/linked_scenarios.json"
printf 'START %s\n' "$(date -u +%FT%TZ)"
"$SDK" --version
for name in GsSlot3AttributeCaller GsScalarPairAttributeHelpers GsAttributePackets; do
 project="$CANDIDATE/verification-tree/tests/$name/$name.csproj"
 set -x
 "$SDK" restore "$project" --configfile "$CANDIDATE/offline.NuGet.Config" --disable-parallel -p:NuGetAudit=false -p:BuildInParallel=false -p:MSBuildEnableWorkloadResolver=false -m:1
 "$SDK" build "$project" --configuration Release --no-restore -p:UseSharedCompilation=false -p:BuildInParallel=false -p:MSBuildEnableWorkloadResolver=false -m:1
 "$SDK" run --project "$project" --configuration Release --no-build --no-restore
 set +x
done
python3 - "$CANDIDATE" <<'PY'
import json,pathlib,sys,hashlib
candidate=pathlib.Path(sys.argv[1]); assets=list((candidate/'verification-tree').rglob('project.assets.json')); assert len(assets)==6,len(assets)
rows=[]
for path in assets:
 data=json.loads(path.read_text()); assert not data['project']['restore'].get('sources'),path
 assert all(v['type']=='project' for v in data['libraries'].values()),path
 rows.append({'path':str(path.relative_to(candidate)),'sha256':hashlib.sha256(path.read_bytes()).hexdigest(),'sources':data['project']['restore'].get('sources',{}),'package_count':0,'libraries':{k:v['type'] for k,v in data['libraries'].items()}})
(candidate/'logs/offline-assets-audit.json').write_text(json.dumps(rows,indent=2)+'\n')
print('PASS: six asset files; empty sources; package count 0; installed net8 BCL only')
PY
printf 'END %s\n' "$(date -u +%FT%TZ)"
