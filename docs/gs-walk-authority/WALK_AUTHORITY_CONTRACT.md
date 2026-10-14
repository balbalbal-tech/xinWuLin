# Finite accepted-command-boundary movement authority

This slice connects the existing dispatcher to the pure 5bbd96 step planner and applies its validated ordered writes to the **same WalkState.Data root** and **one privately owned region backing**. It is a NEW managed host adapter around recovered GS semantics, not an original class, native-memory adapter, restored heartbeat, actor admission, mobile world, full walking game, timer, or multi-root/multi-region simulation. No original GS binary is executed or emulated.

## Entry and ownership

The host supplies an actual `AcceptedCoreFrame` and an attestation that the held root reached its command boundary. Upstream traversal owns the NPC stamp and whether the boundary is valid. This module never invents a frame/ticker/stamp or invokes another CoreBreathe. This lower-level adapter does not independently deduplicate accepted frames; upstream traversal must enforce recovered NPC frame-stamp rules before each call. Tests of repeated boundary calls verify adapter behavior only, not native reachability. Only a particular continuation ticket is single-use.

`FiniteWalkAuthority(state, worldSeed, rootSeed)` exclusively claims the existing root. A `WalkWorldSeed` is a one-use immutable observation seed, not a borrowed live occupancy instance. Its arrays are defensively copied into one authoritative backing. Pool-slot identity, movement-context identity, occupancy-ownership assertion and trigger cache are owner-held. Identity strings, root/world revisions and seed provenance are host attestations, not authentication of native state or hostile reflection/unsafe code. Reusing a root or the same one-use world seed is refused. Separate seeds are separate managed worlds; string equality is not a global world registry.

`ContinueAndApplyAtCommandBoundary` runs dispatch, preparation and Apply under the FIFO's shared gate. `PrepareAtCommandBoundary` and `Apply` expose the same sequence for review. Public standalone dispatch refuses a claimed root. Queue aliases remain compatible and serialize every operation on the same gate. Successful stores/pops and every explicit cursor reset advance a nonwrapping version; failed full stores, failed empty pops and reads do not.

Each dispatch attempt conservatively advances root revision once, including a committed unsupported prefix. Successful Apply advances it again, even for a no-occupancy-write speed-zero or near-stop plan. World revision advances once only if the transaction contains occupancy writes. Exhaustion is checked before the corresponding transaction; no versions wrap. Queue overflow is checked before a dispatch that could pop, before CurrentCopy. Unknown/unsupported dispatch retains its source prefix. There is no automatic retry or rollback.

## Ordinary fresh far walk

For an owned command2 establishment, the dispatcher reaches its existing post-pop/current/D/reset/mode/EFC prefix before invoking the private resolver. The resolver sees that exact immutable prefix and the post-pop queue version under an active exclusive visit lease. It verifies the same root's pool/context binding and authoritative region snapshot.

The resolver reuses frozen `SourceDirectionMath.Quantize`, its literal component tables and `Recovered_MovementProbe.Probe`; it does not invoke the step planner. Establishment uses component × **10** at 5b698e. A clear source query0 yields resolver return1, resets only context Word14 and preserves Word10/18/1C. Direction is stored unconditionally at 5b699f through 6005ae before action install/refresh. The source caller ignores the numeric return; the typed seam does not turn return0 or a negative value into a failure boolean. This first owned implementation only produces the verified clear return1. Unknown, nonzero obstacle or nonlocal probe is explicitly unsupported before resolver-derived writes, retaining the prior dispatch prefix.

Near establishment keeps its existing no-terrain context reset and preserved direction. The owned trace additionally records the unconditional same-value direction store. The default/null-resolver standalone path retains its existing far UnsupportedDirectionResolver behavior. Source-speed failure and backlog discard do not invoke the resolver.

The primary acceptance fixture starts idle at native (31,64), enqueues exactly one target (100,64) command2 with speed2, establishes direction48/action1 through probe10, then reaches the real ActionStep boundary. The notification trace captures the **pre-step** position. The ensuing plan and Apply produce native x33 (cell1, offset1024), occupancy [0,2] 1→0 and [1,2] 0→1. This is actual same-authority mutation, not a CanApply proof or copied FinalRoot. Independent test output is the acceptance evidence; this description is not itself a test result.

## Tickets, fences and writes

Only private owner-issued `WalkApplyTicket` objects are applicable; there is no Apply(StepPlan) overload. The authority retains exact ticket, plan, dispatch-visit, boundary-root and world-snapshot references separately. It compares root revision, world revision, queue version, queue head/count/logical words, every Known root field, all command words, attributes by keys/values, trigger cache, supplemental observations, world metadata and all five planes. Equivalent public records or forged identity strings are not authorization. A prior preparation is superseded even if the next preparation becomes unsupported. Foreign, consumed, superseded, stale or invalid work adds no root/world/FIFO/cache mutation.

Ordered effects form a closed typed hierarchy: source root fields, exact bounded occupancy bytes, trigger-cache writes and explicitly NEW derived BaseX/BaseY projections. Read observations never become writes; native C/D/S/FIFO are untouched by Apply. The planner emits effects where it computes source writes. Its public expected/final roots and traces defensively freeze attribute dictionaries.

Before the first authoritative write, dry validation checks allowed fields/PCs, source ordering, every before value, finite normalization, selected direction components, saturation/skip occupancy behavior, terminal status and complete final root/cache/world. It preallocates all intermediate root records and reserves revisions. Commit then assigns those already-validated field-state records, bounded bytes and cache values in order. No probes, direction selection, source occupancy replay, user callbacks, I/O, observer callbacks or recoverable allocation occur inside that loop. Public snapshot readers cannot see an offset-only intermediate state. Catastrophic runtime/process failure is outside managed atomicity claims.

A supported near return0 after earlier successful substeps retains their entire root/occupancy/cache prefix and then applies stop counters and the idle pair. It does not invoke idle or run another tick. `StoppedSourceFailure` remains reserved and unsupported. A later unsupported probe, trigger or cross-region tail discards **all planned step writes**, while keeping the already committed dispatcher prefix. That discard is NEW managed safety policy, not native rollback; inverse occupancy is not used because saturation is noninvertible.

## Frozen source boundaries

- Source speed selection/substeps, direction math, movement probe and occupancy kernels retain their prior semantics and existing baseline tests.
- Actual source PCs and assembly hashes remain documented in `docs/gs-walk-step`, `docs/gs-walk-dispatch` and existing occupancy/probe evidence. This adapter does not introduce alternate tables or a reverse WalkDispatch→WalkStep dependency.
- Existing idle counter >180 remains unsupported. No regeneration, passive-stat substitution or arbitrary cap is added here.
- No terrain import/update API, arbitrary root setter, public mutation delegate, foreign callback execution, player admission, wire changes, region traversal, mobile protocol or multi-root sharing is added.
- Running test totals and source-binding hashes must be recorded from independent gated validation, without weakening or replacing baseline assertions.
