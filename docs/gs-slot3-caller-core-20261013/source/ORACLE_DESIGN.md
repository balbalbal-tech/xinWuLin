# Slot3 independent oracle design

## Status and provenance

This is a source-derived design frozen before any slot3 production caller is written. It is not an ELF execution, instruction emulator, or report of production success. Use the complete original caller/helper/read-boundary bytes in EVIDENCE.json, not candidate implementation order/maps. WIDTH_GOLDENS.json gives 65 independently specified width vectors. SCENARIO_PLAN.json supplies a machine-readable test plan, not candidate-produced expected outputs.

The implemented oracle_model.py is an independent byte-oriented specification. Its1713 single-call and74 linked two-call cases were frozen before reading production. It observes the selected NEW raw-read abstraction and full states, not hidden native operations. Future candidate tests use these frozen inputs/expectations. Do not print fixture labels as an alleged actual trace, import candidate maps into expected-output generation, or declare byte equality sufficient to establish read order.

## Observation boundary

Represent checker as a patterned 0x1c0-byte buffer with cache overlay WORD e4,e6,e8,ea,ec,ee,f0,f2 and signed-byte count1bc in normal0..5. Five physical pair slots start1a8, four bytes each: type WORD then value WORD. Include slot, owner pointer, unrelated caches, gaps and all inactive pair tail bytes in final equality.

Required observations, in order:

- No callback for NPC null; null is a test precondition.
- Read raw NPC flags32; mask200. If outer set, a second flags32 read inside resolver; do not coalesce them.
- If inner set: NPC ownerIndex32, global poolPointer64; signed negative index skips all pool fields, but the global pointer was already loaded.
- Nonnegative index: signed poolCount32 at+8; index<count allows poolArrayPointer64 at+0 then poolEntry64(index). No owner fields are read regardless of null/live entry.
- Per stage the source-static sequence is checkerCache16(offset), source read, and on mismatch a second source read then append53284a. In actual observable_reads ONLY the source port invocations appear. Cache loads/helper calls are not synthesized as actual callbacks. Cache-before-source ordering is tested with separately tagged mutation probes.
- Source-static exact append writes: cache16, pairType16, pairValue16, count8. The fixture observes byte state at source callbacks and after caller return, not each internal store. Reuse the independently closed helper and separately review its source/IL identity. Native helper rereads count at each index computation; do not claim new concurrency safety.
- Full checker bytes after every visit and actual raw-read port trace. Helper result and caller completion/stop labels are oracle-only diagnostics unless a separately justified actual observer exists; no original caller bool is recovered.

For stages1/3/6/7/8, comparison is raw32(signextend16(cache)) == sourceRaw32, and second raw32 is passed unchanged. For stages2/4/5, comparison is cache16 == source16, and second WORD is signextended to the helper raw32. A helper argument0xffff8000 versus0x00008000 must be distinguished by source/IL review and a static negative mutation test. Both produce identical low16 bytes and the reused helper exposes no callback, so raw-read fixtures alone cannot distinguish them.

Queues fail on unexpected, omitted, extra or reordered reads. Deliberately unused reread entries should be marked as such, not consumed. Mutation from a callback is a sequencing test injection only; it does not establish source production reentrancy/concurrency semantics.

## Deterministic case families

1. Null NPC × all counts0..5: zero reads/helper calls, byte-identical state.
2. Outer flag0 and nonzero-without200: no resolver reads, all eight stages.
3. Outer200, inner0: exactly two flag reads then stages, no index/global/pool reads.
4. Outer/inner200, index=-1 andINT_MIN: index and global pointer read, no pool fields, then stages.
5. Index0/count1 with null and live entry: same subsequent stage trace/state for same inputs; array and entry read required, owner fields forbidden.
6. Invalid nonnegative index equal/greater than count, count0, and negative count: no array/entry reads. Signed comparisons matter.
7. All stages equal × counts0..5: eight source reads, no reread/helper, no writes. Capacity5 is not an early return.
8. Only stagek dirty × k1..8 × count0..5: earlier stages read once, dirty stage twice even on failure; later stages only after helper success. Every stage capacity4 succeeds;5 refuses without writes.
9. Every subset of dirty stages (256 masks) × count0..5: compute ordered single-pair successes and the first dirty refused stage. Remaining equal stages after the last accepted write atcount5 still execute until a dirty is reached. Atcount0/all dirty, first five append, sixth rereads then refuses, seventh/eighth unread.
10. For every stage: first source differs, second returns to old represented cache; helper still called and appends second value if space. No second equality test.
11. For every stage: first equal and unused second differs; no second read/helper.
12. Distinct first/second values with high-bit transitions: cache/wire based on second, not first. Include values that produce same low16 but different helper raw32.
13. Source-read injection changes checker cache after its load: comparison uses earlier cache value. Do not reread cache after source. Run only as explicit artificial ordering test.
14. Source callback captures all checker bytes during its second read: helper has not yet written anything. At helper failure all prior successful state remains and no later callback is allowed.
15. Last stage both success and reject end at the same epilogue; do not expose stale AL as success.
16. Reset-induced zero cache/source0 case: no forced resend. Reset writes only specified cache words; pending/drain belongs elsewhere.

