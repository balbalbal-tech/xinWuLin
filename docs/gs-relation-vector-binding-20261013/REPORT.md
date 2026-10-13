# GS relation vector / 448B checker binding candidate

## Scope and implementation

This additive candidate binds slot7 to one actual 448-byte checker view and a persistent relation arena. The original standalone List API is preserved byte-for-byte by source reuse. The new caller invokes the existing real lookup, evaluator, signed-byte hash and override erase; no precomputed relationship getter or duplicated evaluation algorithm exists.

The final verification summary is `VERIFICATION_RESULT.json`. Compilation evidence is **local Roslyn CSC with all explicit installed net8 reference assemblies**, checked arithmetic, nullable analysis and warnings-as-errors. No restore, MSBuild, NuGet request or SDK installation ran for this candidate. Standard `.csproj` build correctness has not been executed or claimed. The supplied project source paths were statically checked; source links avoid building/writing any older candidate tree.

The isolated module assembles the reused slot7/reset type definitions together with the new binding. It preserves their source/API behavior, not the old assembly-qualified type identity. A later composition must use one owner assembly for these definitions rather than reference both this module and the older slot7/reset assemblies at once. Changing build ownership is an explicit integration decision, not a reason to duplicate runtime state.

`DEPENDENCIES.json` locks 61 prerequisite files (585,805 bytes) at formal same-repository paths: reused server sources, the old test program and the complete old frozen source/oracle proof. These are ordered-composition prerequisites from other isolated candidates; this package does not assert that they have already been published to Git/main. Missing or changed dependencies fail closed. No production file is duplicated in this overlay to hide that dependency.

This is an isolated binding and three-core ordering test, not a complete ten-slot dispatcher, production owner lifecycle, original GS runtime, Host/NEW32/36 integration, AOI, socket delivery or GS-to-client translation. No original ELF was executed/copied and no Git/Library operations were performed.

## Binding and identities

- `New_RelationArena(beginToken, generation, capacityBytes132Stride)` performs one explicit ownership copy at construction. Thereafter it retains a single canonical byte array of whole 132-byte entries. A slice is identified by the arena object, its generation and token. Equal names in different slots do not merge entry identity or cache.
- Each entry contains its original complete left/right 64-byte storage, including bytes after NUL, and little-endian raw32 cache at +128. Names and cache are read directly from these canonical bytes; there are no per-call relation copies, reconstructed Lists, end-of-call copyback or global clearing.
- Tokens are unsigned opaque simulation labels. A token identifies `begin + 132 * index` within this arena; capacity is `begin + byteLength`. Tokens may have high bits set. They are never converted to GC/native pointers or dereferenced in the original process. The mapping is NEW managed representation, not a reconstructed allocator/native ABI.
- `New_CheckerRelationBinding(checker448, checkerGeneration, arena)` borrows exactly 448 bytes and writes none. The creator retains sole lifetime responsibility for the storage and its stable identity. All owner/vector accesses read this actual view: +0x150 begin, +0x158 finish, +0x160 capacity-end, +0x1a0 owner. No mirrored count/finish/owner exists. Arena sharing is explicit by passing the same arena object; different checkers may independently own active extents over that arena.
- Checker and arena generation labels are separate domains and need not equal. They are immutable creator assertions, **not** an epoch registry or automatic stale-binding/use-after-reuse detector. The creator must not reissue the same memory as another live checker or invalidate a retained view. This implementation has no native lifetime/destructor emulation.
- `New_BoundSlot7Route` holds the actual dictionary of owner-token-to-owner-object identities, not copied link values. Every requested link comes from that object's current `Link2fc`. Full reset may replace the checker owner token, and subsequent calls resolve the new token. Bound owner, NPC-resolved player, record token, name-index pool index, record key field and wire hash remain distinct identities.
- Records and relation state are passed by reference and may be deliberately shared across checkers. The actual override deletion is visible to following entries/calls/checkers. No cloning or synthetic result/cache synchronization is done.

## Active prefix, reset and source order

Binding creation validates shape and header consistency. During slot7, the original gates execute first: owner token, signed link, sender. Only after these succeed does the caller read/validate begin. Every loop condition rereads the same header finish. Capacity is used only by NEW validity checks, never as the iteration limit. Each normal iteration advances exactly 132 bytes. Inactive capacity entries remain preserved and unvisited.

The full reset test invokes unchanged `Recovered_CheckerDataReset.Recovered_ResetDataState` on `binding.CheckerBytes.Span`. Its actual finish=begin store naturally makes the next slot7 call empty. All old arena bytes/cache, begin and capacity survive. No special binding-reset helper, Clear operation or list replacement is involved. Reactivation in fixtures is an explicit between-call upstream finish-word input, not an inferred subscription producer.

Partial Notify0e test invokes unchanged `Recovered_ResetNotify0eCache` on the same view and preserves all relation words and entries. Full-state comparisons cover the entire 448 bytes, not only selected named fields; surrounding nonzero guards prove neither binding/caller nor actual reset reaches outside the borrowed view.

For each dirty active entry: real left lookup, real right lookup even after left miss, evaluator and possible expiry erase, normalize raw zero to one, full32 cache compare, immediate canonical cache write, opcode, left hash/store, right hash/store, cache reread/store, sender reread, owner-token reread, identity-mapped link reread, synchronous 13B send, then advance. Negative cache skips lookups. Negative newly evaluated raw32 is sent once and skipped on later visits. All normal sender return codes are ignored, with no five-packet cap, rollback, retry state or pending-pair conversion.

