# Recorded phase remains visible in task details

The original quest-status widget becomes a navigation button when navigation is allowed. The detail now separately shows “上次确认状态”, so Accepted, AwaitingSubmit, Completed and unknown records remain distinguishable without giving up the navigation button. Completed retains the existing reward-receipt qualification. Loading and empty replies display no invented phase. Navigation authority, callbacks, snapshot ownership and server behavior are unchanged. This is NEW presentation of recorded facts, not real-time task authority or restoration of original task rules.

## Production change

- `client/Business/NewRecordedQuestJournalPresentation.cs`: centralizes the existing detailed phase labels.
- `client/UI/NewRecordedQuestJournalView.cs`: uses that same phase for the unchanged non-navigation label and adds it to the selected task detail.

The ordinary BAT route reaches this View through BusinessMain, NewConfiguredWorldMain.SourceHud and TaskJournal. The test below does not execute that complete entry/login/Host route. The separate reward-experience Reason change is not part of this two-file patch.

## Current validation

normal-02 passed 26 pure checks: the actual existing 20 selection/presentation checks plus 6 detailed phase mappings. Native Godot passed 77 checks: 22 type/runtime-PE/PDB/source identity checks and 55 real View business checks (47 retained regressions plus 8 detail-state cases). The retained checks include real viewport keyboard input, focus, scrolling, refresh, row selection, stale callbacks, close/reopen and retired ownership. The new cases show each recorded phase alongside navigation, reject stale completed text during Loading or empty results, prevent unknown rows inheriting completion, and issue no additional navigation or read callbacks.

This uses original QuestListForm widgets and complete declared resources with synthetic admitted-shape snapshots and an explicit View owner. It does not demonstrate actual Main-to-Host traffic, pixel/GPU rendering, a live save replay or all ordinary task workflows.

Both builds had zero warnings/errors. normal-02 took 6.27 seconds; peak group 362408 KiB and process 314408 KiB. Exit 0, no resource guard stop. Final cumulative output 39170048 B includes the first attempt and preservation, below 48 MiB. The original 120 second/1024 MiB group/768 MiB process limits, 2.25 GiB startup and 2.125 GiB stop thresholds and serial runtime lock were retained. All 203 manifest input hashes matched after execution. The runtime lock was reacquired and released afterward.

## First attempt retained

normal-01 passed the same 26 pure checks and the 3 native type-identity checks. A newly added diagnostic then tried to hash Assembly.Location, which is empty for Godot's memory-loaded fixture. It failed before View creation; none of the 47 retained or 8 new View checks ran. This was not a production assertion or a resource stop. Both logs, original Probe and inputs, PE/PDB hashes and preservation mapping are retained. Native binary bytes remain in the runtime target; this repository package contains text evidence only.

The only normal-02 correction replaced that diagnostic. It reads the exact manifest-listed PE paths, matches loaded FullName and ModuleVersionId to PE metadata, verifies fixed dependency SHA, complete portable PDB GUID/Stamp/Age and normalized checksum, and checks all 4 current native source documents. This is a runtime identity match to fixed files, not a hash of loaded memory bytes. Production, all business assertions, resources and budgets were unchanged.

## Dependency and resource boundary

Three current production sources (View, Presentation, Selection) were compiled directly into the fixture. The3 type-identity assertions confirm these types come from that fixture, not a same-named old DLL. Fixed dependencies are 87 DLLs and 85 PDBs from the successful Actor-Publisher93 stage, not 87 current source files or a new full Client build. Loaded SourcePrefab/Scroll assembly SHA is ee5a03caf6735cf2eb4ded3e2c5f5525dd650c69b249b081e45a4efbc243117a; loaded Shared SHA is 61014fef0cbfcd498647a7eaa8278176c9602d2c997d9aaa04ab009ae23f26cf. The 7 directly used UI helper sources match 93's source manifest. The Shared portable PDB document for New_RecordedQuestLogProtocol matches current source SHA 5d493a6b5cb7c14343e4373dc7a52ff329f53d2bd0888a9f50b44e861a7efad4.

All 10 resources are pinned in manifest.json, including original QuestListForm JSON, all its declared PNG/font paths, Ui's direct simhei.ttf and SourceFonts' explicit CJK fallback. They total 30287668 logical bytes and link to the current repository, not an old worktree. JSON/fonts use Godot.FileAccess followed by AssetFile.Validate; PNG uses Godot.FileAccess and validated decoding. This UI path does not call the filesystem AssetFile.Read that rejects symlinks. No asset-read security check was bypassed, and no resource was cropped, omitted or substituted.

`input-plan.json` is the initial preparation plan; final executed inputs are `manifest.json`. `normal-01-preserved` keeps the original preparation and diagnostic source. `pdb-source-verification.json` separately verifies 4 native and 3 pure source documents. Archived projects/scripts retain the exact execution paths; a fresh reproduction needs corresponding pinned dependencies and a separately approved resource window. No legacy frozen client-scene target was run.
