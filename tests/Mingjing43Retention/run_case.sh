#!/usr/bin/env bash
# Source-only portable wrapper. Run only in an explicitly allocated test window.
set -euo pipefail
if [[ $# -lt 8 ]];then echo 'usage: run_case.sh CASE SOURCE_ROOT HOST_SNAPSHOT NETWORKING_SOURCE MAPS_PAK SOURCE_BUILT_LUA_DIR CLIENT_DLL_ALIGNMENT FRESH_OUTPUT [exact-mode ACTUAL_SAVE ...same-mode-history]';exit 2;fi
case_name=$1;source_root=$(realpath "$2");host=$(realpath "$3");network=$(realpath "$4");maps=$(realpath "$5");lua=$(realpath "$6");client=$(realpath "$7");out=$(realpath -m "$8");shift 8
r=$(cd "$(dirname "$0")" && pwd)
case "$case_name" in EnduranceOwner|StandardOwner|FieldOwner|WorldCold|EnduranceObserver|FieldObserver|StandardObserver);;*)echo 'unknown case';exit 2;;esac
[[ ! -e "$out" && ! -e "$out.safe-derived" ]]
# Do not put mutable output under an input tree, or before/after input checks would be ambiguous.
for tree in "$r" "$source_root" "$host" "$network";do [[ "$out" != "$tree" && "$out" != "$tree/"* ]] || { echo 'fresh output must be outside input trees';exit 2;};done
mkdir -p "$out"
export LD_LIBRARY_PATH="$lua${LD_LIBRARY_PATH:+:$LD_LIBRARY_PATH}"
extra=("$@")
finish(){
 rc=$?;trap - EXIT;set +e
 python3 "$r/capture_inputs.py" "$case_name" "$source_root" "$host" "$network" "$maps" "$lua" "$client" "$out/INPUTS_AFTER.json" "${extra[@]}" > "$out/inputs-after.log" 2>&1
 pinrc=$?;if [[ $pinrc == 0 ]];then cmp "$out/INPUTS_BEFORE.json" "$out/INPUTS_AFTER.json" >> "$out/inputs-after.log" 2>&1;pinrc=$?;fi
 printf '%s\n' "$pinrc" > "$out/inputs-after.exit";if [[ $rc == 0 && $pinrc != 0 ]];then rc=$pinrc;fi
 printf '%s\n' "$rc" > "$out/overall.exit"
 python3 "$r/export_safe.py" "$out" "$out.safe-derived" > "$out/safe-export.log" 2>&1;saferc=$?
 printf '%s\n' "$saferc" > "$out/safe-export.exit";if [[ $rc == 0 && $saferc != 0 ]];then rc=$saferc;fi
 printf '%s\n' "$rc" > "$out/overall.exit";exit "$rc"
}
trap finish EXIT
python3 "$r/capture_inputs.py" "$case_name" "$source_root" "$host" "$network" "$maps" "$lua" "$client" "$out/INPUTS_BEFORE.json" "${extra[@]}"
projects=("$r/$case_name/"*.csproj);[[ ${#projects[@]} == 1 ]]
set +e
dotnet build "${projects[0]}" -m:1 -p:UseSharedCompilation=false -p:BuildInParallel=false -p:NuGetAudit=false -p:HostSnapshot="$host" -p:ClientSnapshot="$network" > "$out/build.log" 2>&1
rc=$?;set -e;printf '%s\n' "$rc" > "$out/build.exit";[[ $rc == 0 ]] || exit "$rc"
args=("$source_root" "$maps" "$out/case")
if [[ $case_name == WorldCold ]];then [[ ${#extra[@]} -ge 2 ]];args=("$source_root" "$maps" "${extra[0]}" "${extra[1]}" "$out/case" "${extra[@]:2}");fi
set +e
timeout 240 dotnet "$r/$case_name/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" "${args[@]}" > "$out/case.log" 2>&1
rc=$?;set -e;printf '%s\n' "$rc" > "$out/case.exit";tail -20 "$out/case.log";exit "$rc"
