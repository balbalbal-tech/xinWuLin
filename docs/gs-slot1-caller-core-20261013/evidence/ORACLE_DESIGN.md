# Slot1 independent oracle design

## Provenance and scope

Use only this matching ELF/asm, CONTRACT.json and the prior independently recovered helpers. Freeze fixtures before reading a future slot1 production implementation. Source reads are explicitly injected raw test data, never substitute claims about real Host getters or identity mappings.

The oracle must observe actual read callbacks, actual helper results/state writes and full final checker bytes. It must not copy expected labels into an alleged actual trace. Capacity, narrow-cache and arithmetic expectations must come from source constraints and pre-frozen numeric goldens, not from candidate output.

## Suggested fixture schema

- initial checker: exact 448 B template with explicit +a8/b0/b4/b8/bc/bd/be/c0 cache overlays, slot/count and five physical pairs
- npcPresent boolean; scripted outer/inner raw flag reads; raw owner index and pool result identity
- scripted QWORD1800 reads, per-index attribute32 reads, retained owner87180 reads
- expected read sequence with exact source indices, ordinal and raw result; unexpected or omitted reads fail
- expected helper attempts: helper address, full selector, raw argument width/value, incoming count and expected0/1
- expected final 448 B buffer/hash and logical stop point for test diagnostics only
- normal slot-level return has no expected successbool

Read callbacks should consume queues and fail if a queue is read too often or an expected read is omitted. A separate complete owner-helper test may expand ResolveOwner into its two flag/index/pool operations; do not silently erase its nested flag recheck.

## Required source-control-flow scenarios

1. Null NPC at count0..5: no flag/source/helper call; all checker bytes unchanged.
2. Outer flag clear: no owner resolver, but all seven-stage flow continues with only owner87180 omitted.
3. Outer flag set, inner flag clear: two flag reads, no player-index lookup, only owner field skipped.
4. Both flags set: signed negative/index==count/valid0/null-entry/live-entry pool cases. Resolved owner identity must be retained through both87180 reads; no extra resolution at stage4.
5. All fields equal with count0..5: no helper calls, pending/count untouched; maximum-capacity state must not cause an invented early skip of getters.
6. Each of seven fields individually different × initial count0..5 (42 cases): previous fields equal; verify native helper acceptance matrix, second source read before rejection where present, and exact stop before later reads on helper 0. Final type41 ends either way.
7. Initial QWORD diff with count0, HP diff: QWORD appends 3, HP is read twice then doublepair rejects at count3, no mana/remaining reads; successful QWORD cache/pairs preserved. Do not flush or clear in slot1 test.
8. QWORD unchanged, HP+mana changed: two dual helpers can produce 4 pairs; an owner scalar may fill 5; later changed field then fails without undo. If later fields equal, still perform their reads at count5.
9. First source read differs, second equals old cache: still append second value. CoverQWORD,HP,mana,owner87180,type40,type41 independently. No re-comparison after second read.
10. First source read equals cache: no second read, even if an unused scripted next value differs. No cached all-field snapshot.
11. Combo always readsattr4 thenattr3 exactly once, including cases where highBYTE comparison alone already decides dirty. No second getter on append; lowBYTE comparison is short-circuited when high differs.
12. Initial count3 dual rejection despite exactly 2 free slots; initial count2 threepair rejection despite exactly 3 free slots. These strict source thresholds must not become conventional >= remaining-capacity checks.

## Numeric and recurrence scenarios

- QWORD read values include0,allbits1,and only bits48..63 change. Cache retains full64; wire only lower48 in types0a/0e/0f order.
- HP/mana cover0,INT_MAX,0x80000000,0xffffffff and distinct first/second values. Compare full32 bits; helper highpair thenlowpair.
- owner87180 high16-only change: wire low16 may repeat once, but cache full32 stabilizes on the next visit.
- type40/41 use all 7 WORD examples in ARITHMETIC_GOLDENS.json. Test two visits with only the test harness simulating external count drain between them; raw0x00008000/raw0x0000ffff repeat, raw0xffff8000/raw0xffffffff deduplicate.
- Use all 21 exact quantization goldens including negative inputs and wrapping11999 addition nearINT_MAX. Cross-check direct magic expression against mathematically proved trunc(sign32(wrapadd)/12000), not floatceil.
- Use all 10 combo goldens. Explicitly contrast q4=1,q3=-1 (addition produces0x00ff) with erroneous OR/masked-byte combination0x01ff.
- Stable combo recurrence: q4outside signedBYTE, q3>=128, q3<0 borrow, q4=-128/q3=0 convergence. Assert identical physical cached bytes can still produce another pair on a later visit.
- Verify untouched slot, checker owner pointer bytes, all non-slot1 caches, unfilled pending tail slots and alignment gaps.

## Injection-only observation tests

Where faithful source ordering needs proof, explicitly mark dynamic-read sequences and changed-owner-flag scripts as test injections. They establish the observed load/reload contract, not real concurrency support or a production source snapshot API.

If a test injects helper return values, keep arbitrary nonzero results separate from realhelper 0/1 tests; caller branches on zero but real closed helpers normally return only0/1. Never reinterpret slot-level residual RAX as a recovered return code.

Managed exceptions, argument/length guards, invalidcount handling and reentrancy policy must be a separate NEW-only fixture file with no original C++ exception-equivalence claim. No SDK or production caller has been run as part of this design document.
