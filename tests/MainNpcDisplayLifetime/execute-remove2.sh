#!/bin/bash
set -euo pipefail
export DISPLAY_FIXED=1 DISPLAY_EXIT=remove
R=/workspace/scratch/82170c2f696a
P="$R/main-integration-validation-20261109/display-main-preparation"
export TMPDIR="$P/tmp"
mkdir -p "$TMPDIR"
bash "$R/xinwulin-clean-clone-20261108/tests/RebindQueuedSessionCoordinator/run.sh" "$R/xinwulin-clean-clone-20261108" "$R/rebind-task-lifetime-native-stage-04" "$P" remove-02-native.log "$P/remove-02-fresh"