The separate combination test calls the real existing `Recovered_CheckerDrain`, with execute-slot wired directly to this actual bound caller and dispatch34 wired to the real existing encoder. The actual sender observes slot7/count5 and committed canonical cache; dispatch34 observes slot8/count5; normal return ends at slot8/count0 with the stale 20 pending bytes intact. Complete 0x88/0x34 bytes and all snapshots match a separately frozen source-derived expectation. The outer NPC resolver and final network boundary remain explicit test adapters; this does not claim recovered raw outer adapters or ten-slot dispatch.

## Independent test inputs and actual evidence

The independent reviewer froze the original `ORACLE_FREEZE.json` before reading new production; its unchanged copy is packaged at `review/ORACLE_FREEZE.json`. Its corpus has 234 cases: all 219 prior logical cases plus 15 binding/reset/shared-state cases, 458 operations and 242 actual 13B sends. Each operation checks:

1. Exact source-derived trace with real begin/finish tokens
2. Actual owner-token/link and sender port calls
3. Real sender packets and complete current checker/arena/override snapshot at send time
4. All checkers' complete 448 bytes and complete arena capacity bytes after every operation
5. Shared override contents, expiry erasure, negative caches, repeated calls, active tail, raw full/partial reset and owner/link/record changes between calls

The runner never rebuilds fixture objects between operations. A second executable compiles the unchanged old standalone test program and runs its 219 cases/401 calls, 1,280 hash vectors, 121 pair-key vectors and additional guards/order tests against the unchanged old implementation in the new module.

Additional probes check canonical slice storage identity, one-time ownership copy, every normal sender return 0/1/-1/33 with seven immediate commits and unchanged future entries, empty null vector, explicit shared arena with independent active extents, creation/token/shape errors, and gate order after deliberately corrupting a previously valid binding. Raw64 JSON input fields use nonnegative integer bit patterns; production uses signed `long` where the source requires signed64 expiry/clock.

NEW diagnostic temporal-read probes deliberately change sender/owner/link or finish during callbacks, outside the stable normal domain. They distinguish actual source rereads from cached snapshots, but do not expand the supported domain to arbitrary mutation, reentrancy or concurrency. A managed sender-throw probe characterizes committed-prefix propagation without invented rollback; it does not claim original C++ fault/exception equivalence.

Compiled semantic mutants target capacity/finish confusion, copied entries, negative-cache bypass, gate sender/owner/link snapshots, copied owner registry, wrong stride, delayed cache, once-per-call finish, cloned relation state, and owner caching across epochs. Fixture-fault tests use actual independent byte copies and verify missing/empty/truncated target files, their exact opened paths and restoration hashes before the final complete binding and old-API rerun.

## NEW protections and unresolved boundaries

NEW guards reject wrong checker size, zero generation labels, partial stride, nonempty null begin, token arithmetic wrap, mismatched begin/capacity, unaligned/out-of-range finish/entry tokens and missing owner mappings. Existing lookup/hash guards reject missing name terminators when those bytes are actually used. These are managed-domain protections, not native safe-failure claims. Shape validation at creation is a precondition; caller guards do not preempt original owner/link/sender early returns.

Source-level logical order is preserved, not JIT microinstruction order, atomicity, native pointer layout, std::map rotations, allocator behavior, exception ABI or cross-thread visibility. Unknown real identity/name encoding, relation/override producers, clock units, owner lifetime, subscription registration and network installation remain outside this candidate. No token here is asserted to be a game/client identity mapping.

## Reproduction

Materialize this overlay and its exact `DEPENDENCIES.json` prerequisite files into one repository layout. Set `GS_REPOSITORY_ROOT` to that root, `GS_SDK_LOCK_ROOT` to the shared lock directory, and `DOTNET` to the existing local 8.0.425 binary; then run `bash reproduce-tests.sh`. The script obtains the shared flock, refuses other dotnet processes, verifies and restores this package's compressed new fixtures into its runtime directory, directly invokes Roslyn with the installed 8.0.31 reference pack, and runs both executables. It reads the old frozen proof from the formal `docs/gs-slot7-caller-core-20261013/source` prerequisite, not a readiness/review scratch directory.

`reproduce-negative-tests.py --repository <repository> --sdk <dotnet>` uses the same lock and formal paths. It compiles/rejects each mutation, restores source/fixtures in finally, and reruns both complete suites. The recorded 12-mutant/9-fault execution preceded the packaging-only path relocation; the C# hashes are identical. The final relocated normal reproduction script was then actually executed in a fresh formal-layout staging with only this payload and the 61 locked prerequisites, and both complete suites passed again. The relocated negative script was statically checked but not redundantly rerun after that path-only change. No restore/MSBuild/NuGet operation is part of either path.

Both compilation paths verify every formal prerequisite's exact length/hash before invoking CSC. `compile-local.py --repository <repository> --sdk <dotnet> --output <runtime-directory> --check-inputs-only` runs this preflight in Python without invoking the SDK or creating the output directory. This additional fail-closed preflight was validated after the formal CSC run; it does not change C# compilation inputs or executable code.

For a Python-only formal-package check, run `python3 verify-packaged.py evidence/actual-binding.json.gz --repository <repository>`. It verifies all prerequisite/frozen hashes before importing the source model, recomputes all 234 cases, cross-checks the old 219 source cases, and compares every actual field plus the real-core composition. `prepare-fixtures.py --output <runtime-directory>` restores just the three small JSON fixtures from the packaged gzip/plain payloads. The original `review/oracle/build_cases.py` and `verify_expected.py` are unchanged historical frozen evidence, not portable execution entry points; use the new formal wrappers. The original independent comparer is preserved at `review/verify_actual.py` and called by the wrapper. None of the formal paths depend on the independent review scratch directory.
