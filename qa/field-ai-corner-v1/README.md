# NEW V4 AI corner-safe path progress

Controlled counterexample: an admitted L-shaped route `(0,0)->(1,0)->(1,1)` is valid segment by segment. Old TryMove consumes budget 2 across both legs, then rejects its start-to-end diagonal because that chord crosses an obstacle. It leaves the actor at `(0,0)`, so the same route/budget can repeatedly block chasing or returning. This was reproduced with the actual old TryMove body and synthetic navigation, NOT on a specific game map or live server.

The new helper spends budget along the same authoritative route, checking each candidate against the existing navigation segment predicate from the tick's starting point. If the next segment would cut a corner, it keeps the last directly reachable waypoint instead of rejecting all progress. The next tick asks for a fresh authoritative route. Straight multi-waypoint paths retain their movement budget. Unspent corner budget is discarded, not accumulated. This is a NEW conservative corner-speed behavior, not recovered original AI timing.

Complete-route count, finiteness, segment, endpoint, length and spawn-leash validation still happen BEFORE movement. The original final ContainsSegment check and pose revision bump remain. A blocked first segment still fails. Source spawn identity, aggro, damage, permit/cooldown, death/respawn, authentication, network and save semantics are unchanged. Existing profile stays opt-in; no new admission flag or enabled default.

## Fresh pure checks
Direct csc compile exit 0, no diagnostics; 8 checks pass: exact baseline L failure/no movement; new safe corner progress; following tick reaches destination; straight budget 1.5 remains 1.5; zero points/zero and exact budgets; partial corner fallback/blocked first segment; whole-route leash checked before progress; invalid budget rejection.

BeforeMover is the prior production method body with only `private` changed to `internal` inside an explicit facade wrapper. AfterMover in the recorded run is extracted the same way from candidate source; the portable runner extracts it from the checkout. Actual new helper is compiled unchanged. Navigation/Slot/Bump are synthetic outer facades. Full controller/Host/Client, Core, Auth/Store, real map/navigation assets, native UI and live network were NOT executed. The test is not proof of end-to-end AI or original-GS equivalence.

Reproduce with `python3 qa/field-ai-corner-v1/run.py --dotnet-root /path/to/dotnet` (SDK8.0.428, reference/runtime8.0.34; direct csc /noconfig, 512MiB GC, 20s compile+10s run, no restore/network). Portable runner was prepared after the recorded run and syntax checked but not itself executed. VERIFICATION pins source/extracted method bytes and run timestamps.
