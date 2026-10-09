#!/usr/bin/env bash
# Serial final same-binary regressions; caller must hold exclusive heavy lease and source toolchain.
set -euo pipefail
root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
maps="${1:?Pass verified maps_s.pak file}"
out="${2:?Pass fresh report directory}"
[[ -f "$maps" && ! -e "$out" ]]; mkdir -p "$out";out="$(cd "$out" && pwd)";cd "$root"
export DOTNET_PROCESSOR_COUNT=2 DOTNET_GCHeapHardLimit=0x30000000
host=server-business/Online/bin/Debug/net8.0/Jianxia2.BusinessHost.dll
expected="$(sha256sum "$host" | cut -d' ' -f1)"
export EXPECTED_FINAL_HOST_SHA256="$expected"
printf '%s\n' "$expected" > "$out/expected-host.sha256"
build() { dotnet build "$1" -m:1 -p:UseSharedCompilation=false -nodeReuse:false --verbosity minimal > "$out/$2-build.log" 2>&1; }
for name in LiveRabbitClientWire OrdinaryCombatClientWire LiveRabbitLegacyWire TaskJournalDetails; do
 build "tests/$name/$name.Tests.csproj" "$name"
 dotnet "tests/$name/bin/Debug/net8.0/$name.Tests.dll" "$out/$name.json" > "$out/$name.log" 2>&1
 if [[ "$name" == TaskJournalDetails ]]; then cp "$out/$name.log" "$out/$name.json"; fi
 tail -3 "$out/$name.log"
done
for name in AtomicWholeTransition WholeLifecycleTransition; do
 build "tests/$name/$name.Tests.csproj" "$name"
 if [[ "$name" == AtomicWholeTransition ]];then args=("$out/$name.json");else args=("$root" "$maps" "$out/$name.json");fi
 dotnet "tests/$name/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" "${args[@]}" > "$out/$name.log" 2>&1
 [[ "$(sha256sum "$host" | cut -d' ' -f1)" == "$expected" ]]
 [[ "$(sha256sum "tests/$name/bin/Debug/net8.0/Jianxia2.BusinessHost.dll" | cut -d' ' -f1)" == "$expected" ]]
 tail -3 "$out/$name.log"
done
bash scripts/check-live-rabbit-final-matrix.sh "$maps" "$out/full-matrix" > "$out/full-matrix-driver.log" 2>&1
[[ "$(sha256sum "$host" | cut -d' ' -f1)" == "$expected" ]]
printf 'HEADGEAR_LIVE_REBASE_REGRESSIONS_COMPLETE %s\n' "$expected"
