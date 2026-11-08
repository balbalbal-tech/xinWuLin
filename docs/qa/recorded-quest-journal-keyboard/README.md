# NEW recorded quest journal keyboard access

The retained journal disabled keyboard focus on every source button. The client
now enables Tab/Shift-Tab for confirmed task rows, the currently permitted
navigation button, read-only refresh, and close. Enter activates only the focused
button. Moving focus alone never starts navigation, reads, or task execution.

Opening focuses close, a safe action even before records arrive. The explicit
Tab cycle contains only visible, enabled journal controls. When a pending refresh
removes rows or disables its focused control, focus moves to close. An update
while another panel has focus does not steal that focus. Existing owner,
snapshot and generation checks still fence retired callbacks.

This is NEW accessibility behavior, not a claim of original-client restoration.
A Godot theme focus outline is enabled only on these interactive buttons by
removing their empty focus-style override. Original source sprites and other
button states are unchanged. No NPC data, task credential, reward, task rule or
server mutation is changed.

## Validation (2026-11-08)

- 14 production selection-state regression checks passed in Release.
- 22 Godot 4.6.3 headless original-widget checks passed. This includes real
  viewport keyboard events for Tab, Shift-Tab and Enter, refresh interruption,
  stale callbacks, empty/removed rows, close/reopen, one explicit navigation
  callback and no focus theft from another panel. See `native.log`.
- Component build: zero warnings/errors. It compiled the current production
  journal view and selection class with `CompileJournalSources=true`, using
  the previous batch's successfully built Release Client DLLs for dependencies.
  CS0436 alone is suppressed in that explicit overlay mode because the two
  production types intentionally replace their older referenced definitions.
- `git diff --check` passed.
- Full Client build for this batch is **not yet revalidated**: larger client
  builds are paused while concurrent memory failures are investigated. The
  earlier full Release build does not validate this later change.
- No Main-to-Host, Windows, GPU/pixel or screen-reader acceptance is claimed.
  Test task snapshots and navigation callbacks are synthetic; no task is run.

## Reproduce lightweight component checks

Use the cloud toolchain environment and a previously built Client dependency
folder, then from repository root:

    dotnet build tests/RecordedQuestJournalSelectionNative/JournalHarness.csproj -c Debug -m:1 /p:UseSharedCompilation=false /p:CompileJournalSources=true /p:ClientAssemblyDirectory="$PWD/client/.godot/mono/temp/bin/Release"
    ln -s ../../client/assets tests/RecordedQuestJournalSelectionNative/assets
    XDG_DATA_HOME=<writable-test-data-directory> "$GODOT_MONO" --headless --path tests/RecordedQuestJournalSelectionNative --quit-after 600

Skip the symlink creation if the local test asset link already exists. For a
fresh full Client build, omit `CompileJournalSources` to test the built assembly
rather than the source overlay.
