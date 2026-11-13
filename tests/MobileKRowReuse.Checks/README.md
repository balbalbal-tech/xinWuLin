# K skill-row reuse regression checks

The production change keeps at most six skill-ID rows within one K panel. Rebuilds disconnect old callbacks, retire hints and hide rows before rebinding. Closing or reopening creates a new panel-scoped pool. Owner, shortcut-book Epoch and row revision protect stale callbacks; the resource-only preserveChoice path does not rebuild rows.

## Recorded results

- Original behavior: one managed baseline case observed 18 clone calls across three six-row rebuilds.
- Candidate: 16 ordered cases passed, including 48 actual destination-handler swaps, changing learned sets, stale delegates, hidden/reopened panels, real tooltip owner/resize closures, partial clone failure and six-row capacity.
- Official GodotSharp 4.6.3 compile-only: 1,530 known Client/component sources plus one compiler support source on fixed commit `f75f73c9c05a37b211e080657a943261e416431e`, with only this K change. Zero warnings/errors; 12 CS9258 informational messages. This graph does not include the later MapLoader change.
- Pure byte-level PE/PDB inspection matched 1,531 original and 2,480 generated documents, all embedded source bytes, and ten selected K methods to the candidate. The compact record here includes the K document and method bindings, not the complete 4,011-document inventory.

The managed tests compile the **whole** Skills, ShortcutBook and HudTooltip sources. GodotApi.cs, UiBoundary.cs and the hint drawable are explicit controlled doubles. Fake CloseModal does not clear the production K/tooltip collections. Held-press checks prove the sequence of production unsubscribe/ScrollBegin-request/disable/hint-clear/rebind calls, not native release-event cancellation.

## Preserved failed checks

The first fixture never reached managed execution: its fake GetParent returned annotated Node?, unlike the nullable-oblivious official Node API, causing six baseline compilation errors. The corrected declaration still returns the identical parent/null value. Nullable checks and warnings-as-errors were retained; production source and assertions were unchanged.

The initial post-compile reader incorrectly required every one of eight pre-created generator directories to be nonempty. Compilation itself succeeded. A separate read-only consumer verified the actual seven categories against the previous generator inventory, with only ScriptRegistrarGenerator empty. No recompilation was used to repair that reader result.

## Rechecking saved evidence

From the repository root:

    python3 -B tests/MobileKRowReuse.Checks/verify_saved.py --repo . --selftest

This verifies saved record/log/source consistency and 16 negative consistency models. It does **not** rerun managed tests or inspect an installed native UI. Current repo inputs must match the recorded source hashes.

## Prepare-only recipes

With the exact existing .NET SDK 8.0.428 installation:

    python3 -B tests/MobileKRowReuse.Checks/prepare.py --mode managed --repo . --sdk /path/to/sdk --out /new/managed-window

For the known-Client compiler check, use a checkout of the fixed f75 source graph with the candidate overlaid, plus the exact existing Godot packages and Shared/Protocol artifacts listed in toolchain.json:

    python3 -B tests/MobileKRowReuse.Checks/prepare.py --mode api --repo /fixed/f75-plus-K --sdk /path/to/sdk --nuget /path/to/packages --libraries /path/to/fixed-libraries --out /new/api-window

Both commands validate input hashes and only create response files, runtimeconfigs where needed, empty generator directories and PREPARED.json. They do not download tools, execute dotnet, or start a build. Listed execution commands require an independently controlled run with deadlines, bounded logs, isolated replacement HOME/TMP and process-group cleanup. Paths affect new binary/PDB identities, so a future rebuild need not reproduce the stored whole-file hashes.

No SDK, DLL, PDB, original JSON, PNG or font binary is included. The API annotation observation used the official Debug GodotSharp build; the compiler used its separately pinned NuGet API. These are not asserted to be the same binary.

## Untested boundary

No SourcePrefabView constructor, GetImage, Godot engine, rendered K page, native button release, layout, native reference-count cleanup or complete resource build ran in this batch. The PE MVID is read from disk metadata, not observed from a loaded assembly. Shared/Protocol references came from three successful library stages of an earlier window whose later Client stage failed; they are not claimed as a new four-stage success.
