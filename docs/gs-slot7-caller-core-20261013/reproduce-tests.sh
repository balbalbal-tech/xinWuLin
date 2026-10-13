#!/usr/bin/env bash
# Requires preinstalled .NET 8.0.425; never downloads software or package dependencies.
set -euo pipefail
HERE="$(cd "$(dirname "$0")" && pwd)"
REPOSITORY="${GS_REPOSITORY_ROOT:-$(cd "$HERE/../.." && pwd)}"
OUT="${GS_VERIFICATION_OUTPUT:-$REPOSITORY/runtime/gs-foundation/slot7-verification}"
SDK="${DOTNET:?Set DOTNET to the existing dotnet 8.0.425 executable}"
mkdir -p "$OUT/logs"
export DOTNET_ROOT="$(dirname "$SDK")" DOTNET_CLI_HOME="$OUT/dotnet-home"
export DOTNET_NOLOGO=1 DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 DOTNET_CLI_TELEMETRY_OPTOUT=1
export DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE=true MSBUILDDISABLENODEREUSE=1
export SLOT7_SOURCE_DIRECTORY="$HERE/source" SLOT7_ACTUAL_RESULTS="$OUT/logs/actual-slot7-results.json"
exec 9>"${GS_SDK_LOCK:-$REPOSITORY/.sdk-owner.lock}"
flock -n 9 || { echo 'SDK lock busy'; exit 75; }
if pgrep -x dotnet >/dev/null; then echo 'Existing dotnet process; refusing concurrent SDK'; exit 75; fi
OWNER="${GS_SDK_OWNER:-$REPOSITORY/.sdk-owner}"
printf 'gs-slot7-caller build/tests %s\n' "$(date -u +%FT%TZ)" > "$OWNER"
trap 'printf "released by gs-slot7-caller build/tests at %s\n" "$(date -u +%FT%TZ)" > "$OWNER"' EXIT
printf 'START %s\n' "$(date -u +%FT%TZ)"
test "$("$SDK" --version)" = "8.0.425"
project="$REPOSITORY/tests/GsSlot7RelationCaller/GsSlot7RelationCaller.csproj"
"$SDK" restore "$project" --configfile "$HERE/offline.NuGet.Config" --disable-parallel -p:NuGetAudit=false -p:BuildInParallel=false -p:MSBuildEnableWorkloadResolver=false -m:1
"$SDK" build "$project" --configuration Release --no-restore -p:UseSharedCompilation=false -p:BuildInParallel=false -p:MSBuildEnableWorkloadResolver=false -m:1
"$SDK" "$REPOSITORY/runtime/gs-foundation/slot7-caller/bin/tests/Release/net8.0/GsSlot7RelationCaller.dll"
python3 - "$REPOSITORY" "$OUT" <<'PY'
import json,pathlib,hashlib,sys,gzip
root=pathlib.Path(sys.argv[1]);out=pathlib.Path(sys.argv[2]); rows=[]
for kind in ['module','tests']:
 p=root/f'runtime/gs-foundation/slot7-caller/obj/{kind}/project.assets.json';d=json.loads(p.read_text())
 assert not d['project']['restore'].get('sources'),p
 assert all(v['type']=='project' for v in d['libraries'].values()),p
 rows.append({'path':str(p.relative_to(root)),'sha256':hashlib.sha256(p.read_bytes()).hexdigest(),'sources':d['project']['restore'].get('sources',{}),'package_count':0,'libraries':{k:v['type'] for k,v in d['libraries'].items()}})
(out/'logs/offline-assets-audit.json').write_text(json.dumps(rows,indent=2)+'\n')
p=out/'logs/actual-slot7-results.json';z=gzip.compress(p.read_bytes(),compresslevel=9,mtime=0);p.with_suffix('.json.gz').write_bytes(z)
print('PASS: two project.assets; empty sources; package count 0; actual gzip mtime=0')
PY
printf 'END %s\n' "$(date -u +%FT%TZ)"
