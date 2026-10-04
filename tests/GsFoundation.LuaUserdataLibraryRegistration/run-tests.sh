#!/usr/bin/env bash
set -euo pipefail
repo="$(cd "$(dirname "$0")/../.." && pwd)"
: "${GS_ELF:?Set GS_ELF to the fixed decoded ELF}"
python3 -B "$repo/tests/GsFoundation.LuaUserdataLibraryRegistration/run-aggregate.py"
