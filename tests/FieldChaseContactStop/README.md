# NEW field chase contact spacing

The actual explicitly enabled map-scoped V4 controller currently spends its entire movement step toward the player's point even when only a short distance remains to attack contact range. This candidate caps a direct navigable chase step at the gap to contact, rather than walking into the player's center. Existing in-contact behavior, path validation, combat gates and authority remain unchanged.

This is a NEW temporary gameplay rule, not recovered original GS AI. No experimental mode becomes default. No protocol, persistence authority, damage, healing, cooldown or windup timing changes. Returning movement keeps its full budget. A blocked direct segment keeps the full authoritative path budget so the actor can walk around a wall even when Euclidean distance is already within contact range.

Numeric choice: the stopping radius is Range minus min(0.000001 world units, Range/2). This tiny NEW inward allowance avoids a floating-point stop outside the exact existing <=Range attack gate. Already-in-range actors do not move. The existing finite positive range/speed and finite owner checks remain in force; the helper is not a replacement admission layer.

## Scope and fixtures

Compile 20 complete existing production sources, swapping only the complete controller candidate for the candidate build, plus 3 test files. Retained 86 DLLs provide unchanged external dependencies; Closure.cs validates configured controller/health/policy/catalog types do not leak from old Host assembly. The test executes real controller, Core, journal, store and catalog navigation algorithm. Outer owner/time and deliberately synthetic mesh data are fixtures. Registry and policy binding use the actual map9 registry. The fixture mesh reuses required map identity metadata solely to satisfy the test catalog schema, and is NOT source/original navigation evidence.

First build runs the old controller against the near-contact example and expects/records the old overlap as baseline behavior, not a pass for the enhancement. The separately retained candidate build uses the same example then boundary/clock/speed/moving-owner/death-return/obstructed-route cases, tiny-radius arithmetic and existing invalid-input rejection. No old target reruns. No TCP, full Host/client, native scene or default launcher acceptance claimed.

Preparation <=384 KiB. Total target <=16 MiB, timeout120s, group/process RSS1024/768MiB, disk preflight2415919104B/stop2281701376B, original shared runtime lock and guard. Both builds and all journals remain under that single total budget. No test running until parent grants window. Production is not modified.
