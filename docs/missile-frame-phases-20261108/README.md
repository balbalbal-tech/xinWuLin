# Finite message-phase barrier and later update boundary

Recovered source67b442 calls6e8744 at67b668, then later calls6e7f4e at67b698.
6e8744 iterates world slots ascending and calls6dced2 for each. Each6dced2 drains its
current queue until empty. This does NOT mean draining every queue to a global fixed
point: a later world may append to an already-drained earlier world.

`MissileFramePhases` is a NEW finite cooperative control owner connected to the
actual held queues and missile release owners. It preserves the current world cursor
across calls. Each `AdvanceMessages` consumes at most one message, allowing bounded
work without an initial-length snapshot or a budget that silently finishes the phase.
Messages appended to the current queue during dispatch remain eligible in this phase.
Messages appended to an earlier drained world are left pending. Only after every
world's queue has been observed empty does the owner expose the update boundary.

`RunObservedUpdate` invokes one explicit callback at that later boundary. It is NOT
an implementation of6e7f4e, world/region traversal or missile motion. Actual callback
code and all earlier main-loop/pre-update work remain caller responsibilities. Its
enqueues are not consumed by this frame owner afterward. A subsequent frame owner
starts the next message phase using the same held queues and object pools.

Bindings are a cloned, fixed ordered array of distinct queues, a NEW finite-world
assumption rather than a live global registry. Pool association is supplied explicitly.
The test uses synthetic world identities; no world ownership certification is added.
Unsupported consumed commands or incomplete release paths stop at Blocked. The
message is not replayed, remaining queued work is not dispatched and update is not
claimed. Exceptions are fail-stop Faulted. Reentrant advancement is rejected.
There is no reset/resume of a blocked consumed operation, wall-clock scheduler,
frame-number production, automatic retry, per-object visit deduplication or global
infinite drain. Native6dced2 has no such cooperative yield/unsupported-stop contract;
these NEW boundaries make the incomplete execution domain explicit.

708 checks passed over64 two-world executions: same-queue append is consumed before
moving on; cross-world backward append waits; all initial message releases precede
update; update enqueue waits until the next frame; completed owner cannot consume
again; unknown commands block after consumption; throwing update faults. Actual held
pools lose only the released IDs in each phase. Standalone build zero warnings/errors.
Queue/main-loop source pins freshly verified:4 functions1377 bytes, whole derived
SHA/FDE ranges. See ../missile-world-message-slice-20261108/source/SOURCE_PINS.json
and repository docs/reverse/gs-ai/phase1/evidence/67b442.asm. No original binary run.

This is a finite lifecycle-order composition, not game runtime integration. Frozen
entrypoints and existing runtime loops are unchanged; no full Client build attempted.
