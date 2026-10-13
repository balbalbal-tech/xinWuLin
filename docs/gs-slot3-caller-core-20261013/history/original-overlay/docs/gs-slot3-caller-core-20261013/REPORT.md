# GS slot3 caller 0x5302f8 isolated recovery

## Scope and implementation

This overlay adds only `server/GS/Slot3AttributeCaller`, its BCL-only console tests, and evidence/docs. It does not modify existing scalar helpers, previous callers, Host, scheduler, NEW32/36, packet transport, or networking. The original GS ELF was read for static evidence and was never executed or instruction-emulated. There was no Git or Library publication.

`Recovered_Run` returns void. It accepts the existing scalar-helper storage layout: exactly164 cache bytes representing native+a8..14c, exactly5 physical raw pairs, and a separate ref int count0..5. All writes use the existing unchanged `Recovered_Append53284a`. The dependency identity is in REUSE_IDENTITY.json. Dependencies were copied byte-for-byte only into a local verification tree, not included/reimplemented in this overlay.

The eight stages are NPC+1814 DWORD, +1818 WORD, +181c DWORD, +1820 WORD, +1822 WORD, then attr[2a]/[30]/[90] DWORD. Cache offsets are WORD e4/e6/e8/ea/ec/ee/f0/f2; selectors are2f/30/31/32/33/39/3a/3b. For stages2/4/5 compare raw16 and sign-extend the SECOND word to the helper's raw32 argument. Other stages sign-extend cache16 and compare the full source32. Noncanonical raw32 values can repeatedly differ after successful low16 storage; this original behavior is retained.

Each stage loads cache before its first source read, and rereads the same exact-width source on mismatch. It never recomputes equality from the second value. There is no caller capacity precheck. The first helper0 exits and preserves any accepted prefix. Capacity4 accepts one pair; capacity5 is allowed to reach all equality reads and the first dirty reread before helper rejection. The next invocation begins stage1. The last helper result does not become a caller boolean.

Null NPC returns before storage validation or source access. Nonnull NPC reads raw flags; outer200 invokes the owner resolver, which reads flags again. If inner200 is set: owner index→global address→pool pointer, then signed index and pool-count gates, then pool array→entry. Negative index still loads global/pool pointer. Index0 is allowed. The resolved owner is unused, so null/live owner values do not gate stage processing.

## Observation and proof boundaries

The NPC and owner-memory interfaces are NEW managed ports mapped to native loads/getters, not callbacks that exist in native GS. Direct16 requests precisely2 bytes; Direct32 requests4. Returned64-bit owner addresses are opaque identities and never dereferenced by this isolated module. Real Host/NPC/producer mapping and readable lifetimes remain an integration gap.

The independent oracle was frozen at2026-10-13T17:53:45Z before its author read this production source. Original freeze manifest SHA256:44f3ef3f78908f03000be38e7933f967d89180f9d47091e15a95bff4058c7532. The original files remain independently reviewable in source/oracle. The only large canonical fixture copies inside this overlay live there; build output does not copy them.

Actual event evidence originates only in real NPC/owner port invocations. Each read records returned bits, arguments and the current actual checker state. Tests compare exact ordered events and full448-byte states to frozen expected data. The retained actual summary keeps every real event, state SHA256, full final mutable cache/pairs/count, and consumed queues, omitting only redundant448-byte hex snapshots after successful full equality checks. Expected data never fills mutable actual storage.

Internal cache loads, compares, helper calls/store order and stop labels are static evidence, not fabricated actual events. The source wrapper has no observer/diagnostic hook. Intentional source callback cache mutations test cache-before-source sequencing outside the normal no-reentrancy domain. Reused helper normal-domain results are covered by its independent existing regression, not newly claimed native store-by-store observation.

In particular, sign-extension versus zero-extension of the second WORD yields identical helper low16 writes. It is established separately by source anchors and compiled managed IL inspection: exactly six Direct16 call sites, and only each second read is followed by conv.i2. The zero-extension mutant must fail this STATIC IL check; it is not described as a runtime helper-argument callback mismatch.

## Engineering additions

NEW guards reject cache/pair lengths, count outside0..5, and all pairwise cache/pair/count aliasing before source reads/writes for nonnull NPC. Null NPC bypasses these guards, matching native early return. Missing owner-memory port throws only after both flag reads and the owner index demand its load chain. These are managed abnormal-domain choices, not original corrupt-pointer/negative-count guarantees. Cancellation, callbacks throwing, concurrency and reentrant mutation are not recovered contracts.

## Verification

Final result: PASS, including independent review in review/FINAL_REVIEW.md. It rechecked1861 actual calls and11 unchanged dependencies; the portable evidence verifier matched17,722 real port events. See VERIFICATION_RESULT.json and results/ for exact counts/status. Coverage includes1713 frozen single cases,74 same-state linked pairs with external count-only drain,65 width vectors, all256 dirty masks×counts0..5, owner-chain branches, first/second-source drift, callback cache mutation, sentinels,19 NEW/null boundaries,11 static IL checks, and196608 real production WORD cases (3 stages×all65536 values), each followed by a stable repeat on the same state after external count drain. Adjacent source bytes differ/change while WORD read widths remain separate.

The existing scalar-helper and attribute-packet test suites are also built and run unchanged, offline against installed SDK8.0.425/BCL with empty NuGet sources and zero packages. Exclusive `.sdk-owner.lock`, no-preexisting-dotnet check, no shared compiler and single-node builds prevent SDK overlap. No installation or download is used.

23 compiled mutations cover owner-chain omission/gating/signedness/order, missing direct/getter rereads, second-value recompare, width/comparison/extension mistakes, capacity prechecks, continuation/rollback/drain on failure, wrong getter order, cache-after-source, omitted tail, and alias guards. Exactly one is classified as static IL-only (WORD helper argument extension). Missing and empty required fixtures are rejected. The verification tree is restored and the complete test rerun afterward.

The initial full run passed the single-call fixtures but hit a harness schema mismatch at the linked bridge (`checker_offset_hex`/`preserve_all_other_bytes` did not exist in the frozen schema). The test now reads the frozen `offset_hex`, mutates only actual count, and independently asserts the full next initial state. Frozen fixtures and production behavior were not changed. The failed log is retained; final passing build/test evidence is build-and-test-02.log and the restored-final-test log.

## Reproduction

For an integrated checkout, run the console test project after placing this overlay alongside the unchanged dependencies. The runner locates the canonical docs fixture up its output ancestry. Explicit SLOT3_FIXTURE and SLOT3_LINKED_FIXTURE paths are also accepted and fail closed when missing/empty. SLOT3_ACTUAL_RESULTS writes compact actual evidence.

Local preparation/build/negative scripts and the exact offline NuGet config are under results/reproduction. They expect the existing sibling candidate dependency sources and already-installed recovered-toolchain-20261012/dotnet-8.0.425. They are not SDK installers. The original ELF source verifier accepts --elf and never runs that binary. Portable `verify_caller_source.py` and `verify_artifacts.py` validate static anchors, fixture identities and retained actual summaries without SDK/GS execution.

This result establishes an isolated source-equivalent serialized caller. It does not close business field identities, actual NPC producer semantics, lifecycle mapping, Host scheduling, native process integration, packet emission, delivery or ACK.
