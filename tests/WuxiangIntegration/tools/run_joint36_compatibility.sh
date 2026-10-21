#!/usr/bin/env bash
# Test-only. Requires prebuilt production Host/Client, dotnet, exact source Lua bridge and GODOT_BIN.
# No production build, no gameplay TCP, no account creation or original save writes.
set -euo pipefail
[[ $# -eq 7 ]] || { echo 'usage: run_joint36_compatibility.sh repository-root maps_s.pak owner53-save fault53-save private32-save private33-save fresh-output'; exit 2; }
B=$(realpath "$1"); MAPS=$(realpath "$2"); S1=$(realpath "$3"); S2=$(realpath "$4"); S3=$(realpath "$5"); S4=$(realpath "$6"); OUT=$(realpath -m "$7")
[[ ! -e "$OUT" ]] || { echo 'fresh output required'; exit 2; }; mkdir -p "$OUT"
: "${GODOT_BIN:?set GODOT_BIN to the official compatible Mono Godot executable}"
T="$B/tests/WuxiangIntegration"; H="$B/server-business/Online/bin/Debug/net8.0"; C="$B/client/.godot/mono/temp/bin/Debug"
export DOTNET_PROCESSOR_COUNT=${DOTNET_PROCESSOR_COUNT:-2}
binaries=("$H/Jianxia2.BusinessHost.dll" "$H/Jianxia2.Shared.dll" "$H/GsFoundation.WalkStep.dll" "$C/Jianxia2.Client.dll" "$C/Jianxia2.Shared.dll")
sha256sum "${binaries[@]}" > "$OUT/pins-before.txt"
stage=initial
trap 'result=$?; sha256sum "${binaries[@]}" > "$OUT/pins-after.txt"; cmp "$OUT/pins-before.txt" "$OUT/pins-after.txt" || result=91; printf "stage=%s exit=%s utc=%s\n" "$stage" "$result" "$(date -u +%FT%TZ)" | tee "$OUT/terminal.txt"; exit "$result"' EXIT
stage=build-joint36-cold
dotnet build "$T/tests/joint36-cold/joint36-cold.csproj" -m:1 -p:NuGetAudit=false -p:HostSnapshot="$H" --nologo > "$OUT/$stage.log" 2>&1
stage=joint36-cold
dotnet "$T/tests/joint36-cold/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" "$B" "$MAPS" "$S1" "$S2" "$S3" "$S4" "$OUT/cold" > "$OUT/$stage.log" 2>&1
for test in owner-receiver26 observer-receiver31; do
 stage="build-$test"; dotnet build "$T/tests/$test/$test.csproj" -m:1 -p:NuGetAudit=false -p:ClientBin="$C" --nologo > "$OUT/$stage.log" 2>&1
 stage="$test"; dotnet "$T/tests/$test/bin/Debug/net8.0/$test.dll" > "$OUT/$stage.log" 2>&1
done
export HOME="$OUT/native-home" XDG_DATA_HOME="$OUT/native-home/data" XDG_CONFIG_HOME="$OUT/native-home/config" XDG_CACHE_HOME="$OUT/native-home/cache"
mkdir -p "$HOME" "$XDG_DATA_HOME" "$XDG_CONFIG_HOME" "$XDG_CACHE_HOME"
for test in WuxiangPresentationProbe WuxiangObserverPresentationProbe; do
 stage="$test"; "$GODOT_BIN" --headless --audio-driver Dummy --max-fps 30 --path "$B/client" "res://QA/$test.tscn" > "$OUT/$stage.log" 2>&1
done
stage=completed
