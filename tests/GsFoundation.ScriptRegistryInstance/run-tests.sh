#!/usr/bin/env bash
set -euo pipefail
repo="$(cd "$(dirname "$0")/../.." && pwd)"
foundation="${GS_FOUNDATION_REPO:-$repo}"
output="$repo/runtime/gs-foundation/script-registry-instance/acceptance"
mkdir -p "$output"
: "${GS_ELF:?Set GS_ELF to the fixed original read-only ELF}"
python3 -B "$repo/tests/GsFoundation.ScriptRegistryInstance/verify-contract.py" --elf "$GS_ELF" --foundation-repo "$foundation" --output-dir "$output" | tee "$output/validation.txt"
python3 -B "$repo/tests/GsFoundation.ScriptRegistryInstance/collect-evidence.py" --elf "$GS_ELF" --output-dir "$output/regenerated" | tee "$output/regenerated.txt"
python3 - "$repo" "$output" <<'PY'
from pathlib import Path
import sys
repo,out=map(Path,sys.argv[1:])
for name in ['elf-witness.json','selected-instructions.asm']:
 if(repo/'docs/gs-foundation/script-registry-instance/evidence'/name).read_bytes()!=(out/'regenerated'/name).read_bytes():raise SystemExit('Regeneration mismatch '+name)
print('REGENERATION_PASS:2 deterministic original-evidence files identical; no original execution')
PY
