#!/usr/bin/env bash
set -euo pipefail
root=$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")/../.." && pwd)
workspace=$(cd -- "$root/../.." && pwd)
source "$workspace/shared-game-dev-tools-20261004/env.sh"
export LD_LIBRARY_PATH="$root/../runtime/ordinary-growth-20261007/native-r1${LD_LIBRARY_PATH:+:$LD_LIBRARY_PATH}"
maps="$workspace/inputs/uploaded-gs-followups-20261004/extracted/maps_s.pak"
expected=97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585
[[ $(sha256sum "$maps" | cut -d' ' -f1) == "$expected" ]]
report=${1:-"$root/validation/ordinary-storage-host-$(date -u +%Y%m%dT%H%M%SZ)"}
dotnet build "$root/tests/OrdinaryStorageHost/OrdinaryStorageHost.Tests.csproj" -m:1 -p:UseSharedCompilation=false -nodeReuse:false --verbosity minimal
dotnet "$root/tests/OrdinaryStorageHost/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" "$root" "$maps" "$report" "${@:2}"
