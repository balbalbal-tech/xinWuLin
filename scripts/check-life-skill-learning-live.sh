#!/usr/bin/env bash
# Launch from the existing authorized native cloud terminal after receiving the
# exclusive heavy/display lease. This script neither configures nor creates X11.
set -euo pipefail
root="$(cd -- "$(dirname -- "$0")/.." && pwd)"
out="${1:?fresh output directory required}"
[[ "${2:-}" == '--lease-granted' ]] || { echo 'exclusive heavy/display lease required' >&2; exit 2; }
[[ -n "${DISPLAY:-}" || -n "${WAYLAND_DISPLAY:-}" ]] || { echo 'existing native display required' >&2; exit 2; }
[[ ! -e "$out" ]] || { echo 'fresh output directory required' >&2; exit 2; }
mkdir -p "$out"; out="$(cd "$out" && pwd)"
trap 'code=$?; printf "%s\n" "$code" > "$out/pipeline-exit-code.txt"' EXIT
source "$root/../../shared-game-dev-tools-20261004/env.sh"
export DOTNET_PROCESSOR_COUNT=2
cd "$root"
python3 -m py_compile client/QA/run_life_skill_learning_live.py
python3 tests/LifeSkillJournal/verify_sources.py > "$out/source-proof.log"
for project in server-business/Online/Jianxia2.BusinessHost.csproj client/Jianxia2.Client.csproj; do
  name="$(basename "$project" .csproj)"
  dotnet build "$project" -m:1 /nodeReuse:false -p:UseSharedCompilation=false --nologo > "$out/build-$name.log" 2>&1
done
tools="$root/../runtime/ordinary-growth-20261007/render-tools.json"
python3 client/QA/run_life_skill_learning_live.py --tools "$tools" --output "$out/male" --lease-granted > "$out/male-console.log" 2>&1
python3 client/QA/run_life_skill_learning_live.py --tools "$tools" --output "$out/female" --female --lease-granted > "$out/female-console.log" 2>&1
echo 'PASS fresh ordinary family1 learned list and cold process retention, male and female'
