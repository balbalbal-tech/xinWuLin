# NEW field AI windup impact window

## Production change

The existing NEW monster-windup scheduler permits impact from `Due` through `Due + 250ms`, inclusive. An early poll retains the exact intent; every due attempt consumes it once, even when too late or out of contact. Tick retirement previously repeated the numeric tolerance independently of impact admission.

`NewFieldWindupImpactWindow` now owns that tolerance and both actual controller paths use it. This removes the possibility of future threshold edits leaving admission and expiry inconsistent. Unsigned elapsed arithmetic after signed ordering also avoids overflow even in checked builds. Valid runtime timestamps are still established by the unchanged controller clock; the helper does not authorize an owner, life, identity, contact, damage or intent.

This is a behavior-preserving consolidation of the existing NEW scheduling rule, not a recovered original GS timing rule. Normal runtime impact, expiry, cooldown, interruption/protection, movement, health, configuration defaults and wire contracts are unchanged. Source provenance for the existing rule and gameplay integration remains in `docs/field-windup-hit-interrupt-20261109/README.md`; that earlier evidence was read, not rerun.

## Verification

`tests/FieldWindupImpactWindow` links the actual new production leaf without references to the complete Host. The focused .NET8 Release build succeeded with zero warnings/errors and 68 assertions passed. Cases include early polls, equality, lateness 1/249/250/251ms, current controller clock range, near-Int64-limit timestamps, and full signed-range subtraction in a checked build. Static source assertions verify that both controller call sites use this leaf, early polls retain the intent, due attempts still remove it before eligibility, and current-contact checks remain present.

This is executed temporal-policy coverage plus static controller wiring coverage, not a full Host compilation, live AI/controller lifecycle run, TCP or Main/Godot acceptance. Older controller lifecycle results are not promoted to a new aggregate run.

## Guard and resource evidence

Executed once after exclusive-window coordination, using `recovery-2350/runtime.lock` and the unchanged `inventory-armor-work-20261108/tests/qa/active-click-current/run_bounded.py`. The new owner wrapper is derived from `main-integration-validation-20261109/root-role-menu-test/owner_run.py`, retaining its 2.25GiB preflight, 2.125GiB disk-stop, 120s timeout, 1024MiB group / 768MiB process RSS and 32MiB output/tmp limits. This new target additionally stops at 2MiB total.

Run took 3.01s, peak group291808KiB/process145940KiB, exit0 with no bounded failure. Target total311296B at completion; free disk2432864256B. The wrapper and bounded-run JSON records are retained beside the test. No failed test or old evidence was deleted, no existing guard changed, and no cached failed target or whole-project build was retried.
