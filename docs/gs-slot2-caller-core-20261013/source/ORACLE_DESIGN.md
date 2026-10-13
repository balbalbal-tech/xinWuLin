# Slot2 source-independent test oracle design

## Scope and independence

This design is frozen from source bytes and the previously closed helper/init contracts, before reading any slot2 production caller. It is not an instruction emulator, an execution of the ELF, or a report that production tests have passed. No SDK is required to inspect this design. `oracle/source_scenarios.json` supplies223 source-derived synthetic fixtures, and `oracle/linked_scenarios.json` supplies16 continuous two-call sequences; neither contains candidate-generated expected output.

A future oracle should use a separately authored byte-oriented state transition specification, not import production code, its type map, loop order or fixture output. It must observe actual callbacks, actual helper calls and actual memory writes. Do not copy fixture labels into an alleged actual trace. Freeze expected input queues and assertions before running the implementation.

## Raw observation boundary

The source reads are sequential, not an atomic eight-field snapshot. Recommended trace events:

- NPC presence (test condition; null entails no actual source callback).
- `npc.flags32`: outer once, inner again only if outer bit0x200 set. Preserve both full raw return values before masking.
- `npc.ownerIndex32`, `global.poolPointer64`: only after inner bit0x200 set, in that order. Loading the GOT address is constant/relocation evidence; production adaptation may represent it within the global pool-pointer boundary, but cannot turn the pool into a pre-read immutable snapshot.
- `pool.count32`: only if signed ownerIndex>=0. Even a negative index has already caused the global pool-pointer load.
- `pool.entryArrayPointer64`, `pool.entry64(index)`: only after signed index<count; both may be observed independently. The returned owner is not subsequently read by slot2.
- `checker.cache32(offset)` followed by `npc.attr32(index)` for the comparison. On mismatch another `npc.attr32(index)` occurs before append helper invocation. Cache loads are prior to the comparison getter.
- `append532334(selector, raw32, incomingCount)`: observe real helper result and writes; source branches on zero, while the real closed helper returns0/1.
- Each checker write with offset, width and bits, plus the complete 448-byte final checker buffer. This checks intermediate dual-pair write order, which final bytes alone cannot prove.

Queues should fail on any unexpected, reordered, extra or omitted required read. Mark any deliberately unused second getter value as an unread sentinel rather than insisting that all supplied values must be consumed. Dynamic values and callbacks mutating a checker are test injections for sequencing, not claims that production supports concurrent mutation.

## Checker representation and invariants

- Use a 448-byte (`0x1c0`) patterned initial checker, with explicit slot, owner-pointer, eight DWORD cache and signed BYTE count overlays. Keep all five physical pairs patterned, including inactive tail entries.
- Eight cache offsets are `c4,c8,cc,d0,d4,d8,dc,e0`; append type at `1a8+4*n`, value at `1aa+4*n`; count at `1bc`.
- Normal count is0..5. Double-pair selectors11/15/25/27/29/2b accept0..2; scalar18/19 accept0..4. Rejection changes no checker bytes.
- A dual success writes highpair, count+1, cache32, lowpair, count+1; a scalar writes cache32, lowpair, count+1.
- Preserve slot, checker owner, all non-slot2 caches, gaps and inactive pending tail. Slot2 neither clears nor sends the buffer.
- Caller has no recovered successbool; diagnostic stop labels belong only to the oracle/NEW API.

## Required deterministic scenarios

