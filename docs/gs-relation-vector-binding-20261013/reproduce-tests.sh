#!/usr/bin/env bash
# Local Roslyn + explicit net8 refs only. No restore/MSBuild/NuGet/network.
set -euo pipefail
HERE="$(cd "$(dirname "$0")" && pwd)"
REPOSITORY="${GS_REPOSITORY_ROOT:-$(cd "$HERE/../.." && pwd)}"
LOCK_ROOT="${GS_SDK_LOCK_ROOT:-$REPOSITORY}"
SDK="${DOTNET:?Set DOTNET to existing 8.0.425 executable}"
OUT="${GS_VERIFICATION_OUTPUT:-$REPOSITORY/runtime/gs-foundation/relation-binding/verification}"
mkdir -p "$OUT"
export DOTNET_ROOT="$(dirname "$SDK")" DOTNET_CLI_HOME="$OUT/dotnet-home"
export DOTNET_NOLOGO=1 DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 DOTNET_CLI_TELEMETRY_OPTOUT=1
export DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE=true MSBUILDDISABLENODEREUSE=1
exec 9>"${GS_SDK_LOCK:-$LOCK_ROOT/.sdk-owner.lock}"
flock -n 9 || { echo 'SDK lock busy'; exit 75; }
if pgrep -x dotnet >/dev/null; then echo 'Existing dotnet process; refusing concurrency'; exit 75; fi
OWNER="${GS_SDK_OWNER:-$LOCK_ROOT/.sdk-owner}"
printf 'relation binding local CSC build/tests %s\n' "$(date -u +%FT%TZ)" > "$OWNER"
trap 'printf "released relation binding local CSC at %s\n" "$(date -u +%FT%TZ)" > "$OWNER"' EXIT
python3 "$HERE/prepare-fixtures.py" --output "$OUT/packaged-fixtures"
export BINDING_ORACLE_DIRECTORY="${BINDING_ORACLE_DIRECTORY:-$OUT/packaged-fixtures}"
export BINDING_ACTUAL_RESULTS="$OUT/actual-binding.json"
export SLOT7_SOURCE_DIRECTORY="$REPOSITORY/docs/gs-slot7-caller-core-20261013/source"
export SLOT7_ACTUAL_RESULTS="$OUT/actual-legacy.json"
python3 "$HERE/compile-local.py" --repository "$REPOSITORY" --sdk "$SDK" --output "$OUT"
"$SDK" "$OUT/GsRelationVectorBinding.dll"
"$SDK" "$OUT/GsRelationVectorBindingLegacyRegression.dll"
python3 - "$OUT" <<'PY'
import gzip,json,pathlib,sys
out=pathlib.Path(sys.argv[1])
for name in ('actual-binding','actual-legacy'):
 p=out/(name+'.json');p.with_suffix('.json.gz').write_bytes(gzip.compress(p.read_bytes(),compresslevel=9,mtime=0))
d=json.loads((out/'actual-binding.json').read_text());(out/'composition_actual.json').write_text(json.dumps(d['composition'],indent=2)+'\n')
PY
