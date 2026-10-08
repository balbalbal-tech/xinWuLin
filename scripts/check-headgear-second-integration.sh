#!/usr/bin/env bash
# Native cloud terminal, existing display, single exclusive heavy/display lease.
set -euo pipefail
root="$(cd -- "$(dirname -- "$0")/.." && pwd)"
out="${1:?fresh output directory required}"
[[ "${2:-}" == '--lease-granted' ]] || { echo 'exclusive heavy/display lease required' >&2; exit 2; }
[[ -n "${DISPLAY:-}" || -n "${WAYLAND_DISPLAY:-}" ]] || { echo 'existing native display required' >&2; exit 2; }
[[ ! -e "$out" ]] || { echo 'fresh output directory required' >&2; exit 2; }
mkdir -p "$out"; out="$(cd "$out" && pwd)"
fixture="$(mktemp -d /tmp/headgear-earned-XXXXXX)"
trap 'code=$?; rm -rf -- "$fixture"; printf "%s\n" "$code" > "$out/pipeline-exit-code.txt"' EXIT
source "$root/../../shared-game-dev-tools-20261004/env.sh"
export DOTNET_PROCESSOR_COUNT=2
export LD_LIBRARY_PATH="$root/../runtime/ordinary-growth-20261007/native-r1"
export MAPS_S_PAK="$root/../../inputs/uploaded-gs-followups-20261004/extracted/maps_s.pak"
cd "$root"
python3 -m py_compile tests/HeadgearUseClient/run_live.py
python3 tools/windows_playtest/check_static.py "$root/../candidate-second-gameplay-integration-20261008" > "$out/windows-source-check.log"
bash scripts/check-second-gameplay-headless.sh "$out/second-round-headless" > "$out/second-round-headless-console.log" 2>&1
# Final integrated host regression includes both real male and female journeys.
dotnet build tests/HeadgearUseHost/OrdinaryStorageHost.Tests.csproj -m:1 -p:UseSharedCompilation=false -nodeReuse:false --verbosity minimal > "$out/headgear-host-build.log" 2>&1
hosttest=tests/HeadgearUseHost/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll
for gender in male female; do
  dotnet "$hosttest" "$root" "$MAPS_S_PAK" "$out/host-$gender" "$gender" > "$out/host-$gender.log" 2>&1
done
sha256sum client/.godot/mono/temp/bin/Debug/Jianxia2.Client.dll server-business/Online/bin/Debug/net8.0/Jianxia2.BusinessHost.dll > "$out/integrated-binaries.sha256"
# Export both real journeys in one invocation; accelerated clock only in setup.
JX2_HEADGEAR_EARNED_FIXTURE_DIR="$fixture" dotnet "$hosttest" "$root" "$MAPS_S_PAK" "$out/earned-fixture" > "$out/earned-fixture.log" 2>&1
for gender in male female; do
  python3 tests/HeadgearUseClient/run_live.py "$out/ui-$gender" "$root/../runtime/ordinary-growth-20261007/render-tools.json" "$fixture/$gender" --lease-granted > "$out/ui-$gender-console.log" 2>&1
done
sha256sum -c "$out/integrated-binaries.sha256" > "$out/integrated-binaries-after.log"
if grep -RE '^ERROR:|FAILED|_FAIL ' "$out" --include='*.log'; then echo 'Unexpected engine/test errors' >&2; exit 1; fi
printf 'PASS integrated second-round gates, headgear host conservation, original Use UI, and cold replay\n'
