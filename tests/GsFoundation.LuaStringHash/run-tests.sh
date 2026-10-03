#!/usr/bin/env bash
set -euo pipefail
repo="$(cd "$(dirname "$0")/../.." && pwd)"
output="$repo/runtime/gs-foundation/lua-string-hash/acceptance"
mkdir -p "$output"
: "${GS_ELF:?Set GS_ELF to the fixed decoded ELF}"
dotnet_bin="${DOTNET:-dotnet}"
"$dotnet_bin" build "$repo/tests/GsFoundation.LuaStringHash/GsFoundation.LuaStringHash.Tests.csproj" -c Release -m:1 -p:UseSharedCompilation=false > "$output/build.raw.txt" 2>&1
"$dotnet_bin" "$repo/runtime/gs-foundation/lua-string-hash/bin/tests/Release/net8.0/GsFoundation.LuaStringHash.Tests.dll" "$output" | tee "$output/tests.txt"
python3 -B "$repo/tests/GsFoundation.LuaStringHash/verify-original.py" --elf "$GS_ELF" --vectors "$output/hash-vectors.json" --probes "$output/index-probes.json" --output "$output/original-evidence.json" | tee "$output/original-evidence.txt"
python3 -B "$repo/tests/GsFoundation.LuaStringHash/collect-evidence.py" --elf "$GS_ELF" --output-dir "$output/regenerated" | tee "$output/regenerated.txt"
python3 -B - "$repo" "$output" <<'PY'
from pathlib import Path
import sys,json
repo,out=map(Path,sys.argv[1:]);e=repo/'docs/gs-foundation/lua-string-hash/evidence'
for name in ['elf-witness.json','selected-instructions.asm']:
 if (out/'regenerated'/name).read_bytes()!=(e/name).read_bytes():raise AssertionError('original evidence regeneration mismatch '+name)
text=(out/'build.raw.txt').read_text().replace(str(repo),'<repo>');(out/'build.txt').write_text(text)
if text.count('Build succeeded.')!=1 or '0 Warning(s)'not in text or '0 Error(s)'not in text:raise AssertionError('Release build not clean')
print('RELEASE_BUILD_PASS: 0 warnings / 0 errors; EVIDENCE_REGENERATION_PASS: 2 files identical')
PY
