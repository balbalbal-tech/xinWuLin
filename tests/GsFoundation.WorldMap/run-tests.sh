#!/usr/bin/env bash
set -euo pipefail
repo="$(cd "$(dirname "$0")/../.." && pwd)"
foundation="${GS_FOUNDATION_REPO:-$repo}"
output="$repo/runtime/gs-foundation/world-map/acceptance"
deps="$repo/runtime/gs-foundation/world-map/dependencies"
mkdir -p "$output"
: "${GS_PAK_INPUTS:?Set GS_PAK_INPUTS to the fixed original package directory}"
python3 - "$foundation" "$deps" <<'PY'
from pathlib import Path
import shutil,sys
root,out=map(Path,sys.argv[1:])
files=['Maps/Recovered_MapInputs.cs','Maps/Recovered.GsMaps.csproj','Pak/Recovered_KapkArchive.cs','Pak/Recovered.GsPak.csproj',
'Configuration/Recovered_ByteContract.cs','Configuration/KTabFile.cs','Configuration/KIniFile.cs','Configuration/Recovered.GsConfiguration.csproj',
'Files/Recovered_GsFileSource.cs','Files/Recovered.GsFiles.csproj','RegionGrid/Recovered_RegionGrid.cs','RegionGrid/Recovered.GsRegionGrid.csproj']
for f in files:
    rel=Path('server/GS')/f;target=out/rel;target.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(root/rel,target)
PY
dotnet_bin="${DOTNET:-dotnet}"
"$dotnet_bin" build "$repo/tests/GsFoundation.WorldMap/Recovered.GsWorldMap.Tests.csproj" -c Release -m:1 -p:UseSharedCompilation=false \
 "-p:GsRegionGridProjectPath=$deps/server/GS/RegionGrid/Recovered.GsRegionGrid.csproj" \
 "-p:GsFilesProjectPath=$deps/server/GS/Files/Recovered.GsFiles.csproj" > "$output/build.raw.txt" 2>&1
python3 - "$repo" "$output" <<'PY'
from pathlib import Path
import sys
root,out=sys.argv[1:];p=Path(out);s=(p/'build.raw.txt').read_text().replace(root,'<repo>');(p/'build.txt').write_text(s);print(s)
PY
"$dotnet_bin" "$repo/runtime/gs-foundation/world-map/bin/tests/Release/net8.0/Recovered.GsWorldMap.Tests.dll" "$GS_PAK_INPUTS" "$output" | tee "$output/tests.txt"
python3 -B "$repo/tests/GsFoundation.WorldMap/verify-original.py" --packages "$GS_PAK_INPUTS" --foundation-repo "$foundation" --output "$output/independent.json" | tee "$output/independent.txt"
