# Newer portal selection: controlled before/after checks

The production fix queues the selected portal through the existing Move path when commandRevision is still outstanding, even if the last supplied position is already in contact. An older walk can otherwise carry the player away after a newer portal selection cleared the queue.

The same Program runs both variants. Four production method bodies (SelectPortal, Move, FlushMove, TickPortalTravel), the real cancellation body and command-clear/retirement fragments are preserved exactly. Six DTO/selection declarations are exact source slices inside this controlled assembly, not the real Shared/UI assemblies. Full current Feedback is included unchanged.

## Actual coverage

The two actual runs each produced 14 snapshots across six groups:
1. The baseline stays pending outside B with no return move; the candidate queues and issues B after a supplied newer revision.
2. A later contact position explicitly supplied to both variants produces one travel, not repeated sends.
3. A newer distant C replaces B; only C is moved to and requested.
4. Controlled Escape clears local intent/queue but retains the old command; a later position cannot trigger travel.
5. Already-sent, stale epoch, unavailable, membership and health guards.
6. Existing near/far behavior and controlled retirement.

Contact, health, UI, sender and supplied position delivery are controlled. This is not real Main, InputEvent/modal dispatch, AcceptPosition validation, navigation, network/ACK or Godot. In group 2 the near-B position is explicitly injected into both variants, not inferred to be a server response to their movement. The expected-trace comparator requires the baseline counterexample as well as the candidate result; its ten synthetic negatives are not extra runtime tests.

## Validate preserved evidence

From this directory:
```
python3 -B validate_recorded.py --self-test
python3 -B compare_runs.py --self-test
python3 -B recipe_selftest.py
```
Use `validate_recorded.py --repo /path/to/checkout` to check all four production methods and command-clear/cancellation/retirement fragments. This permits unrelated future Main edits. Add `--strict-publication-main` only to require the exact Main candidate prepared from commit 65ea64fa.

## Prepare offline reproduction, without launching processes

An existing .NET SDK 8.0.428, runtime/reference pack 8.0.34 and Python 3 are required. Nothing is downloaded/restored.
```
python3 -B reproduce.py --sdk-root /path/to/dotnet-8.0.428 --output /tmp/portal-selection-new-run
python3 -B reproduce.py --sdk-root /path/to/dotnet-8.0.428 --output /tmp/portal-selection-new-run --prepare
```
The first prints the recipe. The second prepares a fresh output directory, response/runtimeconfig files, isolated environment and RECIPE.txt. Neither starts .NET. Execute the four explicit commands using your trusted supervisor or operator controls, then run compare_runs.py on the two stdout logs. The generator provides no timeout, process cleanup or OS resource quota. Recorded 30/15/30/15-second stage limits and the 120-second whole-work limit describe the original runner only.

Source and exact original logs/results are included; SDK/DLL/PDB and private coordination receipts are not. RECORDED.json is a path-neutral projection, not the original receipt. Compiled hashes are historical identities, not bit-for-bit rebuild promises across source paths.

## Integration and tradeoffs

The fixture baseline came from Main 258768 at 6ae; all four tested methods/fragments were rechecked against latest 65ea Main a96f9adb. Production is patched on that newer Main, preserving the NPC accept change, rather than copied from the older full Main. One redundant return move can be queued if the older walk already ends at the portal. Entering Move also invokes its existing local point-feedback clear, click-attack cancellation, repeated task-navigation cancellation and CloseNpc. These extra calls are explicit controlled counters; real UI/task/health effects are not validated here.

The r1 fixture was never run because its controlled parameter conflicted with the real pattern-local name. r2 renamed only that controlled parameter and two references. The real production fragment and one-predicate change stayed unchanged. No full client/engine or loaded-MVID result is claimed. See [QA](../../docs/qa/portal-newer-selection-controlled-20261113.md).
