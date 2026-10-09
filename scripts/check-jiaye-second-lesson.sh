#!/usr/bin/env bash
# Run serially only after the coordinator grants the exclusive build/test lease.
set -euo pipefail
root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
maps="$(realpath "${1:?Pass verified maps_s.pak file}")"
native="$(realpath "${2:?Pass reconstructed native-library directory}")"
out="${3:?Pass fresh report directory}"
[[ -f "$maps" && -d "$native" && ! -e "$out" ]] || { echo 'Verified maps, native directory and fresh report directory required' >&2; exit 2; }
[[ "$(sha256sum "$maps" | cut -d' ' -f1)" == 97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585 ]] || { echo 'Original maps package hash mismatch' >&2; exit 2; }
mkdir -p "$out"; out="$(cd "$out" && pwd)"; cd "$root"
export LD_LIBRARY_PATH="$native${LD_LIBRARY_PATH:+:$LD_LIBRARY_PATH}"
export DOTNET_GCHeapHardLimit="${DOTNET_GCHeapHardLimit:-0x50000000}"
for name in JiayeLegacyWire JiayeSecondLesson; do
  project="tests/$name/$name.Tests.csproj"
  dotnet build "$project" -m:1 -p:UseSharedCompilation=false -nodeReuse:false --nologo > "$out/$name-build.log" 2>&1
  if [[ "$name" == JiayeLegacyWire ]]; then args=("$out/legacy-wire.json"); else args=("$root" "$maps" "$out/tcp"); fi
  dotnet run --no-build --project "$project" -- "${args[@]}" > "$out/$name.log" 2>&1
  tail -5 "$out/$name.log"
done
