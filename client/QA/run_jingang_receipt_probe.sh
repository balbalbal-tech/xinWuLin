#!/usr/bin/env bash
set -euo pipefail
# First compile the private client only after acquiring the shared fullbuild slot.
# This script only invokes an already built private client, never a server/save.
: "${GODOT_BIN:?Set recovered source-capable Godot executable}"
"$GODOT_BIN" --headless --path "$1" res://QA/JingangReceiptProbe.tscn
