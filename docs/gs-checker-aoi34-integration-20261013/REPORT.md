# Real checker-to-AOI34 integration

## What changed

Added one standard net8.0 integration-test executable and reproducible verification scripts. No production C# or production project file changed. The test references the existing CheckerComposition and Aoi34Fanout projects. The existing adapter closes the whole-AOI boundary within this isolated test composition; it is not a Host or socket installation.

The complete live call chain is:

Recovered_CheckerComposition → real ten-slot drain/callers/helpers → real 0x34 encoder/routing → observation-only entry wrapper → existing New_Aoi34RoutingAdapter → existing Recovered_Aoi34Fanout → final DirectSender130b20 recorder.

The same exact-width raw-memory interface supplies both composition and fanout. The final provider's whole-AOI method throws an unexpected tripwire. Actual output therefore requires the real adapter/fanout path. The test-only wrapper measures packet backing addresses during a synchronous fixed scope; it does not substitute packet bytes, recipients or expected callbacks.

## Independent source-first evidence

The integration oracle was frozen before any new actual execution. FREEZE.json SHA256 is 38f07ff20c97afb1e5b8f8aa0ac9ac7dc4a0d04623d114d50215cc78074557a7. Its corpus is 15 stable normal cases, three explicit read-tape probes and nine separately identified NEW diagnostics. The executable consumes only input streams. Full expected streams are read solely by independent source regeneration/comparison.

The first standard offline restore/build/run passed all 27 exact rows with no third-party packages. Actual observations total 139 operations, 124 checker ticks, 14,011 exact-width raw reads, 31 true AOI entries, 23 normal AOI returns, 319 AOI sender calls with 319 measured same-backing checks, 12 immediate 0x88 calls and 68 self 0x34 calls. Every event includes all 448-byte checkers, full arena-capacity bytes and logical records/overrides; comparison is not callback-count-only.

Covered behavior includes three full ten-slot cycles, all five packet lengths, advanced-slot routing, slot7 immediate88 ordering, resets, shared arenas/two checkers, owner/NPC early exits, negative region, receiver identity gates, both recipient lists, the single100-body budget including filtered nodes, later head reads after exhaustion, ordered/repeated/zero/negative neighbors, exact sender/link/function rereads and committed-prefix preservation on faults.

The managed rejection domain remains deliberately bounded to constructed KNpc / opcode34 / constructor-owned null modifier34. Read tapes are probes, not concurrency support. Full limits are in BOUNDARIES.md.

## Validation status

- Standard offline restore/build and 27 exact integration rows: PASS, twice at distinct formal repository/output paths. Both runs have zero third-party packages. All actual gzip bytes are identical across the two runs.
- Ten independently compiled production mutants: all compiled successfully, ran the input-only harness successfully and then failed full semantic comparison. The per-recipient-clone mutant measures false backing identity; the finally-clear mutant changes the real pending byte to zero; deferred88 changes actual order/state.
- Twenty-seven fail-closed controls: PASS. Six controls directly corrupt or remove the standard entry's own fixture/expected paths and fail before SDK execution and before build-tree materialization. Missing/empty/truncated/duplicate/hash-mismatched/expected-injected executable inputs and typed/changed/reordered/missing/extra actual rows fail closed.
- Unchanged standalone AOI regression: all 12 frozen raw-read/send traces and 19 focused NEW/domain cases PASS via their original standard project.
- Type identity: real assembly references are retained; raw memory has one Inplace owner, and linked Slot7/Reset have one Binding owner. Independent PE review also found 44 GS types with unique owners in the 12 loaded project assemblies.
- Prerequisite evidence: the separate repack validation passed the existing 102-case composition corpus. Independent review found all method IL and type/method references in its ten shared production-core assemblies identical to the new integration build. These 102 are prior composition cases, not 102 additional AOI-enabled cases.
- SDK released at 2026-10-13 21:44:29 UTC after exclusive-flock verification that no dotnet process remained. No further SDK execution occurred during packaging.

See validation/ACTUAL_METRICS.json, validation/positive, validation/portable, validation/mutants, validation/failclosed, validation/aoi-regression and validation/PORTABILITY.json. No test failure was repaired by changing production, inputs or expected output.
