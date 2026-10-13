# Slot9 caller independent static review

2026-10-13 UTC. Candidate: `gs-slot9-caller-core-candidate-20261013/overlay`.

## Result and limits

No blocking production or test-bridge defect found in the documented original-default-globals, serial normal-input domain. This reviewer did not run dotnet, execute/emulate original GS, edit the candidate, or upload files. Final build/negative-test restoration and manifest identity are a separate final verification step; this static review alone does not certify a later-mutated file set.

The independently source-derived oracle was frozen before this candidate's C# was read. Its readiness manifest is SHA256 `ff395a240c1d6e607f06d15fc466daa906acd4b9fb6ede15712c7c97d7734099`. All four copied oracle artifacts match exactly; TRACE_SCENARIOS.json remains `01d819cbda709f46f4a27319f1903d2cf06d76c38355c2fa31aa3254ecb3af9d`. See FROZEN_ORACLE_IDENTITY.json.

## Production source

Reviewed source SHA256: `e7d2b156949c490c85e49ac9f329b9c8a4c02d4787e41c53f8fce4e5f5c27fc6`.

- Null NPC returns before any view/count validation or state access, matching the source early exit.
- Non-null NEW exact-length/count guards are explicitly distinguished from native corrupt-input semantics.
- Player flag is called once at this level; nonzero invokes the entire owner-resolver boundary exactly once. Opaque/null result is discarded. The port contract explicitly requires the resolver's own internal flag recheck and does not replace it with the first probe result.
- Each iteration loads signed16 cache before its first full-DWORD getter. Explicit unchecked uint conversion preserves the sign-extended 32-bit bit pattern under the checked project setting.
- Equal skips second getter/helper. Different executes a fresh second getter regardless of count, with no second equality test, then directly invokes the unchanged indexed helper. Return0 stops immediately without rollback or subsequent reads.
- Every call loops index0..9; getter indices0x191..0x19a and selectors0x72..0x7b. Helper-only index10 is not accidentally exposed by the caller.
- No attribute snapshot, cursor, fairness repair, count reset, slot advancement, packet construction, network send, retry or catch/finally was added.
- Production project imports only the unchanged indexed helper, not CheckerDrain or Host.

## Independent trace bridge

Reviewed Program.cs SHA256: `62e168e988df3dd98343eb24a03732a89ec51c535bb4a968752cab747adc1c67`.

The bridge pins the exact fixture SHA before parsing and requires exactly12 distinct cases. Each external event consumes the next frozen event, checks its kind and exact getter index, and returns the fixture's raw32 value. Unexpected extra/missing/reordered reads are detected.

Logical append events are projected into a separate expected backing array, never by calling production code. Before each next external event and at normal return, the entire expected/actual448-byte checker plus32 canary bytes are compared. The second getter boundary therefore detects an illegal cache/pending write performed after the first getter but before the second. Post-helper boundaries detect missing/wrong writes, excessive reads, early count reset and prefix rollback. Final expected states are also independently constructed from the fixture's declared patch fields.

The bridge deliberately does not expose arbitrary injectable production append results. An implementation that returns after the second read at full count would be observably equivalent on the stated normal domain, but source review independently confirms the existing helper is actually invoked.

All12 hand-derived paths are retained, including sign extension vs low16 alias, second read changing or reverting, full-count reads, successful prefix preservation, from-zero revisit, and repeatable tail starvation.

## Additional tests

- 3,300 cases = 10 indices × 6 normal counts × 5 cache WORD values × 11 raw DWORD values. Tests cover all10 index targets, exact per-index getter counts, entry probes and full state/canaries.
- Owner tests explicitly use test-only behavior to observe the whole resolver rechecking the flag and returningnull, plus bothnull/non-null ignored owner results. They do not recover a real NPC/player pool.
- NEW guards sample lengths0/447/449 and counts6/127/128/255, including null-NPC bypass. This is boundary-sample coverage, not exhaustive malformed-input coverage.
- Five managed boundary exception cases check exact exception identity, no later reads, no finally-clear, no retry, and preservation of an earlier successful append. They do not claim original C++ fault/exception equivalence.
- CheckerDrain composition uses the actual unchanged scheduler and the same full backing array across visits. It checks9→0/self drain/count-only clear and retained stale pair bytes, and cycles through slots0..8 using explicitly labeled no-op TEST stubs. It does not recover those other callers.
- Five repeated high-value visits demonstrate no unrequested fairness change: the same five prefix pairs recur and the tail remains uncommitted.

## Existing build evidence observed

The first actual build log reports SDK8.0.425, zero warnings/errors, PASS3329 cases/1,778,332 assertions/12oracle cases. The case accounting is12fixtures+3300matrix+3owner+7guard+5exception+2composition=3329. Four audited assets have empty package sources and no package libraries. These are observed implementation-worker results, not a second managed run by this reviewer. Final restored identity and any subsequent negative tests must be checked before final acceptance.

## Remaining limits

No real owner/NPC/Host mapping, packet encoder/sender, original GS execution, client interoperability or delivery was verified. External ports must remain faithful synchronous reads of one NPC. Globals are pinned to original ELF defaults; dynamic mutation, native invalid memory, concurrency and reentrancy remain outside the equivalence claim. The lack of fairness is intentional recovered behavior, not an outstanding implementation bug.
