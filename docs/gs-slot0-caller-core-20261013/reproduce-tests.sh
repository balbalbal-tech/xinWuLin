#!/usr/bin/env bash
# Requires an already installed .NET 8.0.425 SDK. Never downloads or installs it.
set -euo pipefail
HERE="$(cd "$(dirname "$0")" && pwd)"
REPOSITORY="${GS_REPOSITORY_ROOT:-$(cd "$HERE/../.." && pwd)}"
CANDIDATE="${GS_VERIFICATION_OUTPUT:-$REPOSITORY/runtime/gs-foundation/slot0-verification}"
SDK="${DOTNET:?Set DOTNET to the existing SDK 8.0.425 dotnet executable}"
mkdir -p "$CANDIDATE/logs"
export DOTNET_ROOT="$(dirname "$SDK")" DOTNET_CLI_HOME="$CANDIDATE/dotnet-home"
export DOTNET_NOLOGO=1 DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 DOTNET_CLI_TELEMETRY_OPTOUT=1
export DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE=true MSBUILDDISABLENODEREUSE=1
export PYTHONDONTWRITEBYTECODE=1
export SLOT0_ORACLE_DIRECTORY="$CANDIDATE/materialized-fixtures"
python3 "$HERE/fixture_transport.py" --materialize "$SLOT0_ORACLE_DIRECTORY"
export SLOT0_ACTUAL_RESULTS="$CANDIDATE/logs/actual-slot0-results.json"
exec 9>"${GS_SDK_LOCK:-$REPOSITORY/.sdk-owner.lock}"
flock -n 9 || { echo 'SDK lock busy'; exit 75; }
if pgrep -x dotnet >/dev/null; then echo 'Existing dotnet process; refusing concurrent SDK use'; exit 75; fi
OWNER="${GS_SDK_OWNER:-$REPOSITORY/.sdk-owner}"
printf 'gs-slot0-caller build/tests %s\n' "$(date -u +%FT%TZ)" > "$OWNER"
trap 'printf "released by gs-slot0-caller build/tests at %s\n" "$(date -u +%FT%TZ)" > "$OWNER"' EXIT
printf 'START %s\n' "$(date -u +%FT%TZ)"
test "$("$SDK" --version)" = "8.0.425"
"$SDK" --version
for name in GsSlot0AttributeCaller GsIndexedAttributeHelpers GsScalarPairAttributeHelpers GsAttributePackets GsCacheReset; do
 project="$REPOSITORY/tests/$name/$name.csproj"
 set -x
 "$SDK" restore "$project" --configfile "$HERE/offline.NuGet.Config" --disable-parallel -p:NuGetAudit=false -p:BuildInParallel=false -p:MSBuildEnableWorkloadResolver=false -m:1
 "$SDK" build "$project" --configuration Release --no-restore -p:UseSharedCompilation=false -p:BuildInParallel=false -p:MSBuildEnableWorkloadResolver=false -m:1
 "$SDK" run --project "$project" --configuration Release --no-build --no-restore
 set +x
done
python3 - "$CANDIDATE" "$REPOSITORY" <<'PY'
import json,pathlib,sys,hashlib
candidate=pathlib.Path(sys.argv[1]); repository=pathlib.Path(sys.argv[2])
assets=[repository/'runtime/gs-foundation'/module/'obj'/kind/'project.assets.json' for module in ['attribute-packets','scalar-pair-helpers','indexed-attribute-helpers','cache-reset','slot0-caller'] for kind in ['module','tests']]
assert len(assets)==10 and all(p.is_file() for p in assets)
rows=[]
for path in assets:
 data=json.loads(path.read_text()); assert not data['project']['restore'].get('sources'),path
 assert all(v['type']=='project' for v in data['libraries'].values()),path
 rows.append({'path':str(path.relative_to(pathlib.Path(sys.argv[2]))),'sha256':hashlib.sha256(path.read_bytes()).hexdigest(),'sources':data['project']['restore'].get('sources',{}),'package_count':0,'libraries':{k:v['type'] for k,v in data['libraries'].items()}})
(candidate/'logs/offline-assets-audit.json').write_text(json.dumps(rows,indent=2)+'\n')
print('PASS: ten asset files; empty sources; package count 0; installed net8 BCL only')
PY
printf 'END %s\n' "$(date -u +%FT%TZ)"
