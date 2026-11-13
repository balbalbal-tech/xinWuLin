# Explorer Stop receipt: controlled regression evidence

The production change is one success message in `New_ConfiguredWorldMain.Stop.cs`:

> 服务器已确认本次停止步行请求

It confirms the completed request without claiming that a later move remains stopped or that a newer portal intention was cancelled. No branch, eligibility, state transition, cancellation, request, send, retry or timeout changes.

## Preserved run

On 2026-11-13 the original isolated baseline compile/run and candidate compile/run each exited 0. Each run emitted one JSON document containing six groups and nineteen snapshots. The exact comparator found ten changed `Status` cells and no other field differences. Compiler output and all stderr were empty. The original runner reported all four process groups closed. `RECORDED.json` records the original artifact identities without distributing the SDK, DLLs or PDBs.

Groups: no newer intent; newer ground move; newer distant B; B superseded by C; rejected stop followed by State; unrelated request ID ignored before the matching receipt. The baseline already preserves later queued moves. The defect was the older acknowledgement's misleading status, not a queue-control failure.

## Exact scope

The fixture retains complete real RequestExplorerStop, AcceptExplorerStop, SelectPortal, Move and FlushMove methods, plus the exact complete position-validation contract class and DTOs. AcceptPosition is **not** complete: only its command-clear, position assignment and FlushMove closure runs with supplied ready/map/hero conditions. UI, tuple retirement, refresh, contact and transport are explicit controlled dependencies. B/C are supplied distant; TickPortalTravel is not executed.

The exact official Host Stop branch is bound in SOURCE-BINDINGS. The fixture supplies StopResult then State in that documented order; it does not execute the Host or a socket. There is no Main, Godot, real Button, visual-layout, health admission, production Shared assembly, loaded-MVID or whole-client runtime claim.

The historical fixture uses fixed 65ea64fa Main. A later local combined source has the known extra SelectPortal queue predicate. The optional source validator recognizes that precise relation and labels it separately; this is not a rerun of the combined application or its changed indirect dependencies.

## Read-only checks

```sh
python3 -B tests/ExplorerStopReceiptChecks/validate_recorded.py --self-test
python3 -B tests/ExplorerStopReceiptChecks/compare_runs.py --self-test
python3 -B tests/ExplorerStopReceiptChecks/recipe_selftest.py
```

For a repository containing the candidate Stop file, optionally add `--repo .` to validate_recorded.py. It checks the exact Stop literal-only candidate, five method bodies, command-clear/FlushMove fragments and Host Stop branch. It accepts only the historical selector or its separately known single queue guard, without treating the latter as runtime coverage.

## Portable offline preparation

Use an installed .NET SDK 8.0.428 with runtime/reference pack 8.0.34:

```sh
python3 -B tests/ExplorerStopReceiptChecks/reproduce.py --sdk-root "$SDK_ROOT" --output "$NEW_EMPTY_PATH" --prepare
```

The output contains quoted RSPs, explicit isolated environment, four argv records and RECIPE.txt. The generator has no `--run`, process API, timeout enforcement or cleanup supervision. Inspect the recipe and use a suitable supervised execution environment. Stop after any failure; do not interpret planned 30/15/30/15-second stages and 120-second whole budget as enforced by this generator. The original run used a separately reviewed runner; the portable recipe was only prepared and statically compared, not executed.

Compare any newly produced logs with compare_runs.py. A future run is distinct evidence, not a replacement for the preserved original files.
