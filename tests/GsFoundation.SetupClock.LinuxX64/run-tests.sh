#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/../.."
: "${GS_ELF:?Set GS_ELF to the authorized pinned input, opened as data only}"
python3 -B tests/GsFoundation.SetupClock.LinuxX64/verify_scope.py
python3 -B tests/GsFoundation.SetupClock.LinuxX64/verify_source.py --reader "${GS_ELF_READER:-tools/gs_network/verify_elf.py}"
python3 -B tests/GsFoundation.SetupClock.LinuxX64/run_validation.py
python3 -B tests/GsFoundation.SetupClock.LinuxX64/run_mutations.py
