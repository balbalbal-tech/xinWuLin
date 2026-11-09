# Recorded quest journal: keep reading the selected task

This NEW client-only reading improvement retains the selected quest ID across
an explicit read-only refresh. Previously every new snapshot selected its first
row, interrupting reading of a later task.

The preference is not task authority. While a refresh is pending, timed out, or
unavailable, the displayed selection and old rows are removed. Existing `shown`
and current-owner guards continue to control details and navigation. Once a new
confirmed snapshot arrives, the same quest is selected only if it still exists.
If it disappeared, selection falls back to the new first row; a confirmed empty
list clears the preference. Close, reopen, context retirement, and tree exit
clear it. No quest mutation, credential, NPC catalog, reward, or navigation rule
is changed. This does not claim restoration of original-client behavior.

## Validation (2026-11-08, cloud Linux)

- Production selection class compiled with SDK 8.0.427 Roslyn, nullable and
  warnings-as-errors enabled, against .NET 8.0.33 reference assemblies.
- All 14 executable checks passed in both normal Debug and Release `dotnet run`: initial selection, explicit selection,
  unknown ID, refresh pending, unavailable/retry, reorder, removed row,
  no revival, confirmed empty, close/reopen and retirement during refresh.
- `git diff --check` passed.
- The initial NuGet migration Mutex failure was resolved by setting the
  cloud toolchain’s `XDG_RUNTIME_DIR`. Client restore then passed using a serial
  build (`-m:1 /p:BuildInParallel=false /p:UseSharedCompilation=false`).
- Full Client Release build passed with zero warnings and zero errors. The
  concurrent Debug build terminated with compiler exit 137, so a successful
  full Debug build is not claimed.
- Eight Godot 4.6.3 headless component checks passed using the actual retained
  journal widgets and the built Release client assembly. They cover selected
  detail, refresh clearing, stale row callbacks, disabled navigation, reordered
  refresh, removed and empty tasks, reopen, and owner retirement. Snapshots are
  synthetic; this is not live Main-to-Host acceptance or mouse/pixel QA.
- Windows, GPU/pixel rendering and live server acceptance remain unverified.

Normal test command once the environment supports NuGet:

    dotnet run --project tests/RecordedQuestJournalSelection/RecordedQuestJournalSelection.csproj -c Release

Component test reproduction (Linux, from repository root):

    dotnet build tests/RecordedQuestJournalSelectionNative/JournalHarness.csproj -c Debug -m:1 /p:UseSharedCompilation=false /p:ClientAssemblyDirectory="$PWD/client/.godot/mono/temp/bin/Release"
    ln -s ../../client/assets tests/RecordedQuestJournalSelectionNative/assets
    XDG_DATA_HOME=<writable-test-data-directory> "$GODOT_MONO" --headless --path tests/RecordedQuestJournalSelectionNative --quit-after 120

The asset symlink is a local test setup, not a replacement or copied source asset.
The committed `native.log` records the eight checks.
