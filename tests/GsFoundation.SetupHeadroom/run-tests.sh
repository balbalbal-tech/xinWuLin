#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/../.."
: "${GS_ELF:?Set GS_ELF to the pinned original input, opened as data only}"
python3 -B tests/GsFoundation.SetupHeadroom/verify_scope.py
python3 -B tests/GsFoundation.SetupHeadroom/verify_source.py --reader "${GS_ELF_READER:-tools/gs_network/verify_elf.py}"
python3 -B tests/GsFoundation.SetupHeadroom/run_validation.py
python3 -B tests/GsFoundation.TransportBuffer/run_mutations.py
python3 -B tests/GsFoundation.SetupPayload/run_mutations.py
