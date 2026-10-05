#!/usr/bin/env bash
set -euo pipefail
repo="$(cd "$(dirname "$0")/../.." && pwd)"
: "${GS_ELF:?Set GS_ELF to fixed decoded ELF}"
python3 -B "$repo/tools/gs_lua_stack_inspection/run_checks.py" --repo "$repo" --elf "$GS_ELF" "$@"
