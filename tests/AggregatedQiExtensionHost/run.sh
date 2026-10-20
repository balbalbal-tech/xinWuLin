#!/usr/bin/env bash
set -euo pipefail
ROOT="${1:?checkout root}"; MAPS="${2:?verified original maps_s.pak}"; HOST="${3:?frozen Host output directory}"; CLIENT="${4:?matching production client Networking directory}"; NATIVE="${5:?source-built modern Lua bridge directory}"; OUT="${6:?fresh evidence path}"; DOTNET="${7:?dotnet executable}"; OLD="${8:-}"; OLD27="${9:-}"
[[ ! -e "$OUT" ]] || { echo 'fresh evidence path required' >&2; exit 2; }
HERE="$(cd -- "$(dirname -- "$0")" && pwd)"
export DOTNET_ROOT="$(dirname "$DOTNET")" LD_LIBRARY_PATH="$NATIVE${LD_LIBRARY_PATH:+:$LD_LIBRARY_PATH}"
"$DOTNET" build "$HERE/AggregatedQiExtensionHost.csproj" -m:1 -p:UseSharedCompilation=false -p:BuildInParallel=false -p:NuGetAudit=false -p:HostSnapshot="$HOST" -p:ClientSnapshot="$CLIENT" > "$OUT.build.log" 2>&1
sha256sum "$HOST/Jianxia2.BusinessHost.dll" "$HOST/Jianxia2.Shared.dll" > "$OUT.binary.sha256"
set +e
if [[ -n "$OLD" && -n "$OLD27" ]]; then echo "one historical fixture only" >&2; exit 2; fi
if [[ -n "$OLD" ]]; then export QI24_PRIOR23="$OLD"; fi
if [[ -n "$OLD27" ]]; then export QI28_PRIOR27="$OLD27"; fi
"$DOTNET" "$HERE/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" "$ROOT" "$MAPS" "$OUT" > "$OUT.log" 2>&1
rc=$?; echo "$rc" > "$OUT.exit"; exit "$rc"
