#!/bin/sh
set -eu
cd "$(dirname "$0")/../.."
exec python3 tests/StarterTownClient/run_live.py \
  --tools tests/StarterTownClient/reconstructed-tools.json \
  --output validation/town-render-male-ui-final-r3 \
  --lease-granted
