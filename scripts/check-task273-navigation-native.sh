#!/usr/bin/env bash
# Executes the already-built client only; use an existing desktop/display.
set -euo pipefail
if [[ $# != 4 || $4 != --lease-granted ]]; then
  echo 'Usage: check-task273-navigation-native.sh <repository-root> <fresh-output> <pointer|resize|close|regress> --lease-granted' >&2; exit 2
fi
root=$(cd "$1" && pwd); out=$2; mode=$3
: "${GODOT:?Set GODOT to the verified Godot .NET executable}"
[[ -n "${DISPLAY-}${WAYLAND_DISPLAY-}" ]] || { echo 'An existing native display is required' >&2; exit 2; }
[[ ! -e "$out" ]] || { echo 'Fresh output is required' >&2; exit 2; }
[[ -f "$root/client/.godot/mono/temp/bin/Debug/Jianxia2.Client.dll" ]] || { echo 'Build the client first' >&2; exit 2; }
mkdir -p "$out"; out=$(cd "$out" && pwd)
export DOTNET_PROCESSOR_COUNT=1 DOTNET_GCHeapHardLimit=0x30000000 DOTNET_GCConserveMemory=9
run() { local name=$1 scene=$2; set +e; "$GODOT" --audio-driver Dummy --path "$root/client" "$scene" > "$out/$name.log" 2>&1; local code=$?; set -e; printf '%s\n' "$code" > "$out/$name.exit"; [[ $code == 0 ]]; }
case "$mode" in
  pointer|resize)
    export TASK273_POINTER_OUTPUT="$out/pointer"
    scene=res://QA/Task273PointerProbe.tscn
    [[ $mode == pointer ]] || scene=res://QA/Task273PointerResizeProbe.tscn
    run pointer "$scene" ;;
  close)
    export TASK273_CLOSE_OUTPUT="$out/close-pointer.json"
    run close-pointer res://QA/Task273ClosePointerProbe.tscn ;;
  regress)
    export TASK_JOURNAL_OUTPUT="$out/old-journal"
    run old-journal res://QA/TaskJournalAcceptance.tscn
    export JIAYE_VISUAL_QA_OUTPUT="$out/gs36" JIAYE_VISUAL_RENDER=1
    run gs36 res://SkillVisual/QA/JiayeUnityVisualAcceptance.tscn
    export ORDINARY_COMBAT_UI_OUTPUT="$out/old35"
    run old35 res://QA/OrdinaryCombatUiChecks.tscn ;;
  *) echo 'Unsupported mode' >&2; exit 2 ;;
esac
