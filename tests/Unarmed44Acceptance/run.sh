#!/usr/bin/env bash
set -euo pipefail
MODE=${1:?policy, components, cold, or owner};ROOT=$(realpath "${2:?compiled repository root}");MAPS=$(realpath "${3:?original maps_s.pak}");OUT=${4:?fresh output directory}
[[ "$MODE" =~ ^(policy|components|cold|owner)$ && ! -e "$OUT" ]] || exit 2
S=$(cd -- "$(dirname -- "$0")" && pwd);HOST="$ROOT/server-business/Online/bin/Debug/net8.0"
[[ -s "$HOST/Jianxia2.BusinessHost.dll" && -s "$HOST/Jianxia2.Shared.dll" ]] || exit 2
mkdir -p "$OUT/logs";OUT=$(realpath "$OUT")
finish(){
 local child=$?;trap - EXIT;set +e
 python3 "$S/safe_export.py" "$OUT/private" "$OUT/safe" "$OUT/logs/actual.log";local safe=$?
 printf '%s\n' "$child" > "$OUT/child.exit";printf '%s\n' "$safe" > "$OUT/safe-export.exit"
 local rc=$child;if [[ "$rc" == 0 && "$safe" != 0 ]];then rc=$safe;fi
 printf '%s\n' "$rc" > "$OUT/overall.exit";exit "$rc"
}
trap finish EXIT;trap 'exit 130' INT;trap 'exit 143' TERM
export DOTNET_PROCESSOR_COUNT=${DOTNET_PROCESSOR_COUNT:-2}
case "$MODE" in
 policy) T="$S/PolicyWire";P="$T/Liuhe44PolicyWire.csproj";;
 cold) T="$S/OldCold";P="$T/Liuhe44OldCold.csproj";;
 owner|components) T="$S/owner/tests/LiuheRootHost";P="$T/LiuheRootHost.csproj";;
esac
set +e
restore=();if [[ -n "${NUGET_PACKAGES:-}" ]];then restore+=(--source "$NUGET_PACKAGES");fi
dotnet build "$P" -m:1 --disable-build-servers -p:UseSharedCompilation=false -p:BuildInParallel=false -p:NuGetAudit=false -p:ProductionRoot="$ROOT" -p:ClientSnapshot="$ROOT/client/Networking" -p:HostSnapshot="$HOST" "${restore[@]}" > "$OUT/logs/build.log" 2>&1
rc=$?;set -e;printf '%s\n' "$rc" > "$OUT/build.exit";tail -12 "$OUT/logs/build.log";[[ "$rc" == 0 ]] || exit "$rc"
DLL="$T/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll"
set +e
case "$MODE" in
 policy) dotnet "$DLL" "$S/fixtures/catalog43-actual-definitions.json" > "$OUT/logs/actual.log" 2>&1;rc=$?;;
 cold) dotnet "$DLL" "$ROOT" "$MAPS" "${5:?private explicit old43/42 input manifest}" "$OUT/private" > "$OUT/logs/actual.log" 2>&1;rc=$?;;
 owner) timeout 240s dotnet "$DLL" "$ROOT" "$MAPS" "$OUT/private" > "$OUT/logs/actual.log" 2>&1;rc=$?;;
 components)
  dotnet "$DLL" --hp-proof-fixture "$S/owner/proof-input/actual-v2-observations.json" > "$OUT/logs/actual.log" 2>&1;rc=$?
  if [[ "$rc" == 0 ]];then dotnet "$DLL" --hp-maintenance-fixture "$S/owner/proof-input/actual44-v2-truncated.jsonstream" >> "$OUT/logs/actual.log" 2>&1;rc=$?;fi;;
esac
set -e;printf '%s\n' "$rc" > "$OUT/actual.exit"
grep -E '^(PASS |PASS44_POLICY_WIRE |FINALPASS |LIUHE44_POLICY_SOURCE_LINKED_RECEIVERS_PASS )' "$OUT/logs/actual.log" | tail -25 || true
echo "ACTUAL_EXIT $rc; raw exception details retained privately"
exit "$rc"
