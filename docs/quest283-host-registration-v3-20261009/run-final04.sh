#!/usr/bin/env bash
set -euo pipefail
cd /workspace/scratch/82170c2f696a
source shared-game-dev-tools-20261009/env.sh
R="$PWD/quest283-host-registration-v3-20261009"; L="$R/logs-final04"; C="$R/red-tree"
test ! -e "$L"; mkdir -p "$L"
stage=red-owner
trap 'status=$?; printf "%s\n" "$status" > "$L/runner.exit"; printf "%s\n" "$stage" > "$L/runner.last-stage"' EXIT
printf '%s\n' "$$" > "$L/runner.pid"

env DOTNET_GCHeapHardLimit=0x08000000 dotnet build "$C/tests/Quest283HostRegistration/Quest283HostRegistration.Tests.csproj" --disable-build-servers -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false -nodeReuse:false -p:CscEnvironment=DOTNET_GCHeapHardLimit=0x80000000 -p:NuGetAudit=false >"$L/owner-red-build-01.log" 2>&1
set +e
QUEST283_HOST_FOCUSED=post-publication-owner dotnet "$C/tests/Quest283HostRegistration/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" "$C" "$MAPS_S_PAK" /tmp/quest283-real-earned-20261009-102340/quest283-checkpoints "$L/owner-red-01.json" /tmp/quest283-compat-shared-a68b2f1aa62249eca90387e8b76fd9ec >"$L/owner-red-01.log" 2>&1
status=$?
set -e
printf '%s\n' "$status" >"$L/owner-red-01.exit"
if [ "$status" -eq 0 ]; then echo 'owner red unexpectedly passed'; exit 1; fi
grep -q 'FAIL postpublication UTC reads1-2-3 never emit expired owner state or old queued frames' "$L/owner-red-01.log"
set +e
QUEST283_HOST_FOCUSED=map-menu dotnet "$C/tests/Quest283HostRegistration/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" "$C" "$MAPS_S_PAK" /tmp/quest283-real-earned-20261009-102340/quest283-checkpoints "$L/menu-red-01.json" /tmp/quest283-compat-shared-a68b2f1aa62249eca90387e8b76fd9ec >"$L/menu-red-01.log" 2>&1
status=$?
set -e
printf '%s\n' "$status" >"$L/menu-red-01.exit"
if [ "$status" -eq 0 ]; then echo 'other menu red unexpectedly passed'; exit 1; fi
grep -q 'FAIL authenticated known Open denied by204 map gate retires prior283 menu' "$L/menu-red-01.log"
set +e
QUEST283_HOST_FOCUSED=writer-expiry dotnet "$C/tests/Quest283HostRegistration/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" "$C" "$MAPS_S_PAK" /tmp/quest283-real-earned-20261009-102340/quest283-checkpoints "$L/writer-red-01.json" /tmp/quest283-compat-shared-a68b2f1aa62249eca90387e8b76fd9ec >"$L/writer-red-01.log" 2>&1
status=$?
set -e
printf '%s\n' "$status" >"$L/writer-red-01.exit"
if [ "$status" -eq 0 ]; then echo 'writer expiry red unexpectedly passed'; exit 1; fi
grep -q 'FAIL queued283 publication rechecks ticket expiry at final socket write and closes safely' "$L/writer-red-01.log"
stage=red-ticket
C="$R/red-ticket-tree"
env DOTNET_GCHeapHardLimit=0x08000000 dotnet build "$C/tests/Quest283HostRegistration/Quest283HostRegistration.Tests.csproj" --disable-build-servers -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false -nodeReuse:false -p:CscEnvironment=DOTNET_GCHeapHardLimit=0x80000000 -p:NuGetAudit=false >"$L/ticket-red-build-01.log" 2>&1
set +e
QUEST283_HOST_FOCUSED=writer-revocation dotnet "$C/tests/Quest283HostRegistration/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" "$C" "$MAPS_S_PAK" /tmp/quest283-real-earned-20261009-102340/quest283-checkpoints "$L/ticket-red-01.json" /tmp/quest283-compat-shared-a68b2f1aa62249eca90387e8b76fd9ec >"$L/ticket-red-01.log" 2>&1
status=$?
set -e
printf '%s\n' "$status" >"$L/ticket-red-01.exit"
if [ "$status" -eq 0 ]; then echo 'ticket revocation red unexpectedly passed'; exit 1; fi
grep -q 'FAIL queued283 publication rejects third-socket shared-ticket revocation at final socket write' "$L/ticket-red-01.log"
stage=full-registration
C="$R/tree"
env DOTNET_GCHeapHardLimit=0x08000000 dotnet build "$C/tests/Quest283HostRegistration/Quest283HostRegistration.Tests.csproj" --disable-build-servers -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false -nodeReuse:false -p:CscEnvironment=DOTNET_GCHeapHardLimit=0x80000000 -p:NuGetAudit=false >"$L/full-build-01.log" 2>&1
dotnet "$C/tests/Quest283HostRegistration/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" "$C" "$MAPS_S_PAK" /tmp/quest283-real-earned-20261009-102340/quest283-checkpoints "$L/full-01.json" /tmp/quest283-compat-shared-a68b2f1aa62249eca90387e8b76fd9ec >"$L/full-01.log" 2>&1
stage=compatibility
env DOTNET_GCHeapHardLimit=0x08000000 dotnet build "$C/tests/Quest283TravelCompatibility/Quest283TravelCompatibility.Tests.csproj" --disable-build-servers -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false -nodeReuse:false -p:CscEnvironment=DOTNET_GCHeapHardLimit=0x80000000 -p:NuGetAudit=false >"$L/compat-build-01.log" 2>&1
dotnet "$C/tests/Quest283TravelCompatibility/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" "$C" "$MAPS_S_PAK" /tmp/quest283-real-earned-20261009-102340/quest283-checkpoints "$L/compat-01.json" /tmp/quest283-live-earned-20261009-1519 /tmp/quest283-basic-earned-20261009-1537 >"$L/compat-01.log" 2>&1
for suite in Quest283Atomic FactionTravelHost HostUnpublishedRecovery; do
 stage="$suite"
 case "$suite" in Quest283Atomic) label=atomic; args=("$C" /tmp/quest283-real-earned-20261009-102340/quest283-checkpoints "$L/final-atomic.json");; FactionTravelHost) label=travel; args=("$C" "$MAPS_S_PAK" /tmp/quest283-real-earned-20261009-102340/quest283-checkpoints "$L/final-travel.json");; *) label=gate; args=("$C" "$MAPS_S_PAK" /tmp/quest283-real-earned-20261009-102340/quest283-checkpoints "$L/final-gate.json");; esac
 env DOTNET_GCHeapHardLimit=0x08000000 dotnet build "$C/tests/$suite/$suite.Tests.csproj" --disable-build-servers -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false -nodeReuse:false -p:CscEnvironment=DOTNET_GCHeapHardLimit=0x80000000 -p:NuGetAudit=false >"$L/final-$label-build.log" 2>&1
 dotnet "$C/tests/$suite/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" "${args[@]}" >"$L/final-$label.log" 2>&1
done
stage=planning293
env DOTNET_GCHeapHardLimit=0x08000000 dotnet build "$C/tests/Quest293Planning/Quest293Planning.Tests.csproj" --disable-build-servers -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false -nodeReuse:false -p:CscEnvironment=DOTNET_GCHeapHardLimit=0x80000000 -p:NuGetAudit=false >"$L/planning293-build-01.log" 2>&1
NEW_AWAY=$(sed -n 's/^PRIVATE_AWAY_EXPORT //p' "$L/full-01.log" | tail -1)
test -d "$NEW_AWAY"
dotnet "$C/tests/Quest293Planning/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" "$C/server-business/Online/StarterStory/Resources/original" /tmp/quest283-real-earned-20261009-102340/quest283-checkpoints "$NEW_AWAY" "$MAPS_S_PAK" "$L/planning293-01.json" >"$L/planning293-01.log" 2>&1
stage=old29ae
OLD29AE_OUT="$L/old29ae-01" bash "$R/run-old29ae.sh" >"$L/old29ae-wrapper-01.log" 2>&1
stage=finished
