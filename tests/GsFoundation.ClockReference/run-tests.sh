#!/usr/bin/env bash
set -euo pipefail
repo="$(cd "$(dirname "$0")/../.." && pwd)"
foundation="${GS_FOUNDATION_REPO:-$repo}"
output="$repo/runtime/gs-foundation/clock-reference/acceptance"
mkdir -p "$output"
: "${GS_ELF:?Set GS_ELF to the fixed original read-only ELF}"
dotnet_bin="${DOTNET:-dotnet}"
"$dotnet_bin" build "$repo/tests/GsFoundation.ClockReference/Recovered.GsClockReference.Tests.csproj" -c Release -m:1 -p:UseSharedCompilation=false > "$output/build.raw.txt" 2>&1
python3 - "$repo" "$output" <<'PY'
from pathlib import Path
import sys
repo,out=sys.argv[1:];p=Path(out);s=(p/'build.raw.txt').read_text().replace(repo,'<repo>');(p/'build.txt').write_text(s);print(s)
PY
"$dotnet_bin" "$repo/runtime/gs-foundation/clock-reference/bin/tests/Release/net8.0/Recovered.GsClockReference.Tests.dll" "$output" | tee "$output/tests.txt"
python3 -B "$repo/tests/GsFoundation.ClockReference/verify-original.py" --elf "$GS_ELF" --foundation-repo "$foundation" --output "$output/original-evidence.json" | tee "$output/original-evidence.txt"
