# Frozen source oracle format

This oracle was written from the 20 published instructions at 0x4dc7a0..0x4dc7f8 before the new tail production implementation was read or written. Original GS was not run/emulated, and no SDK was used. Python runs here are source arithmetic projections and fixture integrity checks, not original-program execution or production validation.

## Files and separation

- INPUTS.json: standalone executable input only, schema player-checker-tail-v1.
- EXPECTED.json: standalone comparator input only; never pass to the actual executable.
- COMPOSITION_INPUTS.json: six input-only wrapper cases over unchanged selected old checker fixtures.
- COMPOSITION_EXPECTED.json: independently calculated source projection, consumed after actual execution.
- build_oracle.py: independent 20-instruction tail projection and normal-value crosschecks.
- build_composition_oracle.py: the same source-tail sequence around the already-pinned old source-only checker model. It does not import new production.
- COMPOSITION_SOURCE_DEPENDENCIES.json: old source-only model/input identities and 71-file .py/.json oracle-root closure.

All uint32 values are JSON integers 0..4294967295. Signed comparisons are explicit two's-complement projections. Opaque addresses use lowercase 0x plus 16 hex digits. Full checker snapshots are exactly 896 lowercase hex digits (448 bytes). Dictionary key order is irrelevant; array order and every value are material.

## Standalone input

Root is {schema,cases}. Each case contains id, category, playerAddress, initialCounter, initialLink, checkerBytesHex, visits. Initial state is supplied once and persists across visits. A visit may contain readTape (uint32 array), faultAtBoundary (zero-based attempted boundary), or checkerEffect with counter/link overrides, ordered byteWrites [{offset,value}], and throws boolean. Missing options mean no instrumentation.

readTape substitutes successive successful countdown reads; it never mutates raw memory. It is a prefix: after it is exhausted the actual harness falls back to live memory. Unused tape is permitted in a mutant actual, and readTapeConsumed reports only replacement entries actually consumed. The healthy expected consumes every supplied tape entry. This prevents mutant harness infrastructure errors from masquerading as behavioral kills.

faultAtBoundary throws FIXTURE_BEFORE_EFFECT before the selected read result, write commit, or checker entry. A reached write event still includes the requested value. A failed read event has no value. No tape entry is consumed by a failed read. Exception-prefix cases are NEW managed fault probes, not native CPU/C++ fault equivalence.

checkerEffect is explicit test instrumentation. After checker entry it applies counter, link, then ordered checker byte writes, and optionally throws FIXTURE_CHECKER_AFTER_EFFECT. These effects must remain committed if the callback throws. The normal standalone checker callback is an explicit recording boundary with no effect, not a claim that real 0x52f74e is empty. Real component execution is a separate suite.

## Standalone output

Root matches {schema,cases}. Each result is {id,category,visits,after}. Every visit has:

- visitIndex
- events, ordered attempted raw/call boundaries
- continuation: 0x4dcea0 (skip), 0x4dc7f8 (normal checker return), or null on an exception
- error: null, FIXTURE_BEFORE_EFFECT, or FIXTURE_CHECKER_AFTER_EFFECT
- checkerCalls: entries actually reached (before-effect call fault counts zero; after-effect callback fault counts one)
- readTapeConsumed: null if no tape, otherwise number of replacement entries consumed
- after: full state {counter,link,checkerBytesHex}

Each event contains event (read32/write32/checker-call), address, boundaryIndex, outcome (returned/threw), and state AFTER the boundary effect or at the throw prefix. Read/write events have width=4; successful reads and all attempted writes have value. Throws include error. checker-call does not have width or value. State is captured at the boundary itself from actual live state, not reconstructed from expected.

Example healthy counter2 event names: read32, read32, write32, read32, checker-call. Counter1 has write32 to link as event4 instead of checker-call. Counter<=0 has read32, checker-call. The new production result enum may use its own NEW names; the test adapter serializes the independently known continuation address.

## Composition input/output