## Width and address coverage

Use all65 WIDTH_GOLDENS vectors. For each stage with raw32 source, repeat the visit after the harness externally drains only count (leaving caches untouched). Noncanonical sign-extension values00008000,0000ffff,00010000,00011234,80000000 keep differing; canonical00007fff,ffff8000,ffffffff converge. Do not fix the original persistence by storing a32-bit cache.

For word-source stages2/4/5, all 65536 possible WORD values can be tested exhaustively: after success and an external drain, stable values converge, including8000/ffff. The second helper argument must be signextended. Treating the first WORD source as signed32 is harmless only if cache is equivalently signextended; the observable source width remains16 and compare branch must match raw16 equality.

Test source byte adjacency: set NPC+1818/1820/1822 low words equal while surrounding two bytes differ and change between reads. Assert exactly2-byte reads, not4-byte reads followed by a mask. For1820/1822, use distinct words in both stages and track their separate order. Backing-array snapshots must not silently read these later fields early.

Test checker sentinels around every cache word. All success writes are2 bytes, never4; e4 cannot overwritee6 and so forth. Each helper produces one pair with the exact selector as type, no split-high partner and no reserved34..38 selector.

## Multi-visit cases

- All eight dirty, count0, canonical stable nonzero values: visit1 appends stages1..5 and rejects6; harness drain; visit2 compares1..5 equal and appends6..8. No internal resume index or slot advance.
- Stage1..5 stable noncanonical raw32 cannot all be set because2/4/5 are16-bit; choose raw32 stages1/3 with perpetual values plus canonical remaining stages to verify repeated early traffic and resulting later reachability. Never generalize a uniform32-bit rule over all eight.
- First dirty refused atcount5 preserves its old cache; after external drain, next visit restarts atstage1 and retries according to new sequential source values.
- Success fills5, all following equal: still read all following fields. Mutation to one following source on the next visit can change where failure occurs, but no saved cursor is allowed.

## Required negative mutations for future implementation testing

At minimum the frozen fixture set must kill each of:

- One source read/snapshot instead of two after mismatch (for direct and getter stages separately).
- Recompare second value and skip append if it returned to old cache.
- Capacity precheck before flag/owner/stage reads or before dirty reread.
- Continue after helper0, rollback previous success, auto-drain, or preserve a failed-stage cursor.
- Drop owner prelude, merge outer/innerflag, or require nonnull owner to process stages.
- Uniform signed16/source32 comparison applied to word-source stages.
- Uniform low16 comparison applied to raw32-source stages.
- Zeroextend second WORD helper argument instead of signextend.
- DWORD load instead of WORD source load; DWORD store instead of WORD cache store.
- Cache read after source instead of before source.
- Change selector/order, use split-high helper, or infer callerbool.

## Exclusions and pass criteria

Normal serialized inputs only. Negative raw count, invalid pointers, managed cancellation/exceptions and NEW guards need separate tests marked as engineering additions. Do not execute the original GS binary or bind the production Host to evaluate this oracle. Do not touch frozen NEW32/36.

A future pass needs: source evidence verifier PASS; frozen oracle input/output manifest; candidate hashes; actual raw-read callback/state comparisons; separate static source/IL review of cache/helper internals; full448-byte state comparisons; repeat-visit cases; negative mutation tests. This readiness design alone establishes neither those test passes nor business producer/Host/network integration.
