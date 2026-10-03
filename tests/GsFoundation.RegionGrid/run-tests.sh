#!/usr/bin/env bash
set -euo pipefail
repo="$(cd "$(dirname "$0")/../.." && pwd)"
foundation="${GS_FOUNDATION_REPO:-$repo}"
output="$repo/runtime/gs-foundation/region-grid/acceptance"
deps="$repo/runtime/gs-foundation/region-grid/dependencies"
mkdir -p "$output"
: "${GS_ELF:?Set GS_ELF to the fixed original read-only ELF input}"
: "${GS_PAK_INPUTS:?Set GS_PAK_INPUTS to the original package directory}"
# Copy only the eight published dependency source/project files to runtime.
# Even when testing isolated staging, no build writes enter the source repository.
python3 - "$foundation" "$deps" <<'PY'
from pathlib import Path
import shutil,sys
root,destination=map(Path,sys.argv[1:])
files=['Maps/Recovered_MapInputs.cs','Maps/Recovered.GsMaps.csproj','Pak/Recovered_KapkArchive.cs','Pak/Recovered.GsPak.csproj',
       'Configuration/Recovered_ByteContract.cs','Configuration/KTabFile.cs','Configuration/KIniFile.cs','Configuration/Recovered.GsConfiguration.csproj']
for name in files:
    rel=Path('server/GS')/name;out=destination/rel;out.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(root/rel,out)
PY
dotnet_bin="${DOTNET:-dotnet}"
"$dotnet_bin" build "$repo/tests/GsFoundation.RegionGrid/Recovered.GsRegionGrid.Tests.csproj" -c Release -m:1 -p:UseSharedCompilation=false \
  "-p:GsMapsProjectPath=$deps/server/GS/Maps/Recovered.GsMaps.csproj" \
  "-p:GsPakProjectPath=$deps/server/GS/Pak/Recovered.GsPak.csproj" > "$output/build.raw.txt" 2>&1
python3 - "$repo" "$foundation" "$output" <<'PY'
from pathlib import Path
import sys
root,foundation,out=sys.argv[1:];p=Path(out)
s=(p/'build.raw.txt').read_text().replace(root,'<repo>').replace(foundation,'<foundation-repo>')
(p/'build.txt').write_text(s);print(s)
PY
"$dotnet_bin" "$repo/runtime/gs-foundation/region-grid/bin/tests/Release/net8.0/Recovered.GsRegionGrid.Tests.dll" "$GS_PAK_INPUTS/maps_s.pak" "$output" | tee "$output/tests.txt"
python3 -B "$repo/tests/GsFoundation.RegionGrid/verify-original.py" --elf "$GS_ELF" --packages "$GS_PAK_INPUTS" \
  --foundation-repo "$foundation" --output "$output/original-evidence.json" | tee "$output/original-evidence.txt"
