#!/bin/bash
set -euo pipefail
R=/workspace/scratch/82170c2f696a
P="$R/main-integration-validation-20261109/display-main-preparation"
export TMPDIR="$P/tmp"
mkdir -p "$TMPDIR"
bash "$R/xinwulin-clean-clone-20261108/tests/RebindQueuedSessionCoordinator/run.sh" "$R/xinwulin-clean-clone-20261108" "$R/rebind-task-lifetime-native-stage-04" "$P" normal-01-native.log "$P/normal-01-fresh"
