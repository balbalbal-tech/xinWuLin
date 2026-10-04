#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/../.."
: "${GS_ELF:?Set GS_ELF to the authorized original ELF read only as data}"
: "${GS_ELF_READER:?Set GS_ELF_READER to the existing pinned tools/gs_network/verify_elf.py}"
export DOTNET_GCHeapHardLimit=0x20000000 DOTNET_PROCESSOR_COUNT=2
python3 -B tests/GsFoundation.AcceptCandidate/verify_scope.py
python3 -B tests/GsFoundation.AcceptCandidate/verify_source.py --reader "$GS_ELF_READER"
python3 -B tests/GsFoundation.AcceptCandidate/verify_framework.py
python3 -B tests/GsFoundation.AcceptCandidate/run_validation.py
python3 -B tests/GsFoundation.AcceptCandidate/run_mutations.py
