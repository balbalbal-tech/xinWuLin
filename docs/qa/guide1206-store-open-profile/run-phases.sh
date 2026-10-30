#!/bin/bash
set -euo pipefail
source recovery-2350/tools/environment.sh
BASE="$PWD/recovery-2350/store/guide-open-profile"
CONFIG="$PWD/recovery-2350/server/ordinary-guide1206-paired/stage/config/new-configured-world"
PRE=$(find "$PWD/recovery-2350/client/ordinary1206-chain-run1/07-guide1206-accept/save/directory/characters" -mindepth 2 -maxdepth 2 -type d -name aggregate)
POST=$(find "$PWD/recovery-2350/client/ordinary1206-chain-run1/08-guide1206-arrive-submit-retry1/save/directory/characters" -mindepth 2 -maxdepth 2 -type d -name aggregate)
exec 9>"$RUNTIME_LOCK"; flock 9
python recovery-2350/run_bounded.py --timeout 120 --total-mib 1024 --process-mib 768 --log "$BASE/build2.log" -- dotnet build "$BASE/Profile.csproj" --source "$GODOT_NUGET_SOURCE" -m:1 -p:UseSharedCompilation=false --nologo -v:q
mkdir -p "$BASE/phase2"; cd "$BASE/phase2"
python "$OLDPWD/recovery-2350/run_bounded.py" --timeout 180 --total-mib 1024 --process-mib 768 --log "$BASE/open2.log" -- dotnet "$BASE/bin/Debug/net8.0/Profile.dll" "$CONFIG" "$POST"
