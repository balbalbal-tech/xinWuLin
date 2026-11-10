# Reached single-visit missile dispatch tail

## Scope and source factoring

This implements only the already-reached e23a5f..e23b16 dispatch/tail inside e236ae. It does not execute or grant the preceding real pool, NPC, UID, world, template or target admission. The linked NPC argument is the caller's earlier captured locald8 observation, not a new lookup or a live Host capability.

The phase8C is sampled exactly once. Phase1 reuses actual `MissileExpiryDispatch`; if the source movement/collision middle remains required, the result is explicitly `PhaseOneContinuationRequired`, with no fabricated tail. Phase0/2 similarly stop as unsupported. Phase3 reuses the identical ordered world-message request already executable in `MissileRetirementDispatch(force1)`, rather than implementing e2769a twice. This managed factoring does not claim the original e236ae called e275c4 at that instruction.

After a completed phase body, and for the source's default signed phase values, current position is obtained from5d7ab4. A nonnull captured NPC receives6401f0 with those coordinates and two zero arguments. Then age88 is freshly read and incremented with32-bit wrapping. A callback's phase mutation cannot dispatch another phase in the same visit; a callback's age mutation is observed by the final read. Exceptions leave earlier effects in place and do not synthesize the remaining tail.

Original sources remain full retained e236ae(1144bytes) and e2769a(88bytes), pinned in `docs/feature-gaps/missile-retirement-phase-20261108/SOURCE_PINS.json`. The prior whole-checkout duplicate review is recorded in `missile-single-visit-next-plan.md`. This is an executable reached-body composition of known source, not newly discovered AI or complete Update/physical release recovery.

## Validation status

First guarded run completed on 2026-11-09: 61 checks passed, zero build warnings/errors, exit0 and no bounded failure. The new fixture source-links14 actual components, including the unchanged451/135-tested expiry/retirement/world-queue files. It does not modify or rerun those old suites. Memory, effect, skill, position and linked-update observations are explicit fixture adapters; the actual expiry, successor, retirement and managed intrusive queue implementations are reused.

Executed cases include phase1→3 without same-visit enqueue; a later phase3 visit's real queue message; unsupported paths not executing tail; default phase behavior; position/linked ordering and exact arguments; fresh age after callback mutation and int overflow; existing stage1/stage2 completion before tail; and partial effects retained across successor, queue, position or linked-update exceptions. These do not prove a real e236ae admission prefix, actual movement/damage, Host or physical release.

This target requires its own coordinated original-guard run. It must not lower preflight, loosen RSS/output limits or retry a frozen scene.

The unchanged original guard used120s, group1024MiB/process768MiB, preflight2415919104B and stop2281701376B, with this target additionally limited to2MiB. Actual elapsed2.76s, peak group307688KiB/process162956KiB, final target458752B. Evidence: `tests/MissileReachedVisitTail/first.log.result.json`, `first.disk.json`, and `post-run-source-sha256.txt`. Original assembly pins and the three451/135 dependency hashes were checked before execution; post-run hashes still match. The exclusive runtime lock was released. No live owner, full client, frozen scene or physical-release test was run.
