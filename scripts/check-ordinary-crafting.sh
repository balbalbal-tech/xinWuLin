#!/usr/bin/env bash
set -euo pipefail
# Source the local verified SDK environment first. The runtime Lua library must
# be discoverable through LD_LIBRARY_PATH (or platform equivalent).
if [[ $# -ne 2 ]]; then echo 'usage: check-ordinary-crafting.sh VERIFIED_MAPS_PAK FRESH_REPORT_DIRECTORY' >&2; exit 2; fi
root="$(cd -- "$(dirname -- "$0")/.." && pwd)"
maps="$(realpath "$1")"; report="$(realpath -m "$2")"
if [[ -e "$report" ]]; then echo 'report directory must be new' >&2; exit 2; fi
mkdir -p "$report"
for project in OrdinaryCrafting OrdinaryCraftingHost OrdinaryGrowthHost CumulativeGameplayHost; do
  path="$root/tests/$project/$project.Tests.csproj"
  dotnet build "$path" -m:1 /nodeReuse:false --nologo > "$report/$project-build.log" 2>&1
  dll="$root/tests/$project/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll"
  case "$project" in
    OrdinaryCrafting) dotnet "$dll" "$root" "$report/domain.json" ;;
    OrdinaryCraftingHost) dotnet "$dll" "$root" "$maps" "$report/host.json" ;;
    OrdinaryGrowthHost) dotnet "$dll" "$root" "$maps" "$report/earned-journey" ;;
    CumulativeGameplayHost) dotnet "$dll" "$root" "$maps" "$report/cumulative" ;;
  esac > "$report/$project-run.log" 2>&1
  cat "$report/$project-run.log"
done
