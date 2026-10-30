#!/usr/bin/env bash
set -euo pipefail
cd /workspace/scratch/82170c2f696a
source recovery-2350/tools/environment.sh
r="$PWD/recovery-2350/client/ordinary-death-interaction"
python - <<'PY'
import shutil
assert shutil.disk_usage('.').free-36_000_000>=8_500_000_000,'native pre-copy disk floor'
PY
python recovery-2350/run_bounded.py --timeout 90 --total-mib 2048 --process-mib 1536 --log "$r/native-build1.log" -- dotnet build "$r/native/SourceActorProbe.csproj" -m:1 -nodeReuse:false -p:UseSharedCompilation=false -p:RestoreSources="$GODOT_NUGET_SOURCE" --nologo
python recovery-2350/run_bounded.py --timeout 45 --total-mib 2048 --process-mib 1536 --log "$r/native-run1.log" -- "$GODOT_BIN" --headless --path "$r/native"