Root schema is player-checker-tail-composition-v1. Each input contains id, category, originalFixtureId, playerAddress, initialCounter, visitCount, baseFixture. baseFixture retains the prior actual Recorder input schema, keeps only its original first tick operation, and adds a previously-unmapped four-byte countdown memory segment. It must initialize exactly once. initialCounter is not reinstalled per visit.

Implement the tail read/write interface explicitly over the SAME dictionary used by checker raw reads. Tail events are separate from old checker events so legacy checker read_index continues to count only checker reads, with nothing omitted from either stream. The checker-call adapter must validate P+0x5cf0 and invoke the existing actual Recovered_CheckerComposition.RunOnce on the same Memory<byte>(448), without reset, copyback or replacement.

Each output case is {id,visits,after}. Each visit contains visitIndex, tailEvents (the same event/state format as standalone), tailContinuation, counterAfter, linkAfter, checkerCalls, checkerReturn (old real enum name or null if skipped), checkerEvents (unchanged old trace schema with full checker/arena/relation state), and after (unchanged old complete State object). Top-level after is that complete State after the final visit. The standalone tail snapshot embedded in tailEvents contains the active checker's 448 bytes; checkerEvents/after additionally cover all checkers, all arena bytes, and complete shared relation state.

Six frozen compositions cover:

1. counter1 skips slot8 with pending3, preserving all checker/arena/relation state.
2. counter2 calls real checker with negative link, yielding NegativeLink.
3. counter2 calls real checker whose NPC lookup returns null, yielding MissingNpc.
4. counter2 enters real empty slot8, advances to9 and drains existing pending3 via real routing/encoder.
5. counter2 enters original nonempty slot0, exercising genuine caller/encoder and full state.
6. One persistent case receives four explicit entries from counter3. Counts become2,1,0,0; checker calls are1,1,0,1. The third visit writes the shared link=-1, and the fourth checker must see it and return NegativeLink. This fourth entry is a deliberate supplied-entry probe, not a claim that the whole Player update would reach the tail again.

The source model generates expected data independently of actual assemblies. Type/PE ownership and actual call-target evidence are additionally required: a fake callback reproducing expected output is not a pass. Preserve original checker assemblies/types and old fixture files unchanged.

## Boundaries and unclaimed domains

The entry means source control has already reached 0x4dc7a0. Earlier Player gates/business calls are external prerequisites. No Player loop, clock/time unit, disconnection lifecycle, network timeout meaning, per-frame deduplication, reentrancy, dynamic membership, Host/NEW32/36, sockets/client delivery, relation-expiry clock binding, or GS-to-jian2Code bridge is implemented or proven.

read tapes, callback effects and fault prefixes are classified separately from the stable, serialized normal boundary domain. Checked address arithmetic, argument guards, unmapped managed storage, and production-specific enum names are NEW boundaries; no source-derived expected fixture asserts native behavior for invalid pointers.

The implementation's proposed NEW null-argument and overflow guards may be tested separately, with explicit NEW labels. They are not included as source-derived oracle cases or native equivalence claims.

## Designated mutation assertions

1. unsigned initial comparison: normal INT_MIN/minus-one cases.
2. collapsed second read: tape_fresh_second_increase or tape_fresh_second_to_one.
3. collapsed third read: tape_third_nonzero_after_zero_store and tape_third_zero_after_nonzero_store.
4. decrement nonpositive: any normal zero/negative case.
5. blanket skip while positive: normal counter2.
6. wrong/no/reordered link write or checker-on-zero: normal counter1.
7. wrong checker address or double checker: normal counter0/counter2, exact address and event cardinality.
8. hidden reset/pending clear: counter1 full checker snapshot and composition skip_slot8_pending3.
9. rollback/finally cleanup: checker_effect_throw and each fault_c* prefix case.
10. per-frame/instance deduplication: normal_three_explicit_entries and persistent composition sequence.
11. copied/shadow link storage: persistent composition sequence final NegativeLink read.

Run each real compiled mutant to normal harness completion when possible and kill by its designated comparator mismatch. Compilation/infra errors are not behavioral kills. Input hash gates, missing/empty/truncated fixture rejection and comparator mutation checks are separate infrastructure evidence.
