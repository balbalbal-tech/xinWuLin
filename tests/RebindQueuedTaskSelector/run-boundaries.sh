#!/bin/bash
set -euo pipefail
repo="$1";stage="$2";out="$3"
for scenario in before-ready default owner-loss; do
 SELECTOR_BOUNDARY="$scenario" bash "$repo/tests/RebindQueuedSessionCoordinator/run.sh" "$repo" "$stage" "$out" "native-boundary-$scenario.log" "$stage/queued-selector-boundary-$scenario-fresh-20261109"
done
