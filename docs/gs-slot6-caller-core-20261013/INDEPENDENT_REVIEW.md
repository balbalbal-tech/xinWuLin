# slot6 independent review

## Conclusion

PASS for the isolated caller, original-source fixture contract, explicit NEW guard domain, actual event/state results, real reset composition, and tested failure paths. This is not a claim that real NEW identity/field producers, Host, NEW32/36, scheduler or network have been connected.

The source oracle was frozen before this reviewer first read slot6 production. Its manifest SHA256 is `c275beaba4b7212ab36b0b9cc60c1176a3743031440a3357f7e3c7a7225ce555`. The reviewed implementation/test inputs remained byte-identical through baseline and final restored runs.

## Source and implementation

Original caller 0x530fb6 has all nine stages closed. Getter 0x4e291a is exactly a 20-byte function with one DWORD read at owner+682c and no downstream calls. The implementation preserves owner resolution and its two flag reads, signed index/count bounds and valid index zero; owner-null skips all nine stages including NPC18a.

Stages 1/2 read cache before source; stages 3–9 read source before cache. Stages 1–6/8 independently reread only on mismatch without recompare, while 7/9 reuse their single saved value. Packed halves are separately sampled. Cache types, signed divide-by-60 toward zero and upper cap 32000, strict double-pair count<=2, pair order, and selector70 full-DWORD cache/low16-only wire behavior agree with source. Tail return is void rather than a fabricated native bool.

Managed shape/null/count/alias guards are identified as NEW protections. The original memory loads are mapped to explicit NEW read ports, not called original native callbacks. No observer was added to production.

## Independent actual verification

- 260 standalone scenarios, 67 two-call drain sequences, one four-call chain, eight real-reset two-call sequences
- 414 caller invocations: 396 normal-domain calls plus 18 synthetic source/cache-order probes outside the normal no-alias domain
- 20 additional NEW guard cases and 9038 runner assertions
- All 414 actual ordered read-event hashes independently recomputed from complete frozen expected events; final full-checker hashes, read counts, consumed queues and all eight real reset boundaries match
- Canonical chain counts 5,5,1,0 preserve actual state across count-only drains
- Full reset sets+146=2; partial reset preserves all nine slot6 caches, and the runner carries actual outputs through the actual reset implementation

The runner was inspected: every actual port event, state snapshot and consumed queue is structurally compared in memory before it emits compact hashes. Snapshots combine the initial immutable template with CURRENT ACTUAL cache/pairs/count. It never supplies expected mutable state to the candidate. Source helper diagnostic writes and stop_reason are not presented as actual production observations.

Baseline and final restored actual report SHA256 are both `acd93a519395887ac70e4644bf1b2bd16c498fefe36e13f40dfa06b82f531b78`.

## Negative tests and restoration

The reviewer read all 37 actual mutant build/test log pairs: each altered implementation compiled successfully with zero errors, then failed the same frozen test runner. Mutants cover owner gate/identity, signed bounds, duplicate/missing reads, all nine source/cache orders, packed snapshots, division/clamps, unsigned versus signed caches, strict double-pair capacity, selector70 cache width, reset semantics and NEW guards.

The two tests named `type1c-high-pair-order` and `type60-high-pair-order` replace the high-pair type with the low selector. They are not complete pair-swap experiments; this narrower tested scope is retained.

All four executable gzip fixture groups were tested missing, empty and truncated, for 12 fail-closed failures. Missing files throw; malformed/empty/truncated bytes fail the fixed compressed hash before they can silently produce zero scenarios. The loader additionally verifies decompressed hash, source/schema identity and exact positive scenario count. There is no exception-to-empty fallback.

Caller, existing scalar helper and existing reset source were restored to their exact original hashes. The final restored build succeeded with zero warnings/errors and reran all caller/guard assertions successfully. All reviewed source/test/script identities remain unchanged.

## Build and package scope

Read-only log review confirms installed .NET 8.0.425, four successful baseline project builds with zero warnings/errors, and successful caller plus scalar helper, attribute packet and cache-reset regressions. Eight current project.assets files match the recorded audit, contain empty package sources and package_count=0; no package installation was needed.

The formal overlay contains no symlinks. Canonical gzip files are normal files under source/oracle, with compressed and exact decompressed JSON sizes/hashes in the immutable source manifest. Research/readiness and disposable staging convenience links are not publication dependencies. Per-mutant build logs are retained locally rather than duplicated into the deliverable.

Review metadata is in `review/VERIFICATION_RESULT.json`; `review/REVIEWED_INPUTS.json` records the exact local candidate inputs inspected. The portable checker can be run with explicit paths:

`python3 review/verify_actual.py --oracle source/oracle --actual evidence/actual-slot6-results.json`

This reviewer did not use the SDK, execute/emulate original GS, alter production, change frozen oracle fixtures or publish anything. Actual execution was performed by the implementation worker and independently checked here.
