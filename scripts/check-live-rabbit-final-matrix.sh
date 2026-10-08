#!/usr/bin/env bash
# Serial same-binary final checks. Run after native capture has stopped.
set -euo pipefail
root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
maps="${1:?Pass the verified maps_s.pak FILE}"
out="${2:?Pass a fresh report directory}"
[[ -f "$maps" && ! -e "$out" ]] || { echo 'maps FILE and fresh report directory required' >&2; exit 2; }
mkdir -p "$out"; out="$(cd "$out" && pwd)"; cd "$root"
unset LIVE_RABBIT_TARGETED_FIXTURE LIVE_RABBIT_PRESERVE_FIXTURE_DIR
host=server-business/Online/bin/Debug/net8.0/Jianxia2.BusinessHost.dll
expected="$(sha256sum "$host" | cut -d' ' -f1)"
export EXPECTED_FINAL_HOST_SHA256="$expected"
printf '%s\n' "$expected" > "$out/expected-host.sha256"
for name in LiveRabbitHost OrdinaryCombatHost ActiveSkillHost LuohanWholeHost OrdinaryCombatPolicy OrdinaryGrowth OrdinaryProgression OrdinaryCrafting NoviceHuntingHost; do
  mapfile -t projects < <(find "tests/$name" -maxdepth 1 -name '*.csproj' -type f | sort)
  [[ ${#projects[@]} == 1 ]] || { echo "ambiguous test project: $name" >&2; exit 2; }
  project="${projects[0]}"
  dotnet build "$project" --nologo -m:1 -p:UseSharedCompilation=false -nodeReuse:false > "$out/$name-build.log" 2>&1
  current="$(sha256sum "$host" | cut -d' ' -f1)"
  [[ "$current" == "$expected" ]] || { echo "host binary changed in $name: $current" >&2; exit 3; }
  case "$name" in
    OrdinaryCombatPolicy|OrdinaryGrowth|OrdinaryProgression|OrdinaryCrafting) args=("$root" "$out/$name.json");;
    *) args=("$root" "$maps" "$out/$name");;
  esac
  dotnet run --no-build --project "$project" -- "${args[@]}" > "$out/$name.log" 2>&1
  copied="tests/$name/bin/Debug/net8.0/Jianxia2.BusinessHost.dll"
  [[ "$(sha256sum "$copied" | cut -d' ' -f1)" == "$expected" ]] || { echo "stale test host copy: $name" >&2; exit 3; }
  tail -5 "$out/$name.log"
done
printf 'FINAL_MATRIX_SAME_HOST %s\n' "$expected"
