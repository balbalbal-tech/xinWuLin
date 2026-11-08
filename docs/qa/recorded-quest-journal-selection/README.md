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
- All 14 executable checks passed: initial selection, explicit selection,
  unknown ID, refresh pending, unavailable/retry, reorder, removed row,
  no revival, confirmed empty, close/reopen and retirement during refresh.
- `git diff --check` passed.
- Normal project restore/build was attempted but failed in NuGet migration
  initialization with `System.IO.IOException` creating `NuGet-Migrations`
  Mutex. Direct compiler checks do not replace full Client/Host builds or
  Godot UI acceptance. Native UI and Windows verification remain outstanding.

Normal test command once the environment supports NuGet:

    dotnet run --project tests/RecordedQuestJournalSelection/RecordedQuestJournalSelection.csproj -c Release
