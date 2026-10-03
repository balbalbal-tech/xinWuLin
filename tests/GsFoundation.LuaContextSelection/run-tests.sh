#!/usr/bin/env bash
set -euo pipefail
repo="$(cd "$(dirname "$0")/../.." && pwd)"
foundation="${GS_FOUNDATION_REPO:-$repo}"
output="$repo/runtime/gs-foundation/lua-context-selection/acceptance"
mkdir -p "$output"
: "${GS_ELF:?Set GS_ELF to the fixed original read-only ELF}"
dotnet_bin="${DOTNET:-dotnet}"
"$dotnet_bin" build "$repo/tests/GsFoundation.LuaContextSelection/GsFoundation.LuaContextSelection.Tests.csproj" -c Release -m:1 -p:UseSharedCompilation=false > "$output/build.raw.txt" 2>&1
python3 - "$repo" "$output" <<'PY'
from pathlib import Path
import sys
repo,out=sys.argv[1:];p=Path(out);s=(p/'build.raw.txt').read_text().replace(repo,'<repo>');(p/'build.txt').write_text(s);print(s)
PY
"$dotnet_bin" "$repo/runtime/gs-foundation/lua-context-selection/bin/tests/Release/net8.0/GsFoundation.LuaContextSelection.Tests.dll" "$output" | tee "$output/tests.txt"
python3 -B "$repo/tests/GsFoundation.LuaContextSelection/verify-original.py" --elf "$GS_ELF" --foundation-repo "$foundation" --vectors "$output/selection-vectors.json" --output "$output/original-evidence.json" | tee "$output/original-evidence.txt"
python3 -B "$repo/tests/GsFoundation.LuaContextSelection/collect-evidence.py" --elf "$GS_ELF" --output-dir "$output/regenerated" | tee "$output/regenerated.txt"
python3 - "$repo" "$output" <<'PY'
from pathlib import Path
import sys
repo,out=map(Path,sys.argv[1:])
for name in ['elf-witness.json','selected-instructions.asm']:
 if (repo/'docs/gs-foundation/lua-context-selection/evidence'/name).read_bytes()!=(out/'regenerated'/name).read_bytes():raise SystemExit('Regeneration mismatch '+name)
print('REGENERATION_PASS:2 deterministic original-evidence files identical')
PY
