#!/bin/bash
set -euo pipefail
source recovery-2350/tools/environment.sh
BASE="$PWD/recovery-2350/store/guide-open-cache-negatives"
CONFIG="$PWD/recovery-2350/integration-character-lobby/stage/config/new-configured-world"
exec 9>"$RUNTIME_LOCK";flock 9
python recovery-2350/run_bounded.py --timeout 120 --total-mib 1024 --process-mib 768 --log "$BASE/store74.log" -- dotnet "$BASE/store74-bin/OrdinaryGuide1206ReadingStoreSmoke.dll" "$CONFIG" "$BASE/store74-run1" "$PWD/recovery-2350/server/ordinary-guide1206/overlay/config/new-configured-world/ordinary-guide1206-source-deployment.v1.json" "$CONFIG/talk-kill-source-deployment.v1.json"
