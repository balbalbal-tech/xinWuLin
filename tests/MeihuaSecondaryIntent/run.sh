#!/usr/bin/env bash
set -euo pipefail
DOTNET="${1:?dotnet executable}"; ROOT="${2:?read-only Meihua resources}"; SKILLS="${3:?read-only skills.txt}"; QI="${4:?exact frozen AggregatedQiOwner.cs}"; OUT="${5:?fresh evidence prefix}"
[[ ! -e "$OUT.log" && ! -e "$OUT.build.log" ]] || { echo 'fresh evidence prefix required' >&2; exit 2; }
[[ "$(sha256sum "$QI" | cut -d' ' -f1)" == f73394c3978545c25bdadeb5acd0e0a78835dd084d51d47720c1e9c8eaf2fce1 ]] || { echo 'frozen resource owner snapshot mismatch' >&2; exit 2; }
HERE="$(cd -- "$(dirname -- "$0")" && pwd)"
"$DOTNET" build "$HERE/MeihuaSecondaryIntent.csproj" -m:1 -p:UseSharedCompilation=false -p:NuGetAudit=false -p:QiReducerSnapshot="$QI" > "$OUT.build.log" 2>&1
"$DOTNET" "$HERE/bin/Debug/net8.0/MeihuaSecondaryIntent.dll" "$ROOT" "$SKILLS" > "$OUT.log" 2>&1
sha256sum "$QI" "$ROOT/2374.lua" "$ROOT/2377.lua" "$SKILLS" > "$OUT.inputs.sha256"
