#!/usr/bin/env bash
set -euo pipefail
root="$(cd "$(dirname "$0")/../.." && pwd)"
if [[ -n "${GAME_DEV_ENV:-}" ]]; then source "$GAME_DEV_ENV"; fi
: "${DOTNET:?Set DOTNET to the already provisioned official SDK}"
runtime="$root/runtime/gs-foundation/bootstrap"; acceptance="$runtime/acceptance"
export DOTNET_CLI_HOME="$runtime/dotnet-home" NUGET_PACKAGES="$runtime/nuget-packages"
export DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 DOTNET_CLI_TELEMETRY_OPTOUT=1
mkdir -p "$acceptance" "$DOTNET_CLI_HOME" "$NUGET_PACKAGES"
# Stage exact committed dependency sources in runtime so even a separate staging
# validation does not write obj/bin or any other files into the dependency repo.
deps="${GS_DEPENDENCY_ROOT:-$root/server/GS}"; snapshot="$runtime/dependencies/server/GS"
python3 - "$deps" "$snapshot" "$acceptance/dependencies.json" <<'PY'
import sys,pathlib,hashlib,json,shutil
src,dst,out=map(pathlib.Path,sys.argv[1:]);manifest=[]
for name in ('Pak','Configuration','Files','Lifecycle','Maps','ConfigurationSelector','Npcs','ScriptStartup','RegionGrid','WorldMap','IntrusiveLists','RegionConstruction','PathContext','RegionArrayLayout','RegionMemberLoading','PackFileRelease','OwnedRegionMember'):
 d=dst/name;d.mkdir(parents=True,exist_ok=True)
 source_files=[p for p in sorted((src/name).iterdir()) if p.suffix in ('.cs','.csproj')]
 for old in d.iterdir():
  if old.suffix in ('.cs','.csproj') and old.name not in {p.name for p in source_files}:old.unlink()
 for p in source_files:
  if p.suffix not in ('.cs','.csproj'):continue
  content=p.read_bytes();(d/p.name).write_bytes(content)
  manifest.append({'path':f'server/GS/{name}/{p.name}','sha256':hashlib.sha256(content).hexdigest()})
 if not any(d.glob('*.csproj')):raise SystemExit('Missing committed dependency '+name)
out.write_text(json.dumps(manifest,indent=2)+'\n')
PY
: > "$acceptance/build.raw.txt"
for project in "$root/tests/GsFoundation.Bootstrap/Recovered.GsBootstrap.Tests.csproj" "$root/tools/GsConfigInspect/GsConfigInspect.csproj"; do
 "$DOTNET" restore "$project" -m:1 -p:GsFoundationRoot="$snapshot" --configfile "$root/tests/GsFoundation.Bootstrap/NuGet.Config" >> "$acceptance/build.raw.txt" 2>&1
 "$DOTNET" build "$project" --no-restore -p:GsFoundationRoot="$snapshot" -m:1 -p:UseSharedCompilation=false -v:minimal >> "$acceptance/build.raw.txt" 2>&1
done
sed "s|$root|<repo>|g" "$acceptance/build.raw.txt" > "$acceptance/build.txt"
fixture=()
if [[ -n "${GS_PACKAGE_INI:-}${GS_SETTINGS_PAK:-}${GS_MAPS_PAK:-}${GS_SERVERLIST_PAK:-}" ]]; then
 : "${GS_PACKAGE_INI:?}" "${GS_SETTINGS_PAK:?}" "${GS_MAPS_PAK:?}" "${GS_SERVERLIST_PAK:?}"
 fixture=("$GS_PACKAGE_INI" "$GS_SETTINGS_PAK" "$GS_MAPS_PAK" "$GS_SERVERLIST_PAK")
fi
"$DOTNET" "$runtime/bin/tests/Debug/net8.0/Recovered.GsBootstrap.Tests.dll" "${fixture[@]}" "$acceptance/test-results.json" > "$acceptance/tests.txt" 2>&1
python3 "$root/tests/GsFoundation.Bootstrap/test-cli.py" "$runtime/bin/cli/Debug/net8.0/GsConfigInspect.dll" "$acceptance" > "$acceptance/cli-tests.txt"
cat "$acceptance/build.txt" "$acceptance/tests.txt" "$acceptance/cli-tests.txt"
if [[ -n "${GS_ELF:-}" ]]; then python3 "$root/tests/GsFoundation.Bootstrap/verify-elf.py" "$acceptance/static-evidence.json"; fi
