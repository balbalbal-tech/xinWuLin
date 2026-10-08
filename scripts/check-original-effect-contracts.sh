#!/usr/bin/env bash
set -euo pipefail
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
: "${GODOT:?source shared-game-dev-tools-20261004/env.sh first}"
OUT="${1:-$ROOT/validation/original-effects/headless-final}"
mkdir -p "$OUT"
# Run serially; optional GC cap can be set by a resource-constrained caller.
dotnet build "$ROOT/client/Jianxia2.Client.csproj" --no-restore -m:1 -nodeReuse:false -p:UseSharedCompilation=false --verbosity minimal > "$OUT/build.log" 2>&1
LUOHAN_VISUAL_QA_OUTPUT="$OUT" "$GODOT" --headless --audio-driver Dummy --path "$ROOT/client" res://SkillVisual/QA/LuohanUnityVisualAcceptance.tscn > "$OUT/run.log" 2>&1
if grep -Eq '^ERROR:|LUOHAN_UNITY_VISUAL_FAILED' "$OUT/run.log"; then cat "$OUT/run.log"; exit 1; fi
python3 - "$OUT/luohan-unity-visual-report.json" <<'PY'
import json,sys
r=json.load(open(sys.argv[1])); assert r['success'] and not r['renderingTested'];print(r['assertions'],'headless assertions passed')
PY
