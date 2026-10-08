#!/usr/bin/env bash
# Sequential only; root resource lease must already be held.
set -euo pipefail
root="$(cd -- "$(dirname -- "$0")/.." && pwd)"
source "$root/../../shared-game-dev-tools-20261004/env.sh"
export DOTNET_PROCESSOR_COUNT=2
export LD_LIBRARY_PATH="$root/../runtime/ordinary-growth-20261007/native-r1"
export MAPS_S_PAK="$root/../../inputs/uploaded-gs-followups-20261004/extracted/maps_s.pak"
out="${1:?fresh integration result directory required}"
[[ ! -e "$out" ]] || { echo 'fresh output required' >&2; exit 2; }
mkdir -p "$out"; out="$(cd "$out" && pwd)"
trap 'code=$?; printf "%s\n" "$code" > "$out/pipeline-exit-code.txt"' EXIT
cd "$root"
for project in client/Jianxia2.Client.csproj tests/StarterStoryHost/StarterStoryHost.Tests.csproj tests/ActiveSkillCooldown/ActiveSkillCooldown.Tests.csproj tests/ActiveSkillHost/ActiveSkillHost.Tests.csproj tests/OrdinaryCraftingHost/OrdinaryCraftingHost.Tests.csproj tests/LifeSkillJournal/LifeSkillJournal.Tests.csproj; do
 name="$(basename "$(dirname "$project")")"
 dotnet build "$project" -m:1 -nodeReuse:false -p:UseSharedCompilation=false --verbosity minimal > "$out/build-$name.log" 2>&1
done
sha256sum client/.godot/mono/temp/bin/Debug/Jianxia2.Client.dll server-business/Online/bin/Debug/net8.0/Jianxia2.BusinessHost.dll > "$out/binaries-before.sha256"
"$GODOT" --headless --audio-driver Dummy --path client res://QA/NpcApproachProbe.tscn > "$out/npc-approach.log" 2>&1
NPC_DEADLINE_OUTPUT="$out/npc-deadline" "$GODOT" --headless --audio-driver Dummy --path client res://QA/NpcDeadlineProbe.tscn > "$out/npc-deadline.log" 2>&1
TASK_JOURNAL_OUTPUT="$out/task-journal" "$GODOT" --headless --audio-driver Dummy --path client res://QA/TaskJournalAcceptance.tscn > "$out/task-journal.log" 2>&1
"$GODOT" --headless --audio-driver Dummy --path client res://QA/LifeSkillJournalUiChecks.tscn > "$out/life-journal-ui.log" 2>&1
LUOHAN_VISUAL_QA_OUTPUT="$out/effects" "$GODOT" --headless --audio-driver Dummy --path client res://SkillVisual/QA/LuohanUnityVisualAcceptance.tscn > "$out/effects.log" 2>&1
ROLE_BAG_PREVIEW_OUTPUT="$out/preview" "$GODOT" --headless --audio-driver Dummy --path client res://QA/RoleBagPreviewAcceptance.tscn > "$out/preview.log" 2>&1
"$GODOT" --headless --audio-driver Dummy --path client res://QA/OrdinaryStorageBoundaryProbe.tscn > "$out/storage-boundary.log" 2>&1
for name in StarterStoryHost ActiveSkillCooldown ActiveSkillHost OrdinaryCraftingHost; do
 project="tests/$name/$name.Tests.csproj"
 dll="tests/$name/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll"
 dotnet "$dll" "$root" "$MAPS_S_PAK" "$out/tcp-$name" > "$out/tcp-$name.log" 2>&1
done
dotnet tests/LifeSkillJournal/bin/Debug/net8.0/LifeSkillJournal.Tests.dll > "$out/life-journal-model.log" 2>&1
python3 tests/ActiveSkillCooldown/run_headless.py "$out/active-skill-live" > "$out/active-skill-live.log" 2>&1
python3 tests/LifeSkillJournal/verify_sources.py > "$out/life-journal-sources.log" 2>&1
python3 tools/tests/test_effect_transform_fields.py > "$out/effect-source-numeric.log" 2>&1
sha256sum -c "$out/binaries-before.sha256" > "$out/binaries-after-check.log"
if grep -E '^ERROR:|FAILED|_FAIL ' "$out"/*.log; then echo 'Unexpected engine/test errors' >&2; exit 1; fi
printf 'PASS second gameplay same-binary headless and actual TCP gates\n'
