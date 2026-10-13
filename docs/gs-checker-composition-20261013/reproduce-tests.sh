#!/usr/bin/env bash
# Formal current same-repository reproduction. No workspace dependency fallback.
set -euo pipefail
here="$(cd "$(dirname "$0")" && pwd)"
repo="${GS_REPOSITORY_ROOT:-$(cd "$here/../.." && pwd)}"
sdk="${DOTNET_ROOT:?Set DOTNET_ROOT to the existing pinned dotnet-8.0.425 directory}"
out="${GS_VERIFICATION_OUTPUT:-$repo/runtime/gs-foundation/transport-verification}"
lock="${GS_SDK_LOCK_ROOT:-$repo}"
export PYTHONDONTWRITEBYTECODE=1
python3 "$here/reproduce.py" --root "$repo" --overlay "$repo" --sdk "$sdk" --out "$out/roslyn" --lock-root "$lock" --formal --mode all --log-name formal-all.compile.json
python3 "$here/reproduce-standard.py" --root "$repo" --sdk "$sdk" --out "$out/standard" --lock-root "$lock"
