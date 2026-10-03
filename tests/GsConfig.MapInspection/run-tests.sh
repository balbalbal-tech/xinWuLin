#!/usr/bin/env bash
set -euo pipefail
root="$(cd "$(dirname "$0")/../.." && pwd)"
if [[ -n "${GAME_DEV_ENV:-}" ]]; then source "$GAME_DEV_ENV"; fi
: "${DOTNET:?}" "${GS_PACKAGE_INI:?}" "${GS_SETTINGS_PAK:?}" "${GS_MAPS_PAK:?}" "${GS_SERVERLIST_PAK:?}"
base="${GS_BASE_REPO:-$root}"; runtime="$root/runtime/gs-config/map-inspection"; out="$runtime/acceptance"
export DOTNET_CLI_HOME="$runtime/dotnet-home" NUGET_PACKAGES="$runtime/nuget-packages" DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 DOTNET_CLI_TELEMETRY_OPTOUT=1
mkdir -p "$out" "$DOTNET_CLI_HOME" "$NUGET_PACKAGES"
snapshot="$runtime/dependencies/server/GS"
python3 - "$base" "$root" "$snapshot" "$out" <<'PY'
import sys,pathlib,hashlib,json,xml.sax.saxutils as x
base,root,dst,out=map(pathlib.Path,sys.argv[1:]);rows=[]
for name in ('Pak','Configuration','Files','Lifecycle','Maps','ConfigurationSelector','Npcs','ScriptStartup','RegionGrid','WorldMap','IntrusiveLists','RegionConstruction','PathContext','RegionArrayLayout','RegionMemberLoading','PackFileRelease','OwnedRegionMember'):
 source_files=[p for p in sorted((base/'server/GS'/name).iterdir()) if p.suffix in ('.cs','.csproj')]
 d=dst/name;d.mkdir(parents=True,exist_ok=True)
 for old in d.iterdir():
  if old.suffix in ('.cs','.csproj') and old.name not in {p.name for p in source_files}:old.unlink()
 for p in source_files:
  data=p.read_bytes();(d/p.name).write_bytes(data);rows.append({'path':f'server/GS/{name}/{p.name}','sha256':hashlib.sha256(data).hexdigest()})
(out/'dependencies.json').write_text(json.dumps(rows,indent=2)+'\n')
# Reuse the committed baseline test source unchanged, referencing this revised module.
reg=out.parent/'regression';reg.mkdir(exist_ok=True)
(reg/'BootstrapRegression.csproj').write_text(f'''<Project>
<PropertyGroup><BaseIntermediateOutputPath>{x.escape(str(reg/'obj'))}/</BaseIntermediateOutputPath><MSBuildProjectExtensionsPath>$(BaseIntermediateOutputPath)</MSBuildProjectExtensionsPath><BaseOutputPath>{x.escape(str(reg/'bin'))}/</BaseOutputPath></PropertyGroup>
<Import Project="Sdk.props" Sdk="Microsoft.NET.Sdk" />
<PropertyGroup><TargetFramework>net8.0</TargetFramework><OutputType>Exe</OutputType><ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable><TreatWarningsAsErrors>true</TreatWarningsAsErrors><EnableDefaultCompileItems>false</EnableDefaultCompileItems></PropertyGroup>
<ItemGroup><Compile Include="{x.escape(str(base/'tests/GsFoundation.Bootstrap/Program.cs'))}" /><ProjectReference Include="{x.escape(str(root/'server/GS/Bootstrap/Recovered.GsBootstrap.csproj'))}" /></ItemGroup>
<Import Project="Sdk.targets" Sdk="Microsoft.NET.Sdk" /></Project>''')
PY
: > "$out/build.raw.txt"
for project in "$root/tests/GsConfig.MapInspection/GsConfig.MapInspection.Tests.csproj" "$root/tools/GsConfigInspect/GsConfigInspect.csproj" "$runtime/regression/BootstrapRegression.csproj"; do
 "$DOTNET" restore "$project" -m:1 -p:GsFoundationRoot="$snapshot" --configfile "$root/tests/GsConfig.MapInspection/NuGet.Config" >> "$out/build.raw.txt" 2>&1
 "$DOTNET" build "$project" --no-restore -m:1 -p:GsFoundationRoot="$snapshot" -p:UseSharedCompilation=false -v:minimal >> "$out/build.raw.txt" 2>&1
done
sed -e "s|$root|<repo>|g" -e "s|$base|<baseline>|g" "$out/build.raw.txt" > "$out/build.txt"
"$DOTNET" "$runtime/regression/bin/Debug/net8.0/BootstrapRegression.dll" "$GS_PACKAGE_INI" "$GS_SETTINGS_PAK" "$GS_MAPS_PAK" "$GS_SERVERLIST_PAK" "$out/bootstrap-regression.json" > "$out/bootstrap-regression.txt"
python3 "$base/tests/GsFoundation.Bootstrap/test-cli.py" "$root/runtime/gs-foundation/bootstrap/bin/cli/Debug/net8.0/GsConfigInspect.dll" "$out" > "$out/bootstrap-cli-regression.txt"
"$DOTNET" "$runtime/bin/tests/Debug/net8.0/GsConfig.MapInspection.Tests.dll" "$GS_PACKAGE_INI" "$GS_SETTINGS_PAK" "$GS_MAPS_PAK" "$GS_SERVERLIST_PAK" "$out/map-results.json" > "$out/map-tests.txt"
python3 "$root/tests/GsConfig.MapInspection/test-cli.py" "$root/runtime/gs-foundation/bootstrap/bin/cli/Debug/net8.0/GsConfigInspect.dll" "$out" > "$out/map-cli-tests.txt"
cat "$out/build.txt" "$out/bootstrap-regression.txt" "$out/bootstrap-cli-regression.txt" "$out/map-tests.txt" "$out/map-cli-tests.txt"
