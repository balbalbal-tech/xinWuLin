#!/usr/bin/env bash
set -euo pipefail
# Usage: DOTNET=/verified/sdk/dotnet NATIVE_LUA_DIR=/verified/bridge ./run.sh /new/output
HERE=$(cd "$(dirname "$0")" && pwd); ROOT=$(cd "$HERE/../.." && pwd)
OUT=${1:?new output directory}; mkdir "$OUT"; OUT=$(cd "$OUT" && pwd)
DOTNET=${DOTNET:-dotnet}; export LD_LIBRARY_PATH="${NATIVE_LUA_DIR:?verified rebuilt Lua bridge required}${LD_LIBRARY_PATH:+:$LD_LIBRARY_PATH}"
"$DOTNET" build "$ROOT/server-business/Online/Jianxia2.BusinessHost.csproj" -c Release --nologo -m:1 > "$OUT/host-build.log"
for suite in Service MixedHistory ColdTamper HostDispatch; do
 "$DOTNET" build "$HERE/$suite/Probe.csproj" -c Release --nologo -m:1 > "$OUT/$suite-build.log"
 python3 - "$ROOT" "$HERE/$suite/bin/Release/net8.0" <<'PY'
from pathlib import Path
import sys,shutil
src=Path(sys.argv[1])/'server-business/Online/bin/Release/net8.0';dst=Path(sys.argv[2])
for p in src.iterdir():
 if p.is_dir():shutil.copytree(p,dst/p.name,dirs_exist_ok=True)
PY
done
"$DOTNET" "$HERE/Service/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll" "$ROOT" "$OUT/fresh" > "$OUT/service.log"
"$DOTNET" "$HERE/MixedHistory/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll" "$ROOT" "$OUT/mixed" > "$OUT/mixed.log"
python3 "$HERE/create_tamper_cases.py" "$OUT/fresh" "$OUT/mixed-legacy-control" "$OUT/tamper"
"$DOTNET" "$HERE/ColdTamper/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll" "$ROOT" "$OUT/tamper" "$OUT/fresh" "$OUT/mixed-legacy-control" > "$OUT/tamper.log"
"$DOTNET" "$HERE/HostDispatch/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll" "$ROOT" "$OUT/host-fresh" > "$OUT/host-dispatch.log"
echo 'PASS service, mixed history, cold tamper, production Host dispatcher'
