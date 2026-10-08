#!/usr/bin/env bash
set -euo pipefail
root=$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")/.." && pwd)
if [[ $# -lt 2 || $# -gt 3 ]]; then echo "Usage: $0 verified-maps_s.pak native-library-directory [fresh-report-directory]" >&2; exit 2; fi
maps=$(realpath "$1"); native=$(realpath "$2")
report=${3:-"$root/validation/ordinary-combat-$(date -u +%Y%m%dT%H%M%SZ)"}
[[ ! -e "$report" ]] || { echo 'A fresh report directory is required.' >&2; exit 2; }
[[ $(sha256sum "$maps" | cut -d' ' -f1) == 97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585 ]] || { echo 'Original maps package hash mismatch.' >&2; exit 2; }
mkdir -p "$report"
export DOTNET_GCHeapHardLimit=${DOTNET_GCHeapHardLimit:-0x50000000}
export LD_LIBRARY_PATH="$native${LD_LIBRARY_PATH:+:$LD_LIBRARY_PATH}"
# Run serially. No original GS or stopped native/parser branch is launched.
dotnet build "$root/tests/OrdinaryCombatPolicy/OrdinaryCombatPolicy.csproj" -m:1 -p:UseSharedCompilation=false -nodeReuse:false --verbosity minimal > "$report/policy-build.log" 2>&1
dotnet "$root/tests/OrdinaryCombatPolicy/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" "$root" "$report/policy.json" > "$report/policy-run.log" 2>&1
dotnet build "$root/tests/OrdinaryCombatHost/OrdinaryCombatHost.Tests.csproj" -m:1 -p:UseSharedCompilation=false -nodeReuse:false --verbosity minimal > "$report/host-build.log" 2>&1
dotnet "$root/tests/OrdinaryCombatHost/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" "$root" "$maps" "$report/host" > "$report/host-run.log" 2>&1
cat "$report/policy-run.log" "$report/host-run.log"
