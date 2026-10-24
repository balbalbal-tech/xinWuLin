#!/usr/bin/env bash
set -euo pipefail
HERE=$(cd "$(dirname "$0")" && pwd); ROOT=$(cd "$HERE/../.." && pwd)
SOURCE_ROOT=${SOURCE_ROOT:-$ROOT}; OUT=${1:?fresh output directory}; mkdir "$OUT"; OUT=$(cd "$OUT" && pwd)
DOTNET=${DOTNET:-dotnet}; HOST="$SOURCE_ROOT/server-business/Online/bin/Release/net8.0"
export LD_LIBRARY_PATH="${NATIVE_LUA_DIR:?verified rebuilt Lua bridge required}${LD_LIBRARY_PATH:+:$LD_LIBRARY_PATH}"
# SOURCE_ROOT must carry the frozen normal60 bridge. No original GS or listener.
"$DOTNET" build "$HERE/Probe.csproj" -c Release -m:1 -p:HostOutput="$HOST" > "$OUT/build.log"
python3 - "$HOST" "$HERE/bin/Release/net8.0" <<'PY'
import pathlib,shutil,sys
for p in pathlib.Path(sys.argv[1]).iterdir():
 if p.is_dir():shutil.copytree(p,pathlib.Path(sys.argv[2])/p.name,dirs_exist_ok=True)
PY
"$DOTNET" "$HERE/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll" "$SOURCE_ROOT" "$OUT/fresh" > "$OUT/run.log"
grep -E 'VISUAL_CHECKS_PASS|COLD_PASS' "$OUT/run.log"
