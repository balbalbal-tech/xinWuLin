#!/bin/bash
set -euo pipefail
source recovery-2350/tools/environment.sh
ROOT="$PWD";BASE="$ROOT/recovery-2350/store/guide-open-cache-negatives"
CONFIG="$ROOT/recovery-2350/server/ordinary-guide1206-paired/stage/config/new-configured-world"
SOURCE=$(find "$ROOT/recovery-2350/client/ordinary1206-chain-run1/08-guide1206-arrive-submit-retry1/save/directory/characters" -mindepth 2 -maxdepth 2 -type d -name aggregate)
NEW="$ROOT/recovery-2350/store/guide-recovery-memo/stage/server-business/All31ManualLevelAggregate/store/bin/Debug/net8.0/All31ManualLevelAggregate.dll"
exec 9>"$RUNTIME_LOCK";flock 9
python recovery-2350/run_bounded.py --timeout 120 --total-mib 1024 --process-mib 768 --log "$BASE/build1.log" -- dotnet build "$BASE/Negatives.csproj" --source "$GODOT_NUGET_SOURCE" -m:1 -p:UseSharedCompilation=false --nologo -v:q
[ "$(sha256sum "$NEW" | cut -d' ' -f1)" = f017300bc21fea917bae722da1e9e6f4cf815dbde68e79533e556bfbb4a0fca3 ]
cp "$NEW" "$BASE/bin/Debug/net8.0/All31ManualLevelAggregate.dll"
cd "$BASE"
python "$ROOT/recovery-2350/run_bounded.py" --timeout 180 --total-mib 1024 --process-mib 768 --log "$BASE/negative1.log" -- dotnet "$BASE/bin/Debug/net8.0/Negatives.dll" "$CONFIG" "$SOURCE"
