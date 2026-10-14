# Finite idle callback continuation candidate

NEW managed implementation of pinned 5bc85e plus the no-external-effect portion of writer60abe0 and helper5cdd8a. The copied contract and EVIDENCE.json pin the source ELF and six byte ranges. This component never executes/loads/emulates GS.

## API and host handshake

`FiniteIdleContinuation.PlanAt5bc85e(WalkInitialState)` creates an immutable `IdlePlan`. `Expected` is a defensive observation copy; `Effects` is a closed ordered list. No public API changes a root, creates a frame, invokes a callback, or proves actor/frame admission. `Regenerated` identifies the full restore/decay/reset path; unsupported plans carry PC/reason and ZERO effects.

`IdleCommitPreparation.TryPrepare(IdlePlan, WalkInitialState, out IReadOnlyList<IdlePreparedCommit>)` is assembly-internal and allocation-only. It validates exact source-root observations, re-evaluates the finite effects, checks every before/after/mode/argument/PC, allocates intermediate immutable dictionaries/root records, and puts reset last. Existing actor authority must hold its owner gate, prove this action callback was reached exactly once in an accepted dispatch visit, validate ownership/revision/frame, then apply these prepared records to the SAME WalkState.Data. This helper is not an independent owner or current attributes store. Persistence/held-root APIs must read that same dictionary. If the canonical WalkInitialState gains new scalar fields, include them in IdleCommitPreparation.SameRoot before merging; the authority revision fence remains mandatory. A stale/replayed or foreign plan must not bypass the owner's existing frame/revision controls.

Integration is coordinated with the command-prefix owner. Its earlier prefix checkpoint intentionally still stops above180; this candidate must be included in a later explicit same-owner integration checkpoint before claiming live finite idle continuation. No existing shared files were edited here.

## Exact behavior and NEW restrictions

- Signed counter<=180 increments only, including negative counter values. 180->181 is not healing. counter>180 runs HP then MP then A3 then A4 then reset0. Starting0 regenerates at callback182 and364, independent of elapsed time/global-frame modulus.
- Signed16 field14cc uses >50 then cap100. Low32 nominal*(100-q) wraps before signed division100; only zero becomes1. HP and MP gates independently skip BOTH their restore and clamp.
- Effect granularity is one logical 60abe0 writer invocation. The saturating primitive may make an internal wrapped store followed by saturation correction; this candidate does not expose those intra-primitive stores. No admitted external observer/callback can run between them. This is not a machine-store trace.
- Attribute writes preserve add then clamp as distinct ordered proposals, even when final HP/MP is predictable. Saturating-add uses signed32 bounds. Same-value decay assignments remain real writes.
- HP requires known positive HP and maxHP>=1, nonnegative requested delta after arithmetic, known zero A188/A189, known A117/A118 (positive values supported). This excludes unresolved writer observer/damage/resurrection paths. Whole-callback preflight may reject before the native source would encounter the missing field; this is declared NEW admission, never a native rejection.
- MP accepts the full signed int32 domain because slot15 has no special writer side effects. Negative deltas remain negative, signed max comparisons and negative maxima are preserved. The source arithmetic and saturation are unchanged.
- A3/A4 must be known0..11999; each decays by50 to0 and remains in signed quotient0 under /12000 forever unless another writer changes it. 12000 explicitly identifies the unresolved60731c boundary; 12050 is refused as outside NEW permanently closed domain even though that single decay would not change quotient. Missing values never default0.
- Before counter>180, no restoration fields are required. With a blocked HP/MP gate, its other attributes are not required. Unknown field14cc/decay remains unsupported on regeneration visits.
- All unsupported cases produce no callback writes. If the dispatcher already committed command-prefix effects, those remain its explicit prefix; the idle planner never rolls them back. No partial callback retry is exposed.

This does not close earlier/later heartbeat operations, external callbacks, broad recalculation, or 1228 cadence. It does not claim mobile packet emission, durable save, server load or network playability.

## Validation status

No SDK invoked by implementation owner. Parent coordinates one unique SDK gate and independent tests. Pure plan source inspection and evidence hash checks are not implementation execution tests.
