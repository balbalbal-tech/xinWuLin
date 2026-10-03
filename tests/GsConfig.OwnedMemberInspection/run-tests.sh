#!/usr/bin/env bash
set -euo pipefail
root="$(cd "$(dirname "$0")/../.." && pwd)"
if [[ -n "${GAME_DEV_ENV:-}" ]]; then source "$GAME_DEV_ENV"; fi
: "${GS_ELF:?}" "${DOTNET:?}" "${GS_PACKAGE_INI:?}" "${GS_SETTINGS_PAK:?}" "${GS_MAPS_PAK:?}" "${GS_SERVERLIST_PAK:?}" "${GS_NPC_TEMPLATES:?}" "${GS_NPC_RESOURCES:?}" "${GS_NPC_REPLACE_OLD:?}" "${GS_NPC_REPLACE_NEW:?}" "${GS_SCRIPT_INIT:?}"
base="${GS_BASE_REPO:-$root}"; runtime="$root/runtime/gs-config/owned-member-inspection"; out="$runtime/acceptance"; snapshot="$runtime/dependencies/server/GS"
export DOTNET_CLI_HOME="$runtime/dotnet-home" NUGET_PACKAGES="$runtime/nuget-packages" DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 DOTNET_CLI_TELEMETRY_OPTOUT=1
mkdir -p "$out" "$DOTNET_CLI_HOME" "$NUGET_PACKAGES"
python3 - "$base" "$root" "$snapshot" "$out" <<'PY'
import sys,pathlib,hashlib,json,xml.sax.saxutils as x
base,root,dst,out=map(pathlib.Path,sys.argv[1:]);rows=[]
for name in ('Pak','Configuration','Files','Lifecycle','Maps','ConfigurationSelector','Npcs','ScriptStartup','RegionGrid','WorldMap','IntrusiveLists','RegionConstruction','PathContext','RegionArrayLayout','RegionMemberLoading','PackFileRelease','OwnedRegionMember'):
 files=[p for p in sorted((base/'server/GS'/name).iterdir()) if p.suffix in ('.cs','.csproj')];d=dst/name;d.mkdir(parents=True,exist_ok=True)
 for old in d.iterdir():
  if old.suffix in ('.cs','.csproj') and old.name not in {p.name for p in files}:old.unlink()
 for p in files:
  data=p.read_bytes();(d/p.name).write_bytes(data);rows.append({'path':f'server/GS/{name}/{p.name}','sha256':hashlib.sha256(data).hexdigest()})
(out/'dependencies.json').write_text(json.dumps(rows,indent=2)+'\n')
for short,path in [('Bootstrap','tests/GsFoundation.Bootstrap/Program.cs'),('Map','tests/GsConfig.MapInspection/Program.cs'),('Npc','tests/GsConfig.NpcInspection/Program.cs'),('Script','tests/GsConfig.ScriptInspection/Program.cs'),('Point','tests/GsConfig.PointInspection/Program.cs'),('Layout','tests/GsConfig.LayoutInspection/Program.cs')]:
 reg=out.parent/('regression-'+short);reg.mkdir(exist_ok=True)
 (reg/(short+'Regression.csproj')).write_text(f'''<Project><PropertyGroup><BaseIntermediateOutputPath>{x.escape(str(reg/'obj'))}/</BaseIntermediateOutputPath><MSBuildProjectExtensionsPath>$(BaseIntermediateOutputPath)</MSBuildProjectExtensionsPath><BaseOutputPath>{x.escape(str(reg/'bin'))}/</BaseOutputPath></PropertyGroup><Import Project="Sdk.props" Sdk="Microsoft.NET.Sdk" /><PropertyGroup><TargetFramework>net8.0</TargetFramework><OutputType>Exe</OutputType><ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable><TreatWarningsAsErrors>true</TreatWarningsAsErrors><EnableDefaultCompileItems>false</EnableDefaultCompileItems></PropertyGroup><ItemGroup><Compile Include="{x.escape(str(base/path))}" /><ProjectReference Include="{x.escape(str(root/'server/GS/Bootstrap/Recovered.GsBootstrap.csproj'))}" /></ItemGroup><Import Project="Sdk.targets" Sdk="Microsoft.NET.Sdk" /></Project>''')
PY
python3 "$root/tests/GsConfig.OwnedMemberInspection/prepare-baseline.py" "$base" "$root" "$runtime"
baseline_project=(); if [[ -f "$runtime/baseline-cli/BASELINE_VERIFIED" ]]; then baseline_project=("$runtime/baseline-cli/BaselineCli.csproj"); fi
: > "$out/build.raw.txt"
for project in "$root/tests/GsConfig.OwnedMemberInspection/GsConfig.OwnedMemberInspection.Tests.csproj" "$root/tools/GsConfigInspect/GsConfigInspect.csproj" "$runtime/regression-Bootstrap/BootstrapRegression.csproj" "$runtime/regression-Map/MapRegression.csproj" "$runtime/regression-Npc/NpcRegression.csproj" "$runtime/regression-Script/ScriptRegression.csproj" "$runtime/regression-Point/PointRegression.csproj" "$runtime/regression-Layout/LayoutRegression.csproj" "${baseline_project[@]}"; do
 "$DOTNET" restore "$project" -m:1 -p:GsFoundationRoot="$snapshot" --configfile "$root/tests/GsConfig.PointInspection/NuGet.Config" >> "$out/build.raw.txt" 2>&1
 "$DOTNET" build "$project" --no-restore -m:1 -p:GsFoundationRoot="$snapshot" -p:UseSharedCompilation=false -v:minimal >> "$out/build.raw.txt" 2>&1
