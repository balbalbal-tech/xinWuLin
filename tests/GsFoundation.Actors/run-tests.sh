#!/usr/bin/env bash
set -euo pipefail
repo="$(cd "$(dirname "$0")/../.." && pwd)"
output="$repo/runtime/gs-foundation/actors/acceptance"
mkdir -p "$output"
dotnet_bin="${DOTNET:-dotnet}"
"$dotnet_bin" build "$repo/tests/GsFoundation.Actors/Recovered.GsActors.Tests.csproj" -c Release -m:1 -p:UseSharedCompilation=false > "$output/build.raw.txt" 2>&1
python - "$repo" "$output" <<'PY'
from pathlib import Path
import sys
root,out=sys.argv[1:];p=Path(out);s=(p/'build.raw.txt').read_text().replace(root,'<repo>');(p/'build.txt').write_text(s);print(s)
PY
"$dotnet_bin" "$repo/runtime/gs-foundation/actors/bin/tests/Release/net8.0/Recovered.GsActors.Tests.dll" "$output" | tee "$output/tests.txt"
if [[ -n "${GS_ELF:-}" ]]; then
  python -B "$repo/tests/GsFoundation.Actors/verify-elf.py" --elf "$GS_ELF" --output "$output/static-evidence.json" | tee "$output/static-evidence.txt"
else
  printf '%s\n' 'Original ELF checks NOT RUN; set GS_ELF to the fixed read-only input' | tee "$output/static-evidence.txt"
fi