1. Null NPC × counts0..5: no source/helper callbacks, all checker bytes identical.
2. Outer bit clear, including nonzero rawflag without bit0x200: no resolver reads, all attributes processed.
3. Outer bit set then inner bit clear: exactly two flag reads, no index/global/pool reads, all attributes processed.
4. Both bits set, owner index=-1 orINT_MIN: read index and global pool pointer, no count/entry reads, then all attributes. Do not suppress the earlier pointer load.
5. Both bits set, index0/count1: count, array pointer and entry0 read. Null/live entry result must produce identical later attribute traces and final checker for the same input. No owner field read is valid.
6. Nonnegative index equal to count, greater than count, count0 and negative count: no array/entry access. Boundary comparison is signed32, and index0 is legal when count>0.
7. All eight fields equal × counts0..5: exactly8 cache+getter pairs, no value rereads, no helper calls, no count/pair changes. count5 must not cause an early slot return.
8. Individually dirty stage1..8 × counts0..5 (48 cases): previous fields equal. Current getter read twice even when helper rejects; subsequent fields read only if helper succeeds or current mismatch is at last stage.
9. First getter differs, second equals old cache for each stage: still invoke helper and append the second value, subject to real capacity. No second comparison is allowed.
10. First getter equals cache but an unread next value differs: no second getter and no helper.
11. Every first mismatch returns a distinct second value, including a sign-bit change: cache/wire use the second raw32, never a snapshot or first value.
12. Stage1+2 dirty at count0, later fields equal: append four pairs then continue reading all six remaining attributes at count4. If stage3 also dirty it may fill count5; stage4 if also dirty must read twice then fail. Stage5..8 are not reached after that failure.
13. Stage3/4 each dirty from count0: two scalar pairs produce count2; a dirty stage5 dual is accepted at2 and produces4. A dirty stage6 is read twice then rejected at4, preserving all prior writes.
14. Stage1 dirty at count1 producescount3; stage2 dirty then rejects even though exactly2 physical slots remain. No later scalar stages are opportunistically processed.
15. Stage8 only dirty: verify both accept and reject paths terminate through the unconditional last-stage exit. Never use residualRAX as a success flag.

## Width and persistence scenarios

- Individually test every stage with raw values0,1,0x7fffffff,0x80000000,0xffffffff,0x00008000,0xffff8000,0x0000ffff. DWORD cache equality compares all32bits; no signed16 cache interpretation.
- For dual selectors, `0x89abcdef` must write high value0x89ab then low0xcdef with that selector's exact wire types. Both cache and pair values use the second getter.
- For scalar18/19, old cache0x00001234→stable source0x00011234 writes full newcache but wire0x1234. On a second visit after only the harness drains count, the same source must not repeat. This explicitly differentiates this DWORD cache from a narrowed16bit cache implementation.
- For scalar18/19, testcache0x00008000/source0xffff8000 as a mismatch despite equal wirelow16, then stable on the next visit.
- Two visits after capacity failure: preserve oldcache on failure; after harness simulates the separate scheduler drain, the caller restarts atstage1 and retries naturally. No internal per-field cursor.
- If a previous successful append fills count5 while all remaining fields compare equal, all remaining single getter reads still occur and no helper is called.
- Verify mid-helper write order using actual instrumentation, not only final bytes. Type-high/count/cache/type-low ordering must matchsource even when a simpler high-level batch would leave identical final bytes.

## Counterexamples to reject explicitly

- Replacing both getter calls with one cached value.
- Pre-reading all eight attributes at the beginning.
- Advancing to the next field on helper0, or rolling back earlier successes.
- Implementing dual capacity as remaining>=2 instead of remaining>2.
- Skipping the owner prelude because its pointer result is unused, or aborting all sync for a nonplayer/nullowner.
- Reading owner+0x87180, an unrelated slot1 field, in slot2.
- Narrowing selector18/19 cache to16bits or comparing onlylow16.
- Returning a bool inferred from the finalsete/al.

## Exclusions and evidence needed for a future pass

Corrupt/negative count, invalid pointers, managed exceptions, cancellation and reentrancy protections belong to separate NEW-only guard tests. They are not source-equivalent normal scenarios. Business names, real NPC/Host mapping, network delivery, scheduler dispatch and drains require their own integration evidence. The source function's syntactically unused owner result does not authorize stubbing its observable read chain.

A future production test report must identify candidate hashes, the frozen oracle hash, actual callback traces and byte comparison results. This document alone is not that report.