done
sed -e "s|$root|<repo>|g" -e "s|$base|<baseline>|g" "$out/build.raw.txt" > "$out/build.txt"
common=("$GS_PACKAGE_INI" "$GS_SETTINGS_PAK" "$GS_MAPS_PAK" "$GS_SERVERLIST_PAK")
"$DOTNET" "$runtime/regression-Bootstrap/bin/Debug/net8.0/BootstrapRegression.dll" "${common[@]}" "$out/bootstrap-regression.json" > "$out/bootstrap-regression.txt"
python3 "$base/tests/GsFoundation.Bootstrap/test-cli.py" "$root/runtime/gs-foundation/bootstrap/bin/cli/Debug/net8.0/GsConfigInspect.dll" "$out" > "$out/bootstrap-cli-regression.txt"
"$DOTNET" "$runtime/regression-Map/bin/Debug/net8.0/MapRegression.dll" "${common[@]}" "$out/map-regression.json" > "$out/map-regression.txt"
python3 "$base/tests/GsConfig.MapInspection/test-cli.py" "$root/runtime/gs-foundation/bootstrap/bin/cli/Debug/net8.0/GsConfigInspect.dll" "$out" > "$out/map-cli-regression.txt"
"$DOTNET" "$runtime/regression-Npc/bin/Debug/net8.0/NpcRegression.dll" "${common[@]}" "$GS_NPC_TEMPLATES" "$GS_NPC_RESOURCES" "$GS_NPC_REPLACE_OLD" "$GS_NPC_REPLACE_NEW" "$out/npc-results.json" > "$out/npc-tests.txt"
python3 "$root/tests/GsConfig.NpcInspection/test-cli.py" "$root/runtime/gs-foundation/bootstrap/bin/cli/Debug/net8.0/GsConfigInspect.dll" "$out" > "$out/npc-cli-tests.txt"
"$DOTNET" "$runtime/regression-Script/bin/Debug/net8.0/ScriptRegression.dll" "$GS_PACKAGE_INI" "$GS_SETTINGS_PAK" "$GS_SCRIPT_INIT" "$out/script-results.json" > "$out/script-tests.txt"
python3 "$root/tests/GsConfig.ScriptInspection/test-cli.py" "$root/runtime/gs-foundation/bootstrap/bin/cli/Debug/net8.0/GsConfigInspect.dll" "$out" > "$out/script-cli-tests.txt"
"$DOTNET" "$runtime/regression-Point/bin/Debug/net8.0/PointRegression.dll" "$GS_PACKAGE_INI" "$GS_SETTINGS_PAK" "$GS_MAPS_PAK" "$out/point-results.json" > "$out/point-tests.txt"
python3 "$root/tests/GsConfig.PointInspection/test-cli.py" "$root/runtime/gs-foundation/bootstrap/bin/cli/Debug/net8.0/GsConfigInspect.dll" "$out" > "$out/point-cli-tests.txt"
"$DOTNET" "$runtime/regression-Layout/bin/Debug/net8.0/LayoutRegression.dll" "$GS_PACKAGE_INI" "$GS_SETTINGS_PAK" "$GS_MAPS_PAK" "$out/layout-results.json" > "$out/layout-tests.txt"
python3 "$root/tests/GsConfig.LayoutInspection/test-cli.py" "$root/runtime/gs-foundation/bootstrap/bin/cli/Debug/net8.0/GsConfigInspect.dll" "$out" > "$out/layout-cli-tests.txt"
python3 "$root/tests/GsConfig.LayoutInspection/verify-held-summary.py" "$out" > "$out/held-summary-oracle.txt"
"$DOTNET" "$runtime/bin/tests/Debug/net8.0/GsConfig.OwnedMemberInspection.Tests.dll" "$GS_PACKAGE_INI" "$GS_SETTINGS_PAK" "$GS_MAPS_PAK" "$out/owned-results.json" > "$out/owned-tests.txt"
python3 "$root/tests/GsConfig.OwnedMemberInspection/test-cli.py" "$root/runtime/gs-foundation/bootstrap/bin/cli/Debug/net8.0/GsConfigInspect.dll" "$out" > "$out/owned-cli-tests.txt"
python3 "$root/tests/GsConfig.OwnedMemberInspection/verify-grids.py" "$base" "$GS_MAPS_PAK" "$out" > "$out/owned-oracle.txt"
if [[ -f "$runtime/baseline-cli/BASELINE_VERIFIED" ]]; then python3 "$root/tests/GsConfig.OwnedMemberInspection/verify-default-cli.py" "$root/runtime/gs-foundation/bootstrap/bin/cli/Debug/net8.0/GsConfigInspect.dll" "$runtime/baseline-cli/bin/Debug/net8.0/BaselineCli.dll" "$out" > "$out/default-cli-compatibility.txt"; else echo "Exact historical CLI comparison SKIPPED: historical baseline unavailable" > "$out/default-cli-compatibility.txt"; fi
cat "$out/owned-tests.txt" "$out/owned-cli-tests.txt" "$out/owned-oracle.txt" "$out/default-cli-compatibility.txt" "$out/held-summary-oracle.txt" "$out/layout-tests.txt" "$out/layout-cli-tests.txt" "$out/point-tests.txt" "$out/point-cli-tests.txt" "$out/script-tests.txt" "$out/script-cli-tests.txt" "$out/build.txt" "$out/bootstrap-regression.txt" "$out/bootstrap-cli-regression.txt" "$out/map-regression.txt" "$out/map-cli-regression.txt" "$out/npc-tests.txt" "$out/npc-cli-tests.txt"
