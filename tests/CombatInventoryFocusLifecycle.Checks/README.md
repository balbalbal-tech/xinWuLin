# Read-only combat inventory focus lifecycle

Zero production changes. Six controlled groups / 60 assertions passed using actual close/reset/keyboard-focus methods and real State/Item DTO source. No new production defect was established.

The tested source is fixed at 11a7272396c3af9a31af766ad5b3c8ca80c68a12. The eight methods/properties, original fields and shared fragments were independently byte-matched to 27fce537914559eeaecc7a1ee4baa3e0659f0e8a. The later capacity comparison is outside the tested spans. This is not a combined execution of either full Client or current Main.

## What is real and what is controlled
ActualUi.cs contains exact production spans. Checks.cs runs detail-to-bag close, eligible return focus, unrelated/newer focus protection, late old-tip rejection, reset retirement and synchronous keyboard entry. Whole CombatTestProtocol.cs and CombatTestItemProtocol.cs are taken from matching repository sources rather than duplicated here.

Godot validity/tree/visibility/focus ownership, SourcePrefabView type, selection view, role reset and modal close are explicit managed collaborators. QueueFree marks a control queued and may run a synchronous test hook. This verifies call order in that model, not native deferred release/input scheduling or actual modal teardown. New owner installation is test setup, not Show/Render. Original construction, rendering, GetImage, resource loading and item requests are not executed.

The existing navigation-math/InitialFocusMode, TrainingCloseCopy, Configured inventory and Mobile equipment tests are separate suites and are not included in the 60 assertions.

## Read saved evidence
    python3 -B tests/CombatInventoryFocusLifecycle.Checks/verify_saved.py --selftest

Optional exact-source reconciliation:
    python3 -B tests/CombatInventoryFocusLifecycle.Checks/verify_saved.py --repo /path/to/matching-checkout --selftest

The default reader validates saved evidence only. --repo explicitly requires the declared source hashes, not arbitrary future source revisions. Its current-source proof covers six whole files and twelve spans, not all of 27fce's source graph.

## Prepare only
    python3 -B tests/CombatInventoryFocusLifecycle.Checks/prepare.py --repo /path/to/matching-checkout --sdk /path/to/dotnet-8.0.428 --out /path/to/new-output

This references the already-published tests/CombatTestInventoryCapacityRefresh.Checks/GlobalUsings.cs at its pinned hash. It rebuilds SharedFragments.cs from declared source spans and copies only the two needed whole DTO files. No unrelated full UI graph, SDK, PE/PDB or original assets are redistributed.

The recipe writes ten sources, an RSP, runtimeconfig and two command descriptions. It does not compile, execute, install or download. Actual execution requires a separate isolated runner: csc 30 s, managed 15 s, whole 60 s, 512 MiB GC heap limit (not RSS), 8 MiB per-stage combined logs and process-group cleanup.

## Evidence
Four logs and result.json are byte-exact originals. managed.projection.json is an explicitly labelled selected-field/public-token projection of original execution data, with original hashes. The actual run lasted 1.531 s and both stages exited 0. Binary hashes identify that run; relocation may change newly compiled binary identities. Native focus, layout, server admission, requests and gameplay permissions remain untested.
